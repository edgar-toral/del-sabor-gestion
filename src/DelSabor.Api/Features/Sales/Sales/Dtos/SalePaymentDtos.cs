using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Orders.Dtos;

namespace DelSabor.Api.Features.Sales.Sales.Dtos;

public sealed class CreateSalePaymentRequest : IValidatableObject
{
    [Range(1, long.MaxValue)] public long MedioPagoId { get; init; }
    [Required] public string TipoPago { get; init; } = "";
    public decimal Monto { get; init; }
    [Required] public DateTime? FechaPago { get; init; }
    [StringLength(200)] public string? Referencia { get; init; }
    [StringLength(1000)] public string? Observaciones { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoPago is not ("PagoVenta" or "Abono" or "Liquidacion")) yield return new("Tipo de pago inválido.", [nameof(TipoPago)]);
        if (Monto <= 0 || Monto > 9999999999999999.99m || decimal.Round(Monto, 2) != Monto) yield return new("El monto debe ser mayor que cero y tener máximo dos decimales.", [nameof(Monto)]);
        if (FechaPago is { Year: < 1900 }) yield return new("Indica una fecha de pago válida.", [nameof(FechaPago)]);
    }
}
public sealed record SalePaymentResult(long PagoClienteId, long VentaId, OrderPaymentSummary Resumen);
