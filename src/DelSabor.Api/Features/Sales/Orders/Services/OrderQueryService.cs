using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Orders.Services;

public sealed class OrderQueryService(DelSaborDbContext db)
{
    public async Task<OrderOptions> Options(CancellationToken ct) => new(
        await db.Cliente.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new OrderOption(x.ClienteId, x.Nombre, x.Activo)).ToListAsync(ct),
        await db.CanalVenta.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new OrderOption(x.CanalVentaId, x.Nombre, x.Activo)).ToListAsync(ct));

    public async Task<OrderPage> List(OrderFilters f, CancellationToken ct, DateTime? businessNow = null)
    {
        var now = businessNow ?? TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City"));
        var today = now.Date; var tomorrow = today.AddDays(1); var afterTomorrow = tomorrow.AddDays(1);
        var query = db.Pedido.AsNoTracking().AsQueryable(); var term = f.Search?.Trim();
        if (!string.IsNullOrEmpty(term)) query = query.Where(x => x.Folio != null && x.Folio.Contains(term) || x.Cliente != null && x.Cliente.Nombre.Contains(term) || x.Cotizacion != null && x.Cotizacion.Folio != null && x.Cotizacion.Folio.Contains(term));
        if (!string.IsNullOrEmpty(f.Estado)) query = query.Where(x => x.Estado == f.Estado);
        if (f.CanalId.HasValue) query = query.Where(x => x.CanalVentaId == f.CanalId);
        if (f.ClienteId.HasValue) query = query.Where(x => x.ClienteId == f.ClienteId);
        if (f.FechaDesde.HasValue) { var d = f.FechaDesde.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaPedido.Date >= d); }
        if (f.FechaHasta.HasValue) { var d = f.FechaHasta.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaPedido.Date <= d); }
        if (f.EntregaDesde.HasValue) { var d = f.EntregaDesde.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaEntrega.HasValue && x.FechaEntrega.Value.Date >= d); }
        if (f.EntregaHasta.HasValue) { var d = f.EntregaHasta.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaEntrega.HasValue && x.FechaEntrega.Value.Date <= d); }
        if (f.Operativo == "Hoy") query = query.Where(x => x.FechaEntrega >= today && x.FechaEntrega < tomorrow);
        if (f.Operativo == "Manana") query = query.Where(x => x.FechaEntrega >= tomorrow && x.FechaEntrega < afterTomorrow);
        if (f.Operativo == "Proximos") query = query.Where(x => x.FechaEntrega >= tomorrow && x.Estado != "Entregado" && x.Estado != "Cancelado");
        if (f.Operativo == "Atrasados") query = query.Where(x => x.FechaEntrega < today && x.Estado != "Entregado" && x.Estado != "Cancelado");
        var total = await query.CountAsync(ct);
        var order = f.Sort switch { "fecha" => query.OrderByDescending(x => x.FechaPedido), "total" => query.OrderByDescending(x => x.Total), "estado" => query.OrderBy(x => x.Estado), _ => query.OrderBy(x => x.FechaEntrega == null).ThenBy(x => x.FechaEntrega) };
        var skip = Math.Min((long)(f.Page - 1) * f.PageSize, int.MaxValue);
        var items = await order.ThenByDescending(x => x.PedidoId).Skip((int)skip).Take(f.PageSize).Select(x => new OrderListItem(x.PedidoId, x.Folio, x.ClienteId, x.Cliente != null ? x.Cliente.Nombre : null, x.CanalVentaId, x.CanalVenta.Nombre, x.CotizacionId, x.Cotizacion != null ? x.Cotizacion.Folio : null, x.FechaPedido, x.FechaEntrega, x.Estado, x.Subtotal, x.DescuentoPromocion, x.DescuentoManual, x.OtrosCargos, x.Total, x.FechaEntrega != null && x.FechaEntrega < now && x.Estado != "Entregado" && x.Estado != "Cancelado")).ToListAsync(ct);
        return new(items, f.Page, f.PageSize, total);
    }
}
