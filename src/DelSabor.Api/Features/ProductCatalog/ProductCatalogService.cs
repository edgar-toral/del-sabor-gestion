using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.ProductCatalog;

public sealed class ProductCatalogService(DelSaborDbContext db)
{
    public async Task<List<ProductCategoryDto>> Categories(string? search, bool? active, CancellationToken ct)
    {
        var term = search?.Trim().ToUpperInvariant();
#pragma warning disable CA1304, CA1311, CA1862
        return await db.CategoriaProducto.AsNoTracking().Where(x => (!active.HasValue || x.Activa == active) && (string.IsNullOrEmpty(term) || x.Nombre.ToUpper().Contains(term))).OrderBy(x => x.Nombre).Select(x => new ProductCategoryDto(x.CategoriaProductoId, x.Nombre, x.Descripcion, x.Activa, x.FechaCreacion, x.FechaModificacion)).ToListAsync(ct);
#pragma warning restore CA1304, CA1311, CA1862
    }
    public async Task<ProductCategoryDto?> Category(long id, CancellationToken ct) { var x = await db.CategoriaProducto.AsNoTracking().SingleOrDefaultAsync(x => x.CategoriaProductoId == id, ct); return x is null ? null : Map(x); }
    public async Task<(ProductCategoryDto? Item, bool Conflict)> SaveCategory(long? id, ProductCategoryRequest request, CancellationToken ct)
    {
        var name = request.Nombre.Trim(); var normalized = name.ToUpperInvariant();
        var x = id.HasValue ? await db.CategoriaProducto.FindAsync([id.Value], ct) : new CategoriaProducto { Activa = true, FechaCreacion = DateTime.UtcNow };
        if (x is null) return (null, false);
#pragma warning disable CA1304, CA1311, CA1862
        if (await db.CategoriaProducto.AnyAsync(c => c.CategoriaProductoId != id && c.Nombre.ToUpper() == normalized, ct)) return (null, true);
#pragma warning restore CA1304, CA1311, CA1862
        x.Nombre = name; x.Descripcion = Clean(request.Descripcion); if (id.HasValue) x.FechaModificacion = DateTime.UtcNow; else db.CategoriaProducto.Add(x);
        await db.SaveChangesAsync(ct); return (Map(x), false);
    }
    public async Task<bool> SetCategoryActive(long id, bool active, CancellationToken ct) { var x = await db.CategoriaProducto.FindAsync([id], ct); if (x is null) return false; if (x.Activa != active) { x.Activa = active; x.FechaModificacion = DateTime.UtcNow; await db.SaveChangesAsync(ct); } return true; }
    public async Task<List<ProductDto>> Products(string? search, long? categoryId, bool? active, CancellationToken ct)
    {
        var term = search?.Trim().ToUpperInvariant();
#pragma warning disable CA1304, CA1311, CA1862
        return await db.Producto.AsNoTracking().Where(x => (!active.HasValue || x.Activo == active) && (!categoryId.HasValue || x.CategoriaProductoId == categoryId) && (string.IsNullOrEmpty(term) || x.Nombre.ToUpper().Contains(term))).OrderBy(x => x.Nombre).Select(x => new ProductDto(x.ProductoId, x.CategoriaProductoId, x.CategoriaProducto.Nombre, x.Nombre, x.Descripcion, x.TipoProducto, x.EsPersonalizable, x.Activo, x.FechaCreacion, x.FechaModificacion)).ToListAsync(ct);
#pragma warning restore CA1304, CA1311, CA1862
    }
    public async Task<ProductDto?> Product(long id, CancellationToken ct) => await db.Producto.AsNoTracking().Where(x => x.ProductoId == id).Select(x => new ProductDto(x.ProductoId, x.CategoriaProductoId, x.CategoriaProducto.Nombre, x.Nombre, x.Descripcion, x.TipoProducto, x.EsPersonalizable, x.Activo, x.FechaCreacion, x.FechaModificacion)).SingleOrDefaultAsync(ct);
    public async Task<(ProductDto? Item, string? Error)> SaveProduct(long? id, ProductRequest request, CancellationToken ct)
    {
        var x = id.HasValue ? await db.Producto.FindAsync([id.Value], ct) : new Producto { Activo = true, FechaCreacion = DateTime.UtcNow };
        if (x is null) return (null, null);
        if (!await db.CategoriaProducto.AnyAsync(c => c.CategoriaProductoId == request.CategoriaProductoId && c.Activa, ct)) return (null, "Selecciona una categoría activa.");
        x.CategoriaProductoId = request.CategoriaProductoId; x.Nombre = request.Nombre.Trim(); x.Descripcion = Clean(request.Descripcion); x.TipoProducto = request.TipoProducto; x.EsPersonalizable = request.EsPersonalizable;
        if (id.HasValue) x.FechaModificacion = DateTime.UtcNow; else db.Producto.Add(x); await db.SaveChangesAsync(ct); return (await Product(x.ProductoId, ct), null);
    }
    public async Task<bool> SetProductActive(long id, bool active, CancellationToken ct) { var x = await db.Producto.FindAsync([id], ct); if (x is null) return false; if (x.Activo != active) { x.Activo = active; x.FechaModificacion = DateTime.UtcNow; await db.SaveChangesAsync(ct); } return true; }
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static ProductCategoryDto Map(CategoriaProducto x) => new(x.CategoriaProductoId, x.Nombre, x.Descripcion, x.Activa, x.FechaCreacion, x.FechaModificacion);
}
