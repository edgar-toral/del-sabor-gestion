using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Dashboard;

public sealed class SalesDashboardService(DelSaborDbContext db, QuoteStatusService quoteStatus)
{
    public static DashboardPeriod ResolvePeriod(DashboardFilters filters, DateOnly today) => filters.Period switch
    {
        "ayer" => new(today.AddDays(-1), today.AddDays(-1)),
        "7dias" => new(today.AddDays(-6), today),
        "mes" => new(new DateOnly(today.Year, today.Month, 1), today),
        "personalizado" when filters.DateFrom.HasValue && filters.DateTo.HasValue && filters.DateFrom <= filters.DateTo => new(filters.DateFrom.Value, filters.DateTo.Value),
        "hoy" => new(today, today),
        _ => throw new ArgumentException("Periodo inválido.")
    };
    public async Task<SalesDashboard> Get(DashboardFilters filters, CancellationToken ct, DateOnly? businessDate = null)
    {
        var today = businessDate ?? PricingService.Today(); var period = ResolvePeriod(filters, today); var start = period.Desde.ToDateTime(TimeOnly.MinValue); var end = period.Hasta.ToDateTime(TimeOnly.MaxValue); var dayStart = today.ToDateTime(TimeOnly.MinValue); var tomorrow = today.AddDays(1).ToDateTime(TimeOnly.MinValue);
        await quoteStatus.ExpireOpen(null, ct);
        var sales = db.Venta.AsNoTracking().Where(x => x.Estado != "Cancelada" && x.FechaVenta >= start && x.FechaVenta <= end);
        var payments = db.PagoCliente.AsNoTracking().Where(x => x.VentaId != null).GroupBy(x => x.VentaId).Select(g => new { Id = g.Key, Total = g.Sum(x => (decimal?)x.Monto) });
        var financial = from sale in sales join payment in payments on (long?)sale.VentaId equals payment.Id into joined from payment in joined.DefaultIfEmpty() select new { sale.VentaId, sale.Total, Paid = payment.Total ?? 0m };
        var totals = await financial.GroupBy(x => 1).Select(g => new { Count = g.Count(), Total = g.Sum(x => x.Total), Paid = g.Sum(x => x.Paid), Unpaid = g.Count(x => x.Paid <= 0), Partial = g.Count(x => x.Paid > 0 && x.Paid < x.Total), PaidCount = g.Count(x => x.Paid > 0 && x.Paid >= x.Total) }).SingleOrDefaultAsync(ct);
        var channelGroups = await sales.GroupBy(x => new { x.CanalVentaId, x.CanalVenta.Nombre }).Select(g => new { g.Key.CanalVentaId, g.Key.Nombre, Count = g.Count(), Total = g.Sum(x => x.Total) }).ToListAsync(ct);
        var channels = channelGroups.Select(x => new DashboardChannel(x.CanalVentaId, x.Nombre, x.Count, x.Total)).OrderByDescending(x => x.Total).ThenBy(x => x.Nombre).ToList();
        var originGroups = await sales.GroupBy(x => x.TipoOrigen).Select(g => new { Origin = g.Key, Count = g.Count() }).ToListAsync(ct);
        var origins = originGroups.Select(x => new DashboardOrigin(x.Origin, x.Count)).OrderByDescending(x => x.Cantidad).ThenBy(x => x.Origen).ToList();
        var recent = await (from sale in sales join payment in payments on (long?)sale.VentaId equals payment.Id into joined from payment in joined.DefaultIfEmpty() orderby sale.FechaVenta descending, sale.VentaId descending select new DashboardSale(sale.VentaId, sale.Folio, sale.Cliente != null ? sale.Cliente.Nombre : null, sale.TipoOrigen, sale.CanalVenta.Nombre, sale.FechaVenta, sale.Total, payment.Total ?? 0, sale.Total - (payment.Total ?? 0))).Take(5).ToListAsync(ct);
        var activeOrders = db.Pedido.AsNoTracking().Where(x => x.Estado == "Pendiente" || x.Estado == "Confirmado" || x.Estado == "Programado" || x.Estado == "EnProduccion" || x.Estado == "Listo");
        var orderTotals = await activeOrders.GroupBy(x => 1).Select(g => new { Count = g.Count(), Today = g.Count(x => x.FechaEntrega >= dayStart && x.FechaEntrega < tomorrow), Late = g.Count(x => x.FechaEntrega < dayStart), Ready = g.Count(x => x.Estado == "Listo") }).SingleOrDefaultAsync(ct);
        var upcoming = await activeOrders.Where(x => x.FechaEntrega >= dayStart).OrderBy(x => x.FechaEntrega).ThenBy(x => x.PedidoId).Take(5).Select(x => new DashboardOrder(x.PedidoId, x.Folio, x.Cliente != null ? x.Cliente.Nombre : null, x.FechaEntrega, x.Estado, x.Total)).ToListAsync(ct);
        var quotes = db.Cotizacion.AsNoTracking(); var limit = dayStart.AddDays(4);
        var quoteTotals = await quotes.GroupBy(x => 1).Select(g => new { Draft = g.Count(x => x.Estado == "Borrador"), Sent = g.Count(x => x.Estado == "Enviada"), Accepted = g.Count(x => x.Estado == "Aceptada"), Expired = g.Count(x => x.Estado == "Expirada"), Soon = g.Count(x => (x.Estado == "Borrador" || x.Estado == "Enviada") && x.VigenciaHasta >= dayStart && x.VigenciaHasta < limit) }).SingleOrDefaultAsync(ct);
        var recentQuotes = await quotes.OrderByDescending(x => x.FechaCotizacion).ThenByDescending(x => x.CotizacionId).Take(5).Select(x => new DashboardQuote(x.CotizacionId, x.Folio, x.Cliente != null ? x.Cliente.Nombre : null, x.Estado, x.Total, x.VigenciaHasta)).ToListAsync(ct);
        return new(period, new(totals?.Count ?? 0, totals?.Total ?? 0, totals?.Paid ?? 0, (totals?.Total ?? 0) - (totals?.Paid ?? 0)), new(totals?.Unpaid ?? 0, totals?.Partial ?? 0, totals?.PaidCount ?? 0), new(orderTotals?.Count ?? 0, orderTotals?.Today ?? 0, orderTotals?.Late ?? 0, orderTotals?.Ready ?? 0), new(quoteTotals?.Draft ?? 0, quoteTotals?.Sent ?? 0, quoteTotals?.Accepted ?? 0, quoteTotals?.Expired ?? 0, quoteTotals?.Soon ?? 0), channels, origins, recent, upcoming, recentQuotes);
    }
}
