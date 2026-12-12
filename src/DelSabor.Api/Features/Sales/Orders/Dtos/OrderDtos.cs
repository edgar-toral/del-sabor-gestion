using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Sales.Dtos;

namespace DelSabor.Api.Features.Sales.Orders.Dtos;

public sealed class CreateOrderRequest { public DateTime? FechaEntrega { get; init; } }
public sealed class CreateDirectOrderRequest : IValidatableObject
{
    [Required] public CartRequest? Carrito { get; init; }
    [Required] public DateTime? FechaEntrega { get; init; }
    [StringLength(2000)] public string? Observaciones { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Carrito?.Items is not null && Carrito.Items.Any(x => x is not null && ((x.MotivoPrecio?.Length ?? 0) > 500 || (x.Personalizacion?.Length ?? 0) > 2000 || (x.Notas?.Length ?? 0) > 1000))) yield return new("El motivo de precio admite hasta 500 caracteres, la personalización 2000 y las notas 1000.", [nameof(Carrito)]);
    }
}
public sealed record OrderSummary(long PedidoId, string? Folio, string Estado, decimal Total);
public sealed record OrderDetailLine(long PedidoDetalleId, long? CotizacionDetalleId, long ProductoId, long? PrecioProductoId, long? PromocionId, string? Descripcion, decimal Cantidad, decimal? PrecioReferencia, decimal PrecioUnitario, decimal ImporteBruto, decimal DescuentoManual, decimal DescuentoPromocion, decimal TotalLinea, string? MotivoAjustePrecio, string? Personalizacion, string? Observaciones, int Orden);
public sealed record OrderDetail(long PedidoId, string? Folio, long? CotizacionId, string? CotizacionFolio, string? Cliente, string Canal, string Estado, DateTime FechaPedido, DateTime? FechaEntrega, decimal Subtotal, decimal DescuentoManual, decimal DescuentoPromocion, decimal OtrosCargos, decimal Total, string? Observaciones, List<OrderDetailLine> Items, bool Atrasado)
{
    public OrderPaymentSummary? ResumenPago { get; init; }
    public SaleReference? Venta { get; init; }
}
public sealed class OrderStatusRequest { [Required, StringLength(30)] public string Estado { get; init; } = ""; }
public sealed record OrderStatusResult(long PedidoId, string EstadoAnterior, string EstadoActual);
public sealed class OrderFilters : IValidatableObject
{
    [StringLength(200)] public string? Search { get; init; }
    public string? Estado { get; init; }
    [Range(1, long.MaxValue)] public long? CanalId { get; init; }
    [Range(1, long.MaxValue)] public long? ClienteId { get; init; }
    public DateOnly? FechaDesde { get; init; }
    public DateOnly? FechaHasta { get; init; }
    public DateOnly? EntregaDesde { get; init; }
    public DateOnly? EntregaHasta { get; init; }
    public string? Operativo { get; init; }
    public string? Sort { get; init; }
    [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaDesde > FechaHasta || EntregaDesde > EntregaHasta) yield return new("La fecha inicial no puede ser posterior a la fecha final.");
        if (!string.IsNullOrEmpty(Estado) && Estado is not ("Pendiente" or "Confirmado" or "Programado" or "EnProduccion" or "Listo" or "Entregado" or "Cancelado")) yield return new("Estado inválido.", [nameof(Estado)]);
        if (!string.IsNullOrEmpty(Operativo) && Operativo is not ("Hoy" or "Manana" or "Proximos" or "Atrasados")) yield return new("Filtro operativo inválido.", [nameof(Operativo)]);
        if (!string.IsNullOrEmpty(Sort) && Sort is not ("entrega" or "fecha" or "total" or "estado")) yield return new("Orden inválido.", [nameof(Sort)]);
    }
}
public sealed record OrderListItem(long PedidoId, string? Folio, long? ClienteId, string? Cliente, long CanalVentaId, string Canal, long? CotizacionId, string? CotizacionFolio, DateTime FechaPedido, DateTime? FechaEntrega, string Estado, decimal Subtotal, decimal DescuentoPromocion, decimal DescuentoManual, decimal OtrosCargos, decimal Total, bool Atrasado);
public sealed record OrderPage(List<OrderListItem> Items, int Page, int PageSize, int TotalItems);
public sealed record OrderOption(long Id, string Nombre, bool Activo);
public sealed record OrderOptions(List<OrderOption> Clientes, List<OrderOption> Canales);
