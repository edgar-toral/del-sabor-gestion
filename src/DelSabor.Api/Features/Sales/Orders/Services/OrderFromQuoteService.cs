using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using DelSabor.Api.Features.Sales.Folios;

namespace DelSabor.Api.Features.Sales.Orders.Services;

public sealed class OrderFromQuoteService(DelSaborDbContext db, IFolioService folios)
{
    public async Task<(OrderSummary? Created, OrderSummary? Existing, string? Error, bool NotFound)> Create(long id, CreateOrderRequest request, CancellationToken ct)
    {
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        // Todas las conversiones de esta API toman el mismo bloqueo antes de consultar pedidos existentes.
        var query = db.Database.IsSqlServer() ? db.Cotizacion.FromSqlInterpolated($"SELECT * FROM venta.Cotizacion WITH (UPDLOCK, HOLDLOCK) WHERE CotizacionId = {id}") : db.Cotizacion.AsQueryable();
        var quote = await query.Include(x => x.CotizacionDetalle).SingleOrDefaultAsync(x => x.CotizacionId == id, ct);
        if (quote is null) return (null, null, null, true);
        if (quote.Estado != "Aceptada") return (null, null, "Solo se puede crear un pedido desde una cotización aceptada.", false);
        var existing = await db.Pedido.AsNoTracking().Where(x => x.CotizacionId == id).OrderBy(x => x.PedidoId).Select(x => new OrderSummary(x.PedidoId, x.Folio, x.Estado, x.Total)).FirstOrDefaultAsync(ct);
        if (existing is not null) return (null, existing, "Esta cotización ya generó un pedido.", false);
        var existingSale = await db.Venta.AsNoTracking().Where(x => x.CotizacionId == id).Select(x => new { x.VentaId, x.Folio }).FirstOrDefaultAsync(ct);
        if (existingSale is not null) return (null, null, $"Esta cotización ya generó la venta {existingSale.Folio ?? "#" + existingSale.VentaId} y no puede generar un pedido.", false);
        if (!Valid(quote)) return (null, null, "La cotización debe tener un canal, líneas y totales válidos para crear un pedido.", false);
        var folio = await folios.GenerateAsync("PED", ct);
        if (string.IsNullOrWhiteSpace(folio)) throw new InvalidOperationException("No se recibió un folio de pedido válido.");
        var order = new Pedido { Folio = folio, ClienteId = quote.ClienteId, CotizacionId = quote.CotizacionId, CanalVentaId = quote.CanalVentaId!.Value, UsuarioId = quote.UsuarioId, FechaPedido = PricingService.Today().ToDateTime(TimeOnly.MinValue), FechaEntrega = quote.FechaEvento ?? request.FechaEntrega, Estado = "Pendiente", Subtotal = quote.Subtotal, DescuentoManual = quote.DescuentoManual, DescuentoPromocion = quote.DescuentoPromocion, OtrosCargos = quote.OtrosCargos, Total = quote.Total, Observaciones = quote.Observaciones, FechaCreacion = DateTime.UtcNow };
        foreach (var line in quote.CotizacionDetalle.OrderBy(x => x.Orden).ThenBy(x => x.CotizacionDetalleId))
            order.PedidoDetalle.Add(new PedidoDetalle { CotizacionDetalleId = line.CotizacionDetalleId, ProductoId = line.ProductoId, PrecioProductoId = line.PrecioProductoId, PromocionId = line.PromocionId, Descripcion = line.Descripcion, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioReferencia, PrecioUnitario = line.PrecioUnitario, ImporteBruto = line.ImporteBruto, DescuentoManual = line.DescuentoManual, DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.TotalLinea, MotivoAjustePrecio = line.MotivoAjustePrecio, Personalizacion = line.Personalizacion, Observaciones = line.Observaciones, Orden = line.Orden });
        db.Pedido.Add(order); await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
        return (new(order.PedidoId, order.Folio, order.Estado, order.Total), null, null, false);
    }
    public static bool Valid(Cotizacion q) => q.CanalVentaId is > 0 && q.CotizacionDetalle.Count > 0 && q.Subtotal >= 0 && q.DescuentoManual >= 0 && q.DescuentoPromocion >= 0 && q.OtrosCargos >= 0 && q.Total >= 0 && q.CotizacionDetalle.All(x => x.ProductoId > 0 && x.Cantidad > 0 && x.PrecioUnitario >= 0 && x.ImporteBruto >= 0 && x.DescuentoManual >= 0 && x.DescuentoPromocion >= 0 && x.TotalLinea >= 0 && x.ImporteBruto == Math.Round(x.Cantidad * x.PrecioUnitario, 2, MidpointRounding.AwayFromZero) && x.TotalLinea == x.ImporteBruto - x.DescuentoManual - x.DescuentoPromocion) && q.Subtotal == q.CotizacionDetalle.Sum(x => x.ImporteBruto) && q.DescuentoManual == q.CotizacionDetalle.Sum(x => x.DescuentoManual) && q.DescuentoPromocion == q.CotizacionDetalle.Sum(x => x.DescuentoPromocion) && q.Total == q.Subtotal - q.DescuentoManual - q.DescuentoPromocion + q.OtrosCargos;
    public async Task<OrderDetail?> Get(long id, CancellationToken ct)
    {
        var order = await db.Pedido.AsNoTracking().Where(x => x.PedidoId == id).Select(x => new { x.PedidoId, x.Folio, x.CotizacionId, CotizacionFolio = x.Cotizacion != null ? x.Cotizacion.Folio : null, Cliente = x.Cliente != null ? x.Cliente.Nombre : null, Canal = x.CanalVenta.Nombre, x.Estado, x.FechaPedido, x.FechaEntrega, x.Subtotal, x.DescuentoManual, x.DescuentoPromocion, x.OtrosCargos, x.Total, x.Observaciones }).SingleOrDefaultAsync(ct);
        if (order is null) return null;
        var lines = await db.PedidoDetalle.AsNoTracking().Where(x => x.PedidoId == id).OrderBy(x => x.Orden).ThenBy(x => x.PedidoDetalleId).Select(x => new OrderDetailLine(x.PedidoDetalleId, x.CotizacionDetalleId, x.ProductoId, x.PrecioProductoId, x.PromocionId, x.Descripcion, x.Cantidad, x.PrecioReferencia, x.PrecioUnitario, x.ImporteBruto, x.DescuentoManual, x.DescuentoPromocion, x.TotalLinea, x.MotivoAjustePrecio, x.Personalizacion, x.Observaciones, x.Orden)).ToListAsync(ct);
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City"));
        var late = order.FechaEntrega.HasValue && order.FechaEntrega.Value < now && order.Estado is not ("Entregado" or "Cancelado");
        return new(order.PedidoId, order.Folio, order.CotizacionId, order.CotizacionFolio, order.Cliente, order.Canal, order.Estado, order.FechaPedido, order.FechaEntrega, order.Subtotal, order.DescuentoManual, order.DescuentoPromocion, order.OtrosCargos, order.Total, order.Observaciones, lines, late);
    }
}
