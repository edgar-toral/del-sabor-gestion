using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class OrderToSaleService(DelSaborDbContext db)
{
    public async Task<SaleReference?> Existing(long id, CancellationToken ct) => await db.Venta.AsNoTracking().Where(x => x.PedidoId == id).Select(x => new SaleReference(x.VentaId, x.Folio)).SingleOrDefaultAsync(ct);

    public async Task<(SaleCreated? Created, SaleReference? Existing, string? Error, bool NotFound)> Create(long id, CancellationToken ct)
    {
        try { return await CreateTransaction(id, ct); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number is 2601 or 2627)
        {
            db.ChangeTracker.Clear();
            var existing = await Existing(id, ct);
            if (existing is null) throw;
            return (null, existing, ExistingMessage(existing), false);
        }
    }
    private async Task<(SaleCreated? Created, SaleReference? Existing, string? Error, bool NotFound)> CreateTransaction(long id, CancellationToken ct)
    {
        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        // Serialize conversion, status changes and order payments on the same order row.
        var query = db.Database.IsSqlServer() ? db.Pedido.FromSqlInterpolated($"SELECT * FROM venta.Pedido WITH (UPDLOCK, HOLDLOCK) WHERE PedidoId = {id}") : db.Pedido.AsQueryable();
        var order = await query.Include(x => x.PedidoDetalle).SingleOrDefaultAsync(x => x.PedidoId == id, ct);
        if (order is null) return (null, null, null, true);
        var existing = await Existing(id, ct);
        if (existing is not null) return (null, existing, ExistingMessage(existing), false);
        if (order.Estado is not ("Listo" or "Entregado")) return (null, null, "Solo se puede generar una venta desde un pedido listo o entregado.", false);
        if (order.Observaciones?.Length > 1500) return (null, null, "Las observaciones del pedido superan los 1500 caracteres admitidos en una venta.", false);
        if (!Valid(order)) return (null, null, "El pedido necesita detalles y totales válidos para generar la venta.", false);
        var sale = new Venta { ClienteId = order.ClienteId, PedidoId = order.PedidoId, CotizacionId = order.CotizacionId, CanalVentaId = order.CanalVentaId, UsuarioId = order.UsuarioId, TipoOrigen = "Pedido", Estado = "Registrada", FechaVenta = PricingService.Today().ToDateTime(TimeOnly.MinValue), Subtotal = order.Subtotal, DescuentoManual = order.DescuentoManual, DescuentoPromocion = order.DescuentoPromocion, OtrosCargos = order.OtrosCargos, Total = order.Total, Observaciones = order.Observaciones, FechaCreacion = DateTime.UtcNow };
        foreach (var line in order.PedidoDetalle.OrderBy(x => x.Orden).ThenBy(x => x.PedidoDetalleId))
            sale.VentaDetalle.Add(new VentaDetalle { PedidoDetalleId = line.PedidoDetalleId, CotizacionDetalleId = line.CotizacionDetalleId, ProductoId = line.ProductoId, PrecioProductoId = line.PrecioProductoId, PromocionId = line.PromocionId, Descripcion = line.Descripcion, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioReferencia, PrecioUnitario = line.PrecioUnitario, ImporteBruto = line.ImporteBruto, DescuentoManual = line.DescuentoManual, DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.TotalLinea, MotivoAjustePrecio = line.MotivoAjustePrecio, Personalizacion = line.Personalizacion, Observaciones = line.Observaciones, Orden = line.Orden });
        db.Venta.Add(sale); await db.SaveChangesAsync(ct);
        var payments = await db.PagoCliente.Where(x => x.PedidoId == id && x.VentaId == null).ToListAsync(ct);
        foreach (var payment in payments) payment.VentaId = sale.VentaId;
        await db.SaveChangesAsync(ct);
        var paid = await db.PagoCliente.Where(x => x.VentaId == sale.VentaId).SumAsync(x => (decimal?)x.Monto, ct) ?? 0;
        if (tx is not null) await tx.CommitAsync(ct);
        return (new(sale.VentaId, sale.Folio, sale.Estado, sale.Total, OrderPaymentSummary.Calculate(sale.Total, paid)), null, null, false);
    }
    private static string ExistingMessage(SaleReference sale) => $"Este pedido ya generó la venta {sale.Folio ?? "#" + sale.VentaId}.";
    private static bool Valid(Pedido p) => p.CanalVentaId > 0 && p.PedidoDetalle.Count > 0 && p.Subtotal >= 0 && p.DescuentoManual >= 0 && p.DescuentoPromocion >= 0 && p.OtrosCargos >= 0 && p.Total >= 0 && p.PedidoDetalle.All(x => x.ProductoId > 0 && x.Cantidad > 0 && x.PrecioUnitario >= 0 && x.ImporteBruto >= 0 && x.DescuentoManual >= 0 && x.DescuentoPromocion >= 0 && x.TotalLinea >= 0 && x.ImporteBruto == Math.Round(x.Cantidad * x.PrecioUnitario, 2, MidpointRounding.AwayFromZero) && x.TotalLinea == x.ImporteBruto - x.DescuentoManual - x.DescuentoPromocion) && p.Subtotal == p.PedidoDetalle.Sum(x => x.ImporteBruto) && p.DescuentoManual == p.PedidoDetalle.Sum(x => x.DescuentoManual) && p.DescuentoPromocion == p.PedidoDetalle.Sum(x => x.DescuentoPromocion) && p.Total == p.Subtotal - p.DescuentoManual - p.DescuentoPromocion + p.OtrosCargos;
    public async Task<SaleDetail?> Get(long id, CancellationToken ct)
    {
        var s = await db.Venta.AsNoTracking().Where(x => x.VentaId == id).Select(x => new { x.VentaId, x.Folio, x.FechaVenta, x.Estado, Cliente = x.Cliente != null ? x.Cliente.Nombre : null, Canal = x.CanalVenta.Nombre, Comision = x.CanalVenta.ComisionPorcentaje, Usuario = x.Usuario != null ? x.Usuario.Nombre : null, x.Observaciones, x.TipoOrigen, x.PedidoId, PedidoFolio = x.Pedido != null ? x.Pedido.Folio : null, x.CotizacionId, CotizacionFolio = x.Cotizacion != null ? x.Cotizacion.Folio : null, x.Subtotal, x.DescuentoPromocion, x.DescuentoManual, x.OtrosCargos, x.Total }).SingleOrDefaultAsync(ct);
        if (s is null) return null;
        var items = await db.VentaDetalle.AsNoTracking().Where(x => x.VentaId == id).OrderBy(x => x.Orden).ThenBy(x => x.VentaDetalleId).Select(x => new SaleLine(x.VentaDetalleId, x.PedidoDetalleId, x.CotizacionDetalleId, x.ProductoId, x.PrecioProductoId, x.PromocionId, x.Promocion != null ? x.Promocion.Nombre : null, x.Descripcion, x.Cantidad, x.PrecioReferencia, x.PrecioUnitario, x.ImporteBruto, x.DescuentoPromocion, x.DescuentoManual, x.TotalLinea, x.MotivoAjustePrecio, x.Personalizacion, x.Observaciones)).ToListAsync(ct);
        var payments = await db.PagoCliente.AsNoTracking().Where(x => x.VentaId == id).OrderByDescending(x => x.FechaPago).ThenByDescending(x => x.PagoClienteId).Select(x => new SalePayment(x.PagoClienteId, x.FechaPago, x.TipoPago, x.MedioPago.Nombre, x.Monto, x.Referencia, x.Observaciones, x.Usuario != null ? x.Usuario.Nombre : null)).ToListAsync(ct);
        var paid = payments.Sum(x => x.Monto);
        return new(s.VentaId, s.Folio, s.FechaVenta, s.Estado, s.Cliente, s.Canal, s.Usuario, s.Observaciones, s.TipoOrigen, s.PedidoId, s.PedidoFolio, s.CotizacionId, s.CotizacionFolio, s.Subtotal, s.DescuentoPromocion, s.DescuentoManual, s.OtrosCargos, s.Total, s.Total - paid, OrderPaymentSummary.Calculate(s.Total, paid), items, payments) { EstimacionPlataforma = s.TipoOrigen == "Plataforma" ? PlatformEstimate.Calculate(s.Total, s.Comision) : null };
    }
}
