using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Promotions.Dtos;

public sealed class PromotionRequest : IValidatableObject
{
    [Required, StringLength(200)] public string Nombre { get; init; } = "";
    [StringLength(1000)] public string? Descripcion { get; init; }
    [Required] public string TipoPromocion { get; init; } = "";
    public decimal? PorcentajeDescuento { get; init; }
    public decimal? MontoDescuento { get; init; }
    public decimal? PrecioFijo { get; init; }
    public int? CantidadLleva { get; init; }
    public int? CantidadPaga { get; init; }
    public string? ReglaBeneficio { get; init; }
    public string? AgrupacionNxM { get; init; }
    [Required] public DateOnly? FechaInicio { get; init; }
    [Required] public DateOnly? FechaFin { get; init; }
    [Range(1, int.MaxValue)] public int Prioridad { get; init; }
    [Required] public List<long>? ProductoIds { get; init; }
    [Required] public List<long>? CategoriaIds { get; init; }
    [Required] public List<long>? CanalIds { get; init; }
    [Required] public List<int>? DiasSemana { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoPromocion is not ("Porcentaje" or "MontoFijo" or "PrecioFijo" or "NxM")) yield return new("Tipo de promoción inválido.", [nameof(TipoPromocion)]);
        if (FechaInicio.HasValue && FechaFin < FechaInicio) yield return new("La fecha final no puede ser anterior al inicio.", [nameof(FechaFin)]);
        if (ProductoIds is not null && CategoriaIds is not null && ProductoIds.Count + CategoriaIds.Count == 0) yield return new("Selecciona al menos un producto o categoría.");
        if (new[] { ProductoIds, CategoriaIds, CanalIds }.Any(ids => ids is not null && (ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Count))) yield return new("Los alcances deben contener identificadores válidos y sin duplicados.");
        if (DiasSemana is not null && (DiasSemana.Any(day => day is < 1 or > 7) || DiasSemana.Distinct().Count() != DiasSemana.Count)) yield return new("Los días deben estar entre 1 y 7, sin duplicados.", [nameof(DiasSemana)]);
        if (TipoPromocion == "Porcentaje" && (PorcentajeDescuento is null or <= 0 or > 100)) yield return new("El porcentaje debe ser mayor que 0 y no mayor que 100.", [nameof(PorcentajeDescuento)]);
        if (TipoPromocion == "MontoFijo" && (MontoDescuento is null or <= 0)) yield return new("El monto de descuento debe ser mayor que cero.", [nameof(MontoDescuento)]);
        if ((TipoPromocion == "PrecioFijo" || TipoPromocion == "NxM" && ReglaBeneficio == "PrecioFijo") && (PrecioFijo is null or < 0)) yield return new("Indica un precio fijo mayor o igual a cero.", [nameof(PrecioFijo)]);
        if (TipoPromocion == "NxM" && (CantidadLleva is null || CantidadPaga is null or <= 0 || CantidadLleva <= CantidadPaga)) yield return new("La cantidad que lleva debe ser mayor que la que paga, y esta mayor que cero.");
        if (TipoPromocion == "NxM" && ReglaBeneficio is not ("MenorPrecio" or "MismoPrecio" or "PrecioFijo")) yield return new("Selecciona una regla de beneficio válida.", [nameof(ReglaBeneficio)]);
        if (TipoPromocion == "NxM" && AgrupacionNxM is not ("ProductosElegibles" or "MismoProducto")) yield return new("Selecciona una agrupación válida.", [nameof(AgrupacionNxM)]);
        if (TipoPromocion != "Porcentaje" && PorcentajeDescuento.HasValue || TipoPromocion != "MontoFijo" && MontoDescuento.HasValue || TipoPromocion != "PrecioFijo" && !(TipoPromocion == "NxM" && ReglaBeneficio == "PrecioFijo") && PrecioFijo.HasValue || TipoPromocion != "NxM" && (CantidadLleva.HasValue || CantidadPaga.HasValue || ReglaBeneficio is not null || AgrupacionNxM is not null)) yield return new("Los campos de beneficio no corresponden al tipo elegido.");
        if (PorcentajeDescuento.HasValue && decimal.Round(PorcentajeDescuento.Value, 4) != PorcentajeDescuento || MontoDescuento.HasValue && (MontoDescuento > 9999999999999999.99m || decimal.Round(MontoDescuento.Value, 2) != MontoDescuento) || PrecioFijo.HasValue && (PrecioFijo > 9999999999999999.99m || decimal.Round(PrecioFijo.Value, 2) != PrecioFijo)) yield return new("Revisa la precisión y el límite de los importes.");
    }
}
public sealed class PromotionStatusRequest { [Required] public bool? Activa { get; init; } }
public sealed record PromotionOption(long Id, string Nombre, bool Activo);
public sealed record PromotionOptions(List<PromotionOption> Productos, List<PromotionOption> Categorias, List<PromotionOption> Canales);
public sealed record PromotionDto(long PromocionId, string Nombre, string? Descripcion, string TipoPromocion, decimal? PorcentajeDescuento, decimal? MontoDescuento, decimal? PrecioFijo, int? CantidadLleva, int? CantidadPaga, string? ReglaBeneficio, string? AgrupacionNxM, DateTime FechaInicio, DateTime FechaFin, int Prioridad, bool Activa, DateTime FechaCreacion, DateTime? FechaModificacion, string Estado, List<PromotionOption> Productos, List<PromotionOption> Categorias, List<PromotionOption> Canales, List<int> DiasSemana);
