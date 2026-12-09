using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.ProductCatalog;

public sealed record ProductCategoryDto(long CategoriaProductoId, string Nombre, string? Descripcion, bool Activa, DateTime FechaCreacion, DateTime? FechaModificacion);
public sealed record ProductDto(long ProductoId, long CategoriaProductoId, string Categoria, string Nombre, string? Descripcion, string? TipoProducto, bool EsPersonalizable, bool Activo, DateTime FechaCreacion, DateTime? FechaModificacion);
public sealed class ProductCategoryRequest { [Required, StringLength(100)] public string Nombre { get; init; } = ""; [StringLength(500)] public string? Descripcion { get; init; } }
public sealed class ProductRequest { [Range(1, long.MaxValue)] public long CategoriaProductoId { get; init; } [Required, StringLength(200)] public string Nombre { get; init; } = ""; [StringLength(1000)] public string? Descripcion { get; init; } [Required, RegularExpression("^(Estandar|Personalizado|Postre|Cupcake|Complemento|Otro)$")] public string TipoProducto { get; init; } = ""; public bool EsPersonalizable { get; init; } }
public sealed class CatalogStatusRequest { [Required] public bool? Activo { get; init; } }
