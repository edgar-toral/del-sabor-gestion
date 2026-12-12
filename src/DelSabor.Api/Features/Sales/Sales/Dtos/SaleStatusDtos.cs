using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Sales.Dtos;

public sealed class SaleStatusRequest { [Required, StringLength(30)] public string Estado { get; init; } = ""; }
public sealed record SaleStatusResult(long VentaId, string EstadoAnterior, string EstadoActual);
