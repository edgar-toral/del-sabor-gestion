namespace DelSabor.Api.Features.Sales.Orders.Dtos;

public sealed class CreateOrderRequest { public DateTime? FechaEntrega { get; init; } }
public sealed record OrderSummary(long PedidoId, string? Folio, string Estado, decimal Total);
public sealed record OrderDetailLine(long PedidoDetalleId, long? CotizacionDetalleId, long ProductoId, long? PrecioProductoId, long? PromocionId, string? Descripcion, decimal Cantidad, decimal? PrecioReferencia, decimal PrecioUnitario, decimal ImporteBruto, decimal DescuentoManual, decimal DescuentoPromocion, decimal TotalLinea, string? MotivoAjustePrecio, string? Personalizacion, string? Observaciones, int Orden);
public sealed record OrderDetail(long PedidoId, string? Folio, long? CotizacionId, string? CotizacionFolio, string? Cliente, string Canal, string Estado, DateTime FechaPedido, DateTime? FechaEntrega, decimal Subtotal, decimal DescuentoManual, decimal DescuentoPromocion, decimal OtrosCargos, decimal Total, string? Observaciones, List<OrderDetailLine> Items);
