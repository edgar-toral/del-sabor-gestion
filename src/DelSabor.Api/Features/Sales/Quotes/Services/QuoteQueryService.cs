using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DelSabor.Api.Features.Sales.Quotes.Services;

public sealed class QuoteQueryService(DelSaborDbContext db, QuoteStatusService? status = null)
{
    public async Task<QuoteOptions> Options(CancellationToken ct) => new(
        await db.Cliente.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new QuoteOption(x.ClienteId, x.Nombre, x.Activo)).ToListAsync(ct),
        await db.CanalVenta.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new QuoteOption(x.CanalVentaId, x.Nombre, x.Activo)).ToListAsync(ct));

    public async Task<QuotePage> List(QuoteFilters f, CancellationToken ct)
    {
        await (status ?? new QuoteStatusService(db, Microsoft.Extensions.Logging.Abstractions.NullLogger<QuoteStatusService>.Instance)).ExpireOpen(null, ct);
        var today = PricingService.Today().ToDateTime(TimeOnly.MinValue);
        var query = db.Cotizacion.AsNoTracking().AsQueryable();
        var term = f.Search?.Trim();
        if (!string.IsNullOrEmpty(term)) query = query.Where(x => x.Folio != null && x.Folio.Contains(term) || x.Cliente != null && x.Cliente.Nombre.Contains(term) || x.TipoEvento != null && x.TipoEvento.Contains(term));
        if (!string.IsNullOrEmpty(f.Estado)) query = query.Where(x => x.Estado == f.Estado);
        if (f.CanalId.HasValue) query = query.Where(x => x.CanalVentaId == f.CanalId);
        if (f.ClienteId.HasValue) query = query.Where(x => x.ClienteId == f.ClienteId);
        if (f.FechaDesde.HasValue) { var d = f.FechaDesde.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaCotizacion.Date >= d); }
        if (f.FechaHasta.HasValue) { var d = f.FechaHasta.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaCotizacion.Date <= d); }
        if (f.EventoDesde.HasValue) { var d = f.EventoDesde.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaEvento.HasValue && x.FechaEvento.Value.Date >= d); }
        if (f.EventoHasta.HasValue) { var d = f.EventoHasta.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaEvento.HasValue && x.FechaEvento.Value.Date <= d); }
        if (f.Vigencia == "Vigente") query = query.Where(x => x.VigenciaHasta == null || x.VigenciaHasta.Value.Date >= today);
        if (f.Vigencia == "Vencida") query = query.Where(x => x.VigenciaHasta != null && x.VigenciaHasta.Value.Date < today);
        var total = await query.CountAsync(ct);
        var order = f.Sort switch { "evento" => query.OrderByDescending(x => x.FechaEvento), "total" => query.OrderByDescending(x => x.Total), "estado" => query.OrderBy(x => x.Estado), _ => query.OrderByDescending(x => x.FechaCotizacion) };
        var skip = Math.Min((long)(f.Page - 1) * f.PageSize, int.MaxValue);
        var items = await order.ThenByDescending(x => x.CotizacionId).Skip((int)skip).Take(f.PageSize).Select(Projection(today)).ToListAsync(ct);
        return new(items, f.Page, f.PageSize, total);
    }
    public async Task<QuoteDetail?> Get(long id, CancellationToken ct)
    {
        await (status ?? new QuoteStatusService(db, Microsoft.Extensions.Logging.Abstractions.NullLogger<QuoteStatusService>.Instance)).ExpireOpen(id, ct);
        var today = PricingService.Today().ToDateTime(TimeOnly.MinValue);
        var item = await db.Cotizacion.AsNoTracking().Where(x => x.CotizacionId == id).Select(Projection(today)).SingleOrDefaultAsync(ct);
        if (item is null) return null;
        var observations = await db.Cotizacion.AsNoTracking().Where(x => x.CotizacionId == id).Select(x => x.Observaciones).SingleAsync(ct);
        var lines = await db.CotizacionDetalle.AsNoTracking().Where(x => x.CotizacionId == id).OrderBy(x => x.Orden).ThenBy(x => x.CotizacionDetalleId).Select(x => new QuoteDetailLine(x.CotizacionDetalleId, x.ProductoId, x.PrecioProductoId, x.PromocionId, x.Promocion != null ? x.Promocion.Nombre : null, x.Descripcion, x.Cantidad, x.PrecioReferencia, x.PrecioUnitario, x.ImporteBruto, x.DescuentoManual, x.DescuentoPromocion, x.TotalLinea, x.MotivoAjustePrecio, x.Personalizacion, x.Observaciones, x.Orden)).ToListAsync(ct);
        var order = await db.Pedido.AsNoTracking().Where(x => x.CotizacionId == id).OrderBy(x => x.PedidoId).Select(x => new DelSabor.Api.Features.Sales.Orders.Dtos.OrderSummary(x.PedidoId, x.Folio, x.Estado, x.Total)).FirstOrDefaultAsync(ct);
        var sale = await db.Venta.AsNoTracking().Where(x => x.CotizacionId == id).OrderBy(x => x.VentaId).Select(x => new DelSabor.Api.Features.Sales.Sales.Dtos.SaleReference(x.VentaId, x.Folio)).FirstOrDefaultAsync(ct);
        return new(item, observations, lines, order) { Venta = sale };
    }
    private static Expression<Func<Cotizacion, QuoteListItem>> Projection(DateTime today) => x => new QuoteListItem(x.CotizacionId, x.Folio, x.ClienteId, x.Cliente != null ? x.Cliente.Nombre : null, x.CanalVentaId, x.CanalVenta != null ? x.CanalVenta.Nombre : null, x.FechaCotizacion, x.VigenciaHasta, x.FechaEvento, x.TipoEvento, x.Estado, x.Subtotal, x.DescuentoPromocion, x.DescuentoManual, x.OtrosCargos, x.Total, x.VigenciaHasta != null && x.VigenciaHasta.Value.Date < today);
}
