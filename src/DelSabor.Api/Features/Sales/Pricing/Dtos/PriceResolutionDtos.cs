using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Pricing.Dtos;

public sealed class PriceResolutionRequest
{
    [Range(1, long.MaxValue)] public long ProductoId { get; init; }
    [Range(1, long.MaxValue)] public long? ClienteId { get; init; }
    [Range(1, long.MaxValue)] public long? CanalVentaId { get; init; }
    [Required, Range(typeof(decimal), "0.0000000000000000000000000001", "79228162514264337593543950335")] public decimal? Cantidad { get; init; }
    public DateOnly? Fecha { get; init; }
}

public sealed record PriceResolutionResponse(long ProductoId, long? ClienteId, long? CanalVentaId, decimal Cantidad, DateOnly Fecha, bool PrecioEncontrado, decimal? Precio, long? PrecioReglaId, string? TipoPrecio, int? Prioridad, string? Motivo);
public sealed record PriceRuleDiagnostic(long PrecioReglaId, string TipoPrecio, decimal Precio, int Prioridad, bool Elegible, string? Razon);
public sealed record PriceResolutionDiagnostic(PriceResolutionResponse Resultado, List<PriceRuleDiagnostic> Reglas);
