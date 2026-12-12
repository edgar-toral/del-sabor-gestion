using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Orders.Dtos;

public sealed class CreateOrderPaymentRequest : IValidatableObject
{
    [Range(1, long.MaxValue)] public long MedioPagoId { get; init; }
    [Required] public string TipoPago { get; init; } = "";
    public decimal Monto { get; init; }
    [Required] public DateTime? FechaPago { get; init; }
    [StringLength(200)] public string? Referencia { get; init; }
    [StringLength(1000)] public string? Observaciones { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (TipoPago is not ("Anticipo" or "Abono" or "Liquidacion")) yield return new("Tipo de pago inválido.", [nameof(TipoPago)]);
        if (Monto <= 0 || Monto > 9999999999999999.99m || decimal.Round(Monto, 2) != Monto) yield return new("El monto debe ser mayor que cero y tener máximo dos decimales.", [nameof(Monto)]);
        if (FechaPago is { Year: < 1900 }) yield return new("Indica una fecha de pago válida.", [nameof(FechaPago)]);
    }
}
public sealed record OrderPaymentSummary(decimal TotalPedido, decimal TotalPagado, decimal SaldoPendiente, string EstadoFinanciero)
{
    public static OrderPaymentSummary Calculate(decimal total, decimal paid) => new(total, paid, Math.Max(0, total - paid), paid <= 0 ? "SinPago" : paid < total ? "PagoParcial" : "Pagado");
}
public sealed record OrderPaymentItem(long PagoClienteId, DateTime FechaPago, string TipoPago, string MedioPago, decimal Monto, string? Referencia, string? Observaciones, string? Usuario);
public sealed record OrderPaymentResult(long PagoClienteId, long PedidoId, OrderPaymentSummary Resumen);
public sealed record PaymentMethodOption(long Id, string Nombre);
