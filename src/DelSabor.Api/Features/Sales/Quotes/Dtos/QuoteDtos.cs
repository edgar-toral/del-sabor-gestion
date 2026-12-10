using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Quotes.Dtos;

public sealed class QuoteFilters : IValidatableObject
{
    [StringLength(200)] public string? Search { get; init; }
    public string? Estado { get; init; }
    [Range(1, long.MaxValue)] public long? CanalId { get; init; }
    [Range(1, long.MaxValue)] public long? ClienteId { get; init; }
    public DateOnly? FechaDesde { get; init; }
    public DateOnly? FechaHasta { get; init; }
    public DateOnly? EventoDesde { get; init; }
    public DateOnly? EventoHasta { get; init; }
    public string? Vigencia { get; init; }
    [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    public string? Sort { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaDesde > FechaHasta || EventoDesde > EventoHasta) yield return new("La fecha inicial no puede ser posterior a la fecha final.");
        if (!string.IsNullOrEmpty(Estado) && Estado is not ("Borrador" or "Enviada" or "Aceptada" or "Rechazada" or "Expirada" or "Cancelada")) yield return new("Estado inválido.", [nameof(Estado)]);
        if (!string.IsNullOrEmpty(Vigencia) && Vigencia is not ("Vigente" or "Vencida")) yield return new("Vigencia inválida.", [nameof(Vigencia)]);
        if (!string.IsNullOrEmpty(Sort) && Sort is not ("fecha" or "evento" or "total" or "estado")) yield return new("Orden inválido.", [nameof(Sort)]);
    }
}
public sealed record QuoteListItem(long CotizacionId, string? Folio, long? ClienteId, string? Cliente, long? CanalVentaId, string? Canal, DateTime FechaCotizacion, DateTime? VigenciaHasta, DateTime? FechaEvento, string? TipoEvento, string Estado, decimal Subtotal, decimal DescuentoPromocion, decimal DescuentoManual, decimal OtrosCargos, decimal Total, bool Vencida);
public sealed record QuoteDetail(QuoteListItem Cotizacion, string? Observaciones);
public sealed record QuotePage(List<QuoteListItem> Items, int Page, int PageSize, int TotalItems);
public sealed record QuoteOption(long Id, string Nombre, bool Activo);
public sealed record QuoteOptions(List<QuoteOption> Clientes, List<QuoteOption> Canales);
