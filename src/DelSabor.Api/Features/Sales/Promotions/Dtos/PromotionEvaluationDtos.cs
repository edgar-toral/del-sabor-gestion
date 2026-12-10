using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Promotions.Dtos;

public sealed class PromotionEvaluationRequest : IValidatableObject
{
    public long? ClienteId { get; init; }
    public long? CanalVentaId { get; init; }
    public DateOnly? Fecha { get; init; }
    [Required, MinLength(1), MaxLength(500)] public List<PromotionEvaluationItem>? Items { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (ClienteId is <= 0 || CanalVentaId is <= 0) yield return new("Los identificadores deben ser positivos.");
        if (Items is null) yield break;
        if (Items.Any(x => x is null || x.ProductoId <= 0 || x.Cantidad is <= 0 or > 10000 || x.PrecioUnitario < 0 || x.PrecioUnitario > 1000000000 || decimal.Round(x.PrecioUnitario, 2) != x.PrecioUnitario))
            yield return new("Cada producto requiere un identificador válido, cantidad entera positiva y precio entre 0 y 1000000000 con hasta dos decimales.", [nameof(Items)]);
        if (Items.Sum(x => (long)(x?.Cantidad ?? 0)) > 10000) yield return new("La evaluación admite hasta 10000 unidades.", [nameof(Items)]);
    }
}
public sealed class PromotionEvaluationItem { public long ProductoId { get; init; } public int Cantidad { get; init; } public decimal PrecioUnitario { get; init; } }
public sealed record PromotionEvaluationLine(long ProductoId, int Cantidad, decimal PrecioUnitario, decimal ImporteBruto, decimal DescuentoPromocion, decimal ImporteNeto, List<AppliedPromotion> Promociones);
public sealed record AppliedPromotion(long PromocionId, string Nombre, decimal Descuento);
public sealed record PromotionEvaluationResponse(decimal Subtotal, decimal DescuentoPromocion, decimal Total, List<AppliedPromotion> PromocionesAplicadas, List<PromotionEvaluationLine> Items);
