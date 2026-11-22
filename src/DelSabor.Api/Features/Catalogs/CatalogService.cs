using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Catalogs;

public sealed class CatalogService(DelSaborDbContext db)
{
    public async Task<List<UnidadMedidaDto>> ListUnidadesAsync(string? search, bool? active, CancellationToken ct) =>
        await db.UnidadMedida.AsNoTracking().Where(x => (!active.HasValue || x.Activa == active) && (string.IsNullOrWhiteSpace(search) || x.Nombre.Contains(search) || x.Abreviatura.Contains(search))).OrderBy(x => x.Nombre).Select(x => new UnidadMedidaDto(x.UnidadMedidaId, x.Nombre, x.Abreviatura, x.Activa)).ToListAsync(ct);

    public async Task<UnidadMedidaDto?> GetUnidadAsync(long id, CancellationToken ct) =>
        await db.UnidadMedida.AsNoTracking().Where(x => x.UnidadMedidaId == id).Select(x => new UnidadMedidaDto(x.UnidadMedidaId, x.Nombre, x.Abreviatura, x.Activa)).SingleOrDefaultAsync(ct);

    public async Task<UnidadMedidaDto> SaveUnidadAsync(long? id, UnidadMedidaRequest request, CancellationToken ct)
    {
        var name = request.Nombre.Trim(); var abbreviation = request.Abreviatura.Trim();
        if (await db.UnidadMedida.AnyAsync(x => x.Nombre == name && x.UnidadMedidaId != id, ct)) throw new CatalogConflictException("Ya existe una unidad de medida con ese nombre.");
        var entity = id is null ? new UnidadMedida { Nombre = name, Abreviatura = abbreviation, Activa = true } : await db.UnidadMedida.FindAsync([id.Value], ct) ?? throw new CatalogNotFoundException("Unidad de medida no encontrada.");
        entity.Nombre = name; entity.Abreviatura = abbreviation;
        if (id is null) db.UnidadMedida.Add(entity);
        await db.SaveChangesAsync(ct); return new(entity.UnidadMedidaId, entity.Nombre, entity.Abreviatura, entity.Activa);
    }

    public async Task ToggleUnidadAsync(long id, CancellationToken ct) { var e = await db.UnidadMedida.FindAsync([id], ct) ?? throw new CatalogNotFoundException("Unidad de medida no encontrada."); e.Activa = !e.Activa; await db.SaveChangesAsync(ct); }

    public async Task<List<CategoriaInsumoDto>> ListCategoriasAsync(string? search, bool? active, CancellationToken ct) =>
        await db.CategoriaInsumo.AsNoTracking().Where(x => (!active.HasValue || x.Activa == active) && (string.IsNullOrWhiteSpace(search) || x.Nombre.Contains(search))).OrderBy(x => x.Nombre).Select(x => new CategoriaInsumoDto(x.CategoriaInsumoId, x.Nombre, x.Descripcion, x.Activa)).ToListAsync(ct);

    public async Task<CategoriaInsumoDto?> GetCategoriaAsync(long id, CancellationToken ct) => await db.CategoriaInsumo.AsNoTracking().Where(x => x.CategoriaInsumoId == id).Select(x => new CategoriaInsumoDto(x.CategoriaInsumoId, x.Nombre, x.Descripcion, x.Activa)).SingleOrDefaultAsync(ct);

    public async Task<CategoriaInsumoDto> SaveCategoriaAsync(long? id, CategoriaInsumoRequest request, CancellationToken ct)
    {
        var name = request.Nombre.Trim();
        if (await db.CategoriaInsumo.AnyAsync(x => x.Nombre == name && x.CategoriaInsumoId != id, ct)) throw new CatalogConflictException("Ya existe una categoría con ese nombre.");
        var entity = id is null ? new CategoriaInsumo { Nombre = name, Descripcion = Clean(request.Descripcion), Activa = true } : await db.CategoriaInsumo.FindAsync([id.Value], ct) ?? throw new CatalogNotFoundException("Categoría no encontrada.");
        entity.Nombre = name; entity.Descripcion = Clean(request.Descripcion);
        if (id is null) db.CategoriaInsumo.Add(entity);
        await db.SaveChangesAsync(ct); return new(entity.CategoriaInsumoId, entity.Nombre, entity.Descripcion, entity.Activa);
    }

    public async Task ToggleCategoriaAsync(long id, CancellationToken ct) { var e = await db.CategoriaInsumo.FindAsync([id], ct) ?? throw new CatalogNotFoundException("Categoría no encontrada."); e.Activa = !e.Activa; await db.SaveChangesAsync(ct); }

    public async Task<List<ProveedorDto>> ListProveedoresAsync(string? search, bool? active, CancellationToken ct) =>
        await db.Proveedor.AsNoTracking().Where(x => (!active.HasValue || x.Activo == active) && (string.IsNullOrWhiteSpace(search) || x.Nombre.Contains(search) || (x.NombreContacto ?? "").Contains(search))).OrderBy(x => x.Nombre).Select(ToProveedor()).ToListAsync(ct);

    public async Task<ProveedorDto?> GetProveedorAsync(long id, CancellationToken ct) => await db.Proveedor.AsNoTracking().Where(x => x.ProveedorId == id).Select(ToProveedor()).SingleOrDefaultAsync(ct);

    public async Task<ProveedorDto> SaveProveedorAsync(long? id, ProveedorRequest r, CancellationToken ct)
    {
        var name = r.Nombre.Trim();
        var e = id is null ? new Proveedor { Nombre = name, Activo = true, FechaCreacion = DateTime.UtcNow } : await db.Proveedor.FindAsync([id.Value], ct) ?? throw new CatalogNotFoundException("Proveedor no encontrado.");
        e.Nombre = name; e.RFC = Clean(r.RFC); e.NombreContacto = Clean(r.NombreContacto); e.Telefono = Clean(r.Telefono); e.Email = Clean(r.Email); e.Direccion = Clean(r.Direccion); e.Notas = Clean(r.Notas);
        if (id is null) db.Proveedor.Add(e);
        await db.SaveChangesAsync(ct); return Map(e);
    }

    public async Task ToggleProveedorAsync(long id, CancellationToken ct) { var e = await db.Proveedor.FindAsync([id], ct) ?? throw new CatalogNotFoundException("Proveedor no encontrado."); e.Activo = !e.Activo; await db.SaveChangesAsync(ct); }

    public async Task<List<InsumoDto>> ListInsumosAsync(string? search, long? categoryId, bool? active, bool? expiry, CancellationToken ct) =>
        await db.Insumo.AsNoTracking().Include(x => x.CategoriaInsumo).Include(x => x.UnidadBase).Where(x => (!categoryId.HasValue || x.CategoriaInsumoId == categoryId) && (!active.HasValue || x.Activo == active) && (!expiry.HasValue || x.ControlaCaducidad == expiry) && (string.IsNullOrWhiteSpace(search) || x.Nombre.Contains(search))).OrderBy(x => x.Nombre).Select(ToInsumo()).ToListAsync(ct);

    public async Task<InsumoDto?> GetInsumoAsync(long id, CancellationToken ct) => await db.Insumo.AsNoTracking().Include(x => x.CategoriaInsumo).Include(x => x.UnidadBase).Where(x => x.InsumoId == id).Select(ToInsumo()).SingleOrDefaultAsync(ct);

    public async Task<InsumoDto> SaveInsumoAsync(long? id, InsumoRequest r, CancellationToken ct)
    {
        if (!await db.CategoriaInsumo.AnyAsync(x => x.CategoriaInsumoId == r.CategoriaInsumoId && x.Activa, ct)) throw new CatalogValidationException("La categoría de insumo debe existir y estar activa.");
        if (!await db.UnidadMedida.AnyAsync(x => x.UnidadMedidaId == r.UnidadBaseId && x.Activa, ct)) throw new CatalogValidationException("La unidad base debe existir y estar activa.");
        var name = r.Nombre.Trim(); var e = id is null ? new Insumo { Nombre = name, Activo = true, FechaCreacion = DateTime.UtcNow } : await db.Insumo.FindAsync([id.Value], ct) ?? throw new CatalogNotFoundException("Insumo no encontrado.");
        e.CategoriaInsumoId = r.CategoriaInsumoId; e.UnidadBaseId = r.UnidadBaseId; e.Nombre = name; e.Descripcion = Clean(r.Descripcion); e.ControlaCaducidad = r.ControlaCaducidad; e.StockMinimo = r.StockMinimo; e.FechaModificacion = id is null ? null : DateTime.UtcNow;
        if (id is null) db.Insumo.Add(e);
        await db.SaveChangesAsync(ct); return (await GetInsumoAsync(e.InsumoId, ct))!;
    }

    public async Task ToggleInsumoAsync(long id, CancellationToken ct) { var e = await db.Insumo.FindAsync([id], ct) ?? throw new CatalogNotFoundException("Insumo no encontrado."); e.Activo = !e.Activo; e.FechaModificacion = DateTime.UtcNow; await db.SaveChangesAsync(ct); }

    public async Task<List<ProveedorInsumoDto>> ListProveedorInsumosAsync(long? providerId, long? supplyId, CancellationToken ct) =>
        await db.ProveedorInsumo.AsNoTracking().Include(x => x.Proveedor).Include(x => x.Insumo).Include(x => x.UnidadMedida).Where(x => (!providerId.HasValue || x.ProveedorId == providerId) && (!supplyId.HasValue || x.InsumoId == supplyId)).OrderBy(x => x.Proveedor.Nombre).ThenBy(x => x.Insumo.Nombre).Select(ToProveedorInsumo()).ToListAsync(ct);

    public async Task<ProveedorInsumoDto> SaveProveedorInsumoAsync(long? id, ProveedorInsumoRequest r, CancellationToken ct)
    {
        if (!await db.Proveedor.AnyAsync(x => x.ProveedorId == r.ProveedorId && x.Activo, ct)) throw new CatalogValidationException("El proveedor debe existir y estar activo.");
        if (!await db.Insumo.AnyAsync(x => x.InsumoId == r.InsumoId && x.Activo, ct)) throw new CatalogValidationException("El insumo debe existir y estar activo.");
        if (!await db.UnidadMedida.AnyAsync(x => x.UnidadMedidaId == r.UnidadMedidaId && x.Activa, ct)) throw new CatalogValidationException("La unidad de medida debe existir y estar activa.");
        var e = id is null ? new ProveedorInsumo { Activo = true } : await db.ProveedorInsumo.FindAsync([id.Value], ct) ?? throw new CatalogNotFoundException("Relación proveedor-insumo no encontrada.");
        e.ProveedorId = r.ProveedorId; e.InsumoId = r.InsumoId; e.UnidadMedidaId = r.UnidadMedidaId; e.NombrePresentacion = Clean(r.NombrePresentacion); e.ContenidoCantidad = r.ContenidoCantidad; e.PrecioReferencia = r.PrecioReferencia;
        if (id is null) db.ProveedorInsumo.Add(e);
        await db.SaveChangesAsync(ct); return (await ListProveedorInsumosAsync(null, null, ct)).Single(x => x.ProveedorInsumoId == e.ProveedorInsumoId);
    }

    public async Task ToggleProveedorInsumoAsync(long id, CancellationToken ct) { var e = await db.ProveedorInsumo.FindAsync([id], ct) ?? throw new CatalogNotFoundException("Relación proveedor-insumo no encontrada."); e.Activo = !e.Activo; await db.SaveChangesAsync(ct); }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static ProveedorDto Map(Proveedor x) => new(x.ProveedorId, x.Nombre, x.RFC, x.NombreContacto, x.Telefono, x.Email, x.Direccion, x.Notas, x.Activo, x.FechaCreacion);
    private static System.Linq.Expressions.Expression<Func<Proveedor, ProveedorDto>> ToProveedor() => x => new(x.ProveedorId, x.Nombre, x.RFC, x.NombreContacto, x.Telefono, x.Email, x.Direccion, x.Notas, x.Activo, x.FechaCreacion);
    private static System.Linq.Expressions.Expression<Func<Insumo, InsumoDto>> ToInsumo() => x => new(x.InsumoId, x.CategoriaInsumoId, x.CategoriaInsumo.Nombre, x.UnidadBaseId, x.UnidadBase.Nombre, x.Nombre, x.Descripcion, x.ControlaCaducidad, x.StockMinimo, x.CostoPromedio, x.Activo, x.FechaCreacion, x.FechaModificacion);
    private static System.Linq.Expressions.Expression<Func<ProveedorInsumo, ProveedorInsumoDto>> ToProveedorInsumo() => x => new(x.ProveedorInsumoId, x.ProveedorId, x.Proveedor.Nombre, x.InsumoId, x.Insumo.Nombre, x.UnidadMedidaId, x.UnidadMedida.Nombre, x.NombrePresentacion, x.ContenidoCantidad, x.PrecioReferencia, x.Activo);
}

public sealed class CatalogNotFoundException(string message) : Exception(message);
public sealed class CatalogConflictException(string message) : Exception(message);
public sealed class CatalogValidationException(string message) : Exception(message);
