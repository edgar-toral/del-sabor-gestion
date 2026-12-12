using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Sales.Dtos;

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
public sealed record QuoteDetail(QuoteListItem Cotizacion, string? Observaciones, List<QuoteDetailLine> Items, OrderSummary? Pedido)
{
    public SaleReference? Venta { get; init; }
}
public sealed record QuoteDetailLine(long CotizacionDetalleId, long ProductoId, long? PrecioProductoId, long? PromocionId, string? Promocion, string? Descripcion, decimal Cantidad, decimal? PrecioReferencia, decimal PrecioUnitario, decimal ImporteBruto, decimal DescuentoManual, decimal DescuentoPromocion, decimal TotalLinea, string? MotivoAjustePrecio, string? Personalizacion, string? Observaciones, int Orden);
public sealed class QuoteSaveRequest : IValidatableObject
{
    [Required] public CartRequest? Carrito { get; init; }
    public DateOnly? VigenciaHasta { get; init; }
    public DateOnly? FechaEvento { get; init; }
    [StringLength(100)] public string? TipoEvento { get; init; }
    [StringLength(2000)] public string? Observaciones { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Carrito?.Fecha is null) yield return new("Indica la fecha de cotización.", [nameof(Carrito)]);
        if (VigenciaHasta.HasValue && Carrito?.Fecha is { } date && VigenciaHasta < date) yield return new("La vigencia no puede ser anterior a la fecha de cotización.", [nameof(VigenciaHasta)]);
        if (Carrito?.Items is not null && Carrito.Items.Any(x => x is not null && ((x.MotivoPrecio?.Length ?? 0) > 500 || (x.Personalizacion?.Length ?? 0) > 2000 || (x.Notas?.Length ?? 0) > 1000))) yield return new("El motivo de precio admite hasta 500 caracteres, la personalización 2000 y las notas 1000.", [nameof(Carrito)]);
    }
}
public sealed record QuoteSaved(long CotizacionId, string? Folio, string Estado, decimal Total);
public sealed class QuoteStatusRequest { [Required, StringLength(30)] public string Estado { get; init; } = ""; [StringLength(1000)] public string? Motivo { get; init; } }
public sealed record QuoteStatusResult(long CotizacionId, string EstadoAnterior, string EstadoActual);
public sealed record QuotePage(List<QuoteListItem> Items, int Page, int PageSize, int TotalItems);
public sealed record QuoteOption(long Id, string Nombre, bool Activo);
public sealed record QuoteOptions(List<QuoteOption> Clientes, List<QuoteOption> Canales);
