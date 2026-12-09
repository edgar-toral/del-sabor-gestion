using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Catalogs;

public sealed record UnidadMedidaDto(long UnidadMedidaId, string Nombre, string Abreviatura, bool Activa);
public sealed record CategoriaInsumoDto(long CategoriaInsumoId, string Nombre, string? Descripcion, bool Activa);
public sealed record ProveedorDto(long ProveedorId, string Nombre, string? RFC, string? NombreContacto, string? Telefono, string? Email, string? Direccion, string? Notas, bool Activo, DateTime FechaCreacion);
public sealed record InsumoDto(long InsumoId, long CategoriaInsumoId, string Categoria, long UnidadBaseId, string UnidadBase, string Nombre, string? Descripcion, bool ControlaCaducidad, decimal? StockMinimo, decimal? CostoPromedio, bool Activo, DateTime FechaCreacion, DateTime? FechaModificacion);
public sealed record ProveedorInsumoDto(long ProveedorInsumoId, long ProveedorId, string Proveedor, long InsumoId, string Insumo, long UnidadMedidaId, string UnidadMedida, string? NombrePresentacion, decimal ContenidoCantidad, decimal? PrecioReferencia, bool Activo);

public sealed class UnidadMedidaRequest
{
    [Required, StringLength(100)] public string Nombre { get; init; } = string.Empty;
    [Required, StringLength(20)] public string Abreviatura { get; init; } = string.Empty;
}

public sealed class CategoriaInsumoRequest
{
    [Required, StringLength(100)] public string Nombre { get; init; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; init; }
}

public sealed class ProveedorRequest
{
    [Required, StringLength(200)] public string Nombre { get; init; } = string.Empty;
    [StringLength(20)] public string? RFC { get; init; }
    [StringLength(150)] public string? NombreContacto { get; init; }
    [StringLength(50)] public string? Telefono { get; init; }
    private string? email;
    [EmailAddress, StringLength(200)] public string? Email { get => email; init => email = string.IsNullOrWhiteSpace(value) ? null : value.Trim(); }
    [StringLength(500)] public string? Direccion { get; init; }
    [StringLength(1000)] public string? Notas { get; init; }
}

public sealed class InsumoRequest
{
    [Range(1, long.MaxValue)] public long CategoriaInsumoId { get; init; }
    [Range(1, long.MaxValue)] public long UnidadBaseId { get; init; }
    [Required, StringLength(200)] public string Nombre { get; init; } = string.Empty;
    [StringLength(1000)] public string? Descripcion { get; init; }
    public bool ControlaCaducidad { get; init; }
    [Range(0, double.MaxValue)] public decimal? StockMinimo { get; init; }
}

public sealed class ProveedorInsumoRequest
{
    [Range(1, long.MaxValue)] public long ProveedorId { get; init; }
    [Range(1, long.MaxValue)] public long InsumoId { get; init; }
    [Range(1, long.MaxValue)] public long UnidadMedidaId { get; init; }
    [StringLength(150)] public string? NombrePresentacion { get; init; }
    [Range(typeof(decimal), "0.0001", "99999999999999")] public decimal ContenidoCantidad { get; init; }
    [Range(0, double.MaxValue)] public decimal? PrecioReferencia { get; init; }
}
