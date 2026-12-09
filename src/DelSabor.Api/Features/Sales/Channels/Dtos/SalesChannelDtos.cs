using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Channels.Dtos;

public sealed record SalesChannelListItem(long CanalVentaId, string Nombre, string? Descripcion, decimal? ComisionPorcentaje, bool Activo, DateTime FechaCreacion, DateTime? FechaModificacion);
public sealed record SalesChannelDetail(long CanalVentaId, string Nombre, string? Descripcion, decimal? ComisionPorcentaje, bool Activo, DateTime FechaCreacion, DateTime? FechaModificacion);

public abstract class SalesChannelRequest : IValidatableObject
{
    [Required, StringLength(100)] public string Nombre { get; init; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; init; }
    [Range(typeof(decimal), "0", "100")] public decimal? ComisionPorcentaje { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ComisionPorcentaje is decimal value && decimal.Round(value, 4) != value)
            yield return new ValidationResult("La comisión admite hasta cuatro decimales.", [nameof(ComisionPorcentaje)]);
    }
}

public sealed class CreateSalesChannelRequest : SalesChannelRequest;
public sealed class UpdateSalesChannelRequest : SalesChannelRequest;

public sealed class SalesChannelStatusRequest
{
    [Required] public bool? Activo { get; init; }
}
