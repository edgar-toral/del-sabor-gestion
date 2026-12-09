using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Pricing.Dtos;

public sealed class PriceRequest : IValidatableObject
{
    [Range(1, long.MaxValue)] public long ProductoId { get; init; }
    public long? ClienteId { get; init; }
    public long? CanalVentaId { get; init; }
    [Required] public string TipoPrecio { get; init; } = "";
    public decimal? CantidadMinima { get; init; }
    public decimal? CantidadMaxima { get; init; }
    [Required, Range(typeof(decimal), "0", "9999999999999999.99")] public decimal? Precio { get; init; }
    [Required] public DateOnly? FechaInicio { get; init; }
    public DateOnly? FechaFin { get; init; }
    [Range(1, int.MaxValue)] public int Prioridad { get; init; }
    [StringLength(500)] public string? Motivo { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoPrecio is not ("Base" or "Cliente" or "Canal" or "Volumen" or "Especial")) yield return new("Tipo de precio inválido.", [nameof(TipoPrecio)]);
        if (TipoPrecio == "Cliente" && (!ClienteId.HasValue || ClienteId <= 0)) yield return new("Selecciona un cliente.", [nameof(ClienteId)]);
        if (TipoPrecio == "Canal" && (!CanalVentaId.HasValue || CanalVentaId <= 0)) yield return new("Selecciona un canal.", [nameof(CanalVentaId)]);
        if (TipoPrecio != "Cliente" && ClienteId.HasValue || TipoPrecio != "Canal" && CanalVentaId.HasValue) yield return new("El cliente o canal no corresponde al tipo seleccionado.");
        if (TipoPrecio == "Volumen" && !CantidadMinima.HasValue) yield return new("La cantidad mínima es obligatoria.", [nameof(CantidadMinima)]);
        if (TipoPrecio != "Volumen" && (CantidadMinima.HasValue || CantidadMaxima.HasValue)) yield return new("Las cantidades solo aplican a volumen.");
        if (CantidadMinima is <= 0 || CantidadMaxima is <= 0 || CantidadMaxima.HasValue && (!CantidadMinima.HasValue || CantidadMaxima < CantidadMinima)) yield return new("El rango de cantidades no es válido.");
        if (CantidadMinima > 99999999999999.9999m || CantidadMaxima > 99999999999999.9999m || CantidadMinima.HasValue && decimal.Round(CantidadMinima.Value, 4) != CantidadMinima || CantidadMaxima.HasValue && decimal.Round(CantidadMaxima.Value, 4) != CantidadMaxima) yield return new("Las cantidades admiten hasta 14 enteros y cuatro decimales.");
        if (Precio.HasValue && decimal.Round(Precio.Value, 2) != Precio) yield return new("El precio admite hasta dos decimales.", [nameof(Precio)]);
        if (FechaInicio.HasValue && FechaFin < FechaInicio) yield return new("La fecha final no puede ser anterior al inicio.", [nameof(FechaFin)]);
        if (TipoPrecio == "Especial" && string.IsNullOrWhiteSpace(Motivo)) yield return new("El motivo es obligatorio para un precio especial.", [nameof(Motivo)]);
    }
}

public sealed class PriceStatusRequest { [Required] public bool? Activo { get; init; } }
public sealed record PriceDto(long PrecioProductoId, long ProductoId, string Producto, long? ClienteId, string? Cliente, long? CanalVentaId, string? Canal, string TipoPrecio, decimal? CantidadMinima, decimal? CantidadMaxima, decimal Precio, DateTime FechaInicio, DateTime? FechaFin, int Prioridad, string? Motivo, bool Activo, DateTime FechaCreacion, DateTime? FechaModificacion, string Estado);
public sealed record PriceSaveResult(PriceDto Precio, bool PosibleSolapamiento);
public sealed record PriceLookup(long Id, string Nombre, bool Activo);
public sealed record PriceLookups(List<PriceLookup> Productos, List<PriceLookup> Clientes, List<PriceLookup> Canales);
