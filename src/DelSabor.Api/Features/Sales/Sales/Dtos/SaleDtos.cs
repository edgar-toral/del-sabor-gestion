using DelSabor.Api.Features.Sales.Orders.Dtos;
using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Cart.Dtos;

namespace DelSabor.Api.Features.Sales.Sales.Dtos;

public sealed record SaleReference(long VentaId, string? Folio);
public sealed record SaleCreated(long VentaId, string? Folio, string Estado, decimal Total, OrderPaymentSummary ResumenPago) { public PlatformEstimate? EstimacionPlataforma { get; init; } }
public sealed record PlatformEstimate(decimal? ComisionPorcentaje, decimal? ComisionEstimada, decimal? NetoEstimado)
{
    public static PlatformEstimate Calculate(decimal total, decimal? rate) { if (!rate.HasValue) return new(null, null, null); var commission = decimal.Round(total * rate.Value / 100m, 2, MidpointRounding.AwayFromZero); return new(rate, commission, total - commission); }
}
public sealed record PlatformChannel(long Id, string Nombre);
public sealed record SaleLine(long VentaDetalleId, long? PedidoDetalleId, long? CotizacionDetalleId, long ProductoId, long? PrecioProductoId, long? PromocionId, string? PromocionNombreActual, string? Descripcion, decimal Cantidad, decimal? PrecioReferencia, decimal PrecioUnitario, decimal ImporteBruto, decimal DescuentoPromocion, decimal DescuentoManual, decimal TotalLinea, string? MotivoAjustePrecio, string? Personalizacion, string? Observaciones);
public sealed record SalePayment(long PagoClienteId, DateTime FechaPago, string TipoPago, string MedioPago, decimal Monto, string? Referencia, string? Observaciones, string? Usuario);
public sealed record SaleDetail(long VentaId, string? Folio, DateTime FechaVenta, string Estado, string? Cliente, string Canal, string? Usuario, string? Observaciones, string TipoOrigen, long? PedidoId, string? PedidoFolio, long? CotizacionId, string? CotizacionFolio, decimal Subtotal, decimal DescuentoPromocion, decimal DescuentoManual, decimal OtrosCargos, decimal Total, decimal SaldoReal, OrderPaymentSummary ResumenPago, List<SaleLine> Items, List<SalePayment> Pagos) { public PlatformEstimate? EstimacionPlataforma { get; init; } }
public sealed class SaleFilters : IValidatableObject
{
    [StringLength(200)] public string? Search { get; init; }
    public string? Estado { get; init; }
    public string? EstadoFinanciero { get; init; }
    public string? Origen { get; init; }
    [Range(1, long.MaxValue)] public long? CanalId { get; init; }
    [Range(1, long.MaxValue)] public long? ClienteId { get; init; }
    public DateOnly? FechaDesde { get; init; }
    public DateOnly? FechaHasta { get; init; }
    public string? Sort { get; init; }
    [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaDesde > FechaHasta) yield return new("La fecha inicial no puede ser posterior a la final.");
        if (!string.IsNullOrEmpty(Estado) && Estado is not ("Registrada" or "Completada" or "Cancelada")) yield return new("Estado inválido.", [nameof(Estado)]);
        if (!string.IsNullOrEmpty(EstadoFinanciero) && EstadoFinanciero is not ("SinPago" or "PagoParcial" or "Pagado")) yield return new("Estado financiero inválido.", [nameof(EstadoFinanciero)]);
        if (!string.IsNullOrEmpty(Origen) && Origen is not ("Pedido" or "Cotizacion" or "Directa" or "Plataforma")) yield return new("Origen inválido.", [nameof(Origen)]);
        if (!string.IsNullOrEmpty(Sort) && Sort is not ("fecha" or "total" or "saldo")) yield return new("Orden inválido.", [nameof(Sort)]);
    }
}
public sealed record SaleListItem(long VentaId, string? Folio, DateTime FechaVenta, long? ClienteId, string? Cliente, long CanalVentaId, string Canal, string TipoOrigen, long? PedidoId, string? PedidoFolio, long? CotizacionId, string? CotizacionFolio, string Estado, decimal Subtotal, decimal DescuentoPromocion, decimal DescuentoManual, decimal OtrosCargos, decimal Total, decimal TotalPagado, decimal Saldo, string EstadoFinanciero);
public sealed record SalePage(List<SaleListItem> Items, int Page, int PageSize, int TotalItems);
public sealed class CreateDirectSaleRequest : IValidatableObject
{
    [Required] public CartRequest? Carrito { get; init; }
    [StringLength(1500)] public string? Observaciones { get; init; }
    public string TipoOrigen { get; init; } = "Directa";
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoOrigen is not ("Directa" or "Plataforma")) yield return new("Origen inválido.", [nameof(TipoOrigen)]);
        if (Carrito?.Items is not null && Carrito.Items.Any(x => x is not null && ((x.MotivoPrecio?.Length ?? 0) > 500 || (x.Personalizacion?.Length ?? 0) > 2000 || (x.Notas?.Length ?? 0) > 1000)))
            yield return new("El motivo de precio admite hasta 500 caracteres, la personalización 2000 y las notas 1000.", [nameof(Carrito)]);
    }
}
