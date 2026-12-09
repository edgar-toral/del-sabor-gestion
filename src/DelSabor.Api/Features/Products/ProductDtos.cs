using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Products;

public sealed record CategoriaProductoDto(long CategoriaProductoId, string Nombre, string? Descripcion, bool Activa);
public sealed record ProductoDto(long ProductoId, long CategoriaProductoId, string Categoria, string Nombre, string? Descripcion, string TipoProducto, bool EsPersonalizable, int? TiempoPreparacionMin, bool Activo, DateTime FechaCreacion, DateTime? FechaModificacion);
public sealed record RecetaDto(long RecetaId, string Nombre, string? Descripcion, decimal RendimientoCantidad, string UnidadRendimiento, int? TiempoPreparacionMin, int Version, bool Activa, DateTime FechaCreacion);
public sealed record IngredienteRecetaDto(long RecetaIngredienteId, long InsumoId, string Insumo, long UnidadMedidaId, string Unidad, decimal Cantidad, bool EsOpcional, string? Observaciones, decimal? CostoPromedio, bool CostoDisponible);
public sealed record RecetaDetalleDto(RecetaDto Receta, List<IngredienteRecetaDto> Ingredientes);
public sealed record ProductoRecetaDto(long ProductoRecetaId, long ProductoId, long RecetaId, string Receta, decimal FactorRendimiento, bool EsPrincipal);
public sealed record ProductoPresentacionDto(long ProductoPresentacionId, long InsumoId, string Insumo, long UnidadMedidaId, string Unidad, decimal Cantidad, bool Obligatorio, decimal? CostoPromedio, bool CostoDisponible);
public sealed record CostoFaltanteDto(long InsumoId, string Nombre, string Motivo);
public sealed record CostoProductoDto(long ProductoId, decimal? CostoReceta, decimal? RendimientoReceta, decimal? CostoIngredientesUnidad, decimal? CostoPresentacionUnidad, decimal? CostoDirectoUnidad, bool Completo, List<CostoFaltanteDto> CostosFaltantes);

public sealed class CategoriaProductoRequest { [Required, StringLength(100)] public string Nombre { get; init; } = string.Empty; [StringLength(500)] public string? Descripcion { get; init; } }
public sealed class ProductoRequest { [Range(1, long.MaxValue)] public long CategoriaProductoId { get; init; } [Required, StringLength(200)] public string Nombre { get; init; } = string.Empty; [StringLength(1000)] public string? Descripcion { get; init; } [Required, RegularExpression("^(Estandar|Personalizado|Postre|Cupcake|Otro)$")] public string TipoProducto { get; init; } = "Estandar"; public bool EsPersonalizable { get; init; } [Range(0, int.MaxValue)] public int? TiempoPreparacionMin { get; init; } }
public sealed class IngredienteRequest { [Range(1, long.MaxValue)] public long InsumoId { get; init; } [Range(1, long.MaxValue)] public long UnidadMedidaId { get; init; } [Range(typeof(decimal), "0.0001", "999999999999")] public decimal Cantidad { get; init; } public bool EsOpcional { get; init; } [StringLength(500)] public string? Observaciones { get; init; } }
public sealed class RecetaRequest { [Required, StringLength(200)] public string Nombre { get; init; } = string.Empty; [StringLength(1000)] public string? Descripcion { get; init; } [Range(typeof(decimal), "0.0001", "999999999999")] public decimal RendimientoCantidad { get; init; } [Required, StringLength(50)] public string UnidadRendimiento { get; init; } = string.Empty; [Range(0, int.MaxValue)] public int? TiempoPreparacionMin { get; init; } [Range(1, int.MaxValue)] public int Version { get; init; } = 1; public List<IngredienteRequest> Ingredientes { get; init; } = []; }
public sealed class ProductoRecetaRequest { [Range(1, long.MaxValue)] public long RecetaId { get; init; } [Range(typeof(decimal), "0.0001", "999999999999")] public decimal FactorRendimiento { get; init; } = 1; public bool EsPrincipal { get; init; } }
public sealed class ProductoPresentacionRequest { [Range(1, long.MaxValue)] public long InsumoId { get; init; } [Range(1, long.MaxValue)] public long UnidadMedidaId { get; init; } [Range(typeof(decimal), "0.0001", "999999999999")] public decimal Cantidad { get; init; } public bool Obligatorio { get; init; } = true; }
