using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class QuoteToSaleService(DelSaborDbContext db)
{
    public async Task<(SaleCreated? Created, SaleReference? Sale, OrderSummary? Order, string? Error, bool NotFound)> Create(long id, CancellationToken ct)
    {
        try { return await CreateTransaction(id, ct); }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            db.ChangeTracker.Clear();
            var existing = await ExistingSale(id, ct);
            if (existing is null) throw;
            return (null, existing, null, SaleMessage(existing), false);
        }
    }
    private Task<SaleReference?> ExistingSale(long id, CancellationToken ct) => db.Venta.AsNoTracking().Where(x => x.CotizacionId == id).OrderBy(x => x.VentaId).Select(x => new SaleReference(x.VentaId, x.Folio)).FirstOrDefaultAsync(ct);
    private static string SaleMessage(SaleReference sale) => $"Esta cotización ya generó la venta {sale.Folio ?? "#" + sale.VentaId}.";
    private async Task<(SaleCreated? Created, SaleReference? Sale, OrderSummary? Order, string? Error, bool NotFound)> CreateTransaction(long id, CancellationToken ct)
    {
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        // Both quote-to-order and quote-to-sale serialize on this row.
        var query = db.Database.IsSqlServer() ? db.Cotizacion.FromSqlInterpolated($"SELECT * FROM venta.Cotizacion WITH (UPDLOCK, HOLDLOCK) WHERE CotizacionId = {id}") : db.Cotizacion.AsQueryable();
        var quote = await query.Include(x => x.CotizacionDetalle).SingleOrDefaultAsync(x => x.CotizacionId == id, ct);
        if (quote is null) return (null, null, null, null, true);
        if (quote.Estado != "Aceptada") return (null, null, null, "Solo se puede crear una venta desde una cotización aceptada.", false);
        var order = await db.Pedido.AsNoTracking().Where(x => x.CotizacionId == id).OrderBy(x => x.PedidoId).Select(x => new OrderSummary(x.PedidoId, x.Folio, x.Estado, x.Total)).FirstOrDefaultAsync(ct);
        if (order is not null) return (null, null, order, $"Esta cotización ya generó el pedido {order.Folio ?? "#" + order.PedidoId} y no puede convertirse directamente en venta.", false);
        var existing = await ExistingSale(id, ct);
        if (existing is not null) return (null, existing, null, SaleMessage(existing), false);
        if (quote.Observaciones?.Length > 1500) return (null, null, null, "Las observaciones de la cotización superan los 1500 caracteres admitidos en una venta.", false);
        if (!OrderFromQuoteService.Valid(quote)) return (null, null, null, "La cotización debe tener un canal, líneas y totales válidos para crear una venta.", false);
        var sale = new Venta { ClienteId = quote.ClienteId, CotizacionId = quote.CotizacionId, PedidoId = null, CanalVentaId = quote.CanalVentaId!.Value, UsuarioId = quote.UsuarioId, TipoOrigen = "Cotizacion", Estado = "Registrada", FechaVenta = PricingService.Today().ToDateTime(TimeOnly.MinValue), Subtotal = quote.Subtotal, DescuentoManual = quote.DescuentoManual, DescuentoPromocion = quote.DescuentoPromocion, OtrosCargos = quote.OtrosCargos, Total = quote.Total, Observaciones = quote.Observaciones, FechaCreacion = DateTime.UtcNow };
        foreach (var line in quote.CotizacionDetalle.OrderBy(x => x.Orden).ThenBy(x => x.CotizacionDetalleId))
            sale.VentaDetalle.Add(new VentaDetalle { CotizacionDetalleId = line.CotizacionDetalleId, PedidoDetalleId = null, ProductoId = line.ProductoId, PrecioProductoId = line.PrecioProductoId, PromocionId = line.PromocionId, Descripcion = line.Descripcion, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioReferencia, PrecioUnitario = line.PrecioUnitario, ImporteBruto = line.ImporteBruto, DescuentoManual = line.DescuentoManual, DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.TotalLinea, MotivoAjustePrecio = line.MotivoAjustePrecio, Personalizacion = line.Personalizacion, Observaciones = line.Observaciones, Orden = line.Orden });
        db.Venta.Add(sale); await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
        return (new(sale.VentaId, sale.Folio, sale.Estado, sale.Total, OrderPaymentSummary.Calculate(sale.Total, 0)), null, null, null, false);
    }
}
