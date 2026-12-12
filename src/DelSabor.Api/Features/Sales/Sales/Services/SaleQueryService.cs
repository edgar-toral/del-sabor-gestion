using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class SaleQueryService(DelSaborDbContext db)
{
    public async Task<SalePage> List(SaleFilters f, CancellationToken ct)
    {
        var query = db.Venta.AsNoTracking().AsQueryable(); var term = f.Search?.Trim();
        if (!string.IsNullOrEmpty(term)) query = query.Where(x => x.Folio != null && x.Folio.Contains(term) || x.Cliente != null && x.Cliente.Nombre.Contains(term) || x.Pedido != null && x.Pedido.Folio != null && x.Pedido.Folio.Contains(term) || x.Cotizacion != null && x.Cotizacion.Folio != null && x.Cotizacion.Folio.Contains(term));
        if (!string.IsNullOrEmpty(f.Estado)) query = query.Where(x => x.Estado == f.Estado);
        if (!string.IsNullOrEmpty(f.Origen)) query = query.Where(x => x.TipoOrigen == f.Origen);
        if (f.CanalId.HasValue) query = query.Where(x => x.CanalVentaId == f.CanalId);
        if (f.ClienteId.HasValue) query = query.Where(x => x.ClienteId == f.ClienteId);
        if (f.FechaDesde.HasValue) { var d = f.FechaDesde.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaVenta >= d); }
        if (f.FechaHasta.HasValue) { var d = f.FechaHasta.Value.ToDateTime(TimeOnly.MinValue); query = query.Where(x => x.FechaVenta.Date <= d); }
        var withPaid = query.Select(x => new { Sale = x, Paid = x.PagoCliente.Sum(p => (decimal?)p.Monto) ?? 0m });
        if (f.EstadoFinanciero == "SinPago") withPaid = withPaid.Where(x => x.Paid <= 0);
        if (f.EstadoFinanciero == "PagoParcial") withPaid = withPaid.Where(x => x.Paid > 0 && x.Paid < x.Sale.Total);
        if (f.EstadoFinanciero == "Pagado") withPaid = withPaid.Where(x => x.Paid > 0 && x.Paid >= x.Sale.Total);
        var count = await withPaid.CountAsync(ct);
        var ordered = f.Sort switch { "total" => withPaid.OrderByDescending(x => x.Sale.Total), "saldo" => withPaid.OrderByDescending(x => x.Sale.Total - x.Paid), _ => withPaid.OrderByDescending(x => x.Sale.FechaVenta) };
        var skip = (int)Math.Min((long)(f.Page - 1) * f.PageSize, int.MaxValue);
        var items = await ordered.ThenByDescending(x => x.Sale.VentaId).Skip(skip).Take(f.PageSize).Select(x => new SaleListItem(x.Sale.VentaId, x.Sale.Folio, x.Sale.FechaVenta, x.Sale.ClienteId, x.Sale.Cliente != null ? x.Sale.Cliente.Nombre : null, x.Sale.CanalVentaId, x.Sale.CanalVenta.Nombre, x.Sale.TipoOrigen, x.Sale.PedidoId, x.Sale.Pedido != null ? x.Sale.Pedido.Folio : null, x.Sale.CotizacionId, x.Sale.Cotizacion != null ? x.Sale.Cotizacion.Folio : null, x.Sale.Estado, x.Sale.Subtotal, x.Sale.DescuentoPromocion, x.Sale.DescuentoManual, x.Sale.OtrosCargos, x.Sale.Total, x.Paid, x.Sale.Total - x.Paid, x.Paid <= 0 ? "SinPago" : x.Paid < x.Sale.Total ? "PagoParcial" : "Pagado")).ToListAsync(ct);
        return new(items, f.Page, f.PageSize, count);
    }
}
