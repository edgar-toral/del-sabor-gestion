using DelSabor.Api.Features.Sales.Channels.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Channels.Services;

public sealed class SalesChannelService(DelSaborDbContext db)
{
    public async Task<List<SalesChannelListItem>> List(CancellationToken ct, bool? activo = null, string? search = null)
    {
        var term = search?.Trim().ToUpperInvariant();
#pragma warning disable CA1304, CA1311
        return await db.CanalVenta.AsNoTracking()
            .Where(x => (!activo.HasValue || x.Activo == activo.Value) && (string.IsNullOrEmpty(term) || x.Nombre.ToUpper().Contains(term)))
            .OrderBy(x => x.Nombre).Select(x => new SalesChannelListItem(x.CanalVentaId, x.Nombre, x.Descripcion, x.ComisionPorcentaje, x.Activo, x.FechaCreacion, x.FechaModificacion)).ToListAsync(ct);
#pragma warning restore CA1304, CA1311
    }

    public async Task<SalesChannelDetail?> Get(long id, CancellationToken ct)
    {
        var entity = await db.CanalVenta.AsNoTracking().SingleOrDefaultAsync(x => x.CanalVentaId == id, ct);
        return entity is null ? null : Map(entity);
    }

    public async Task<(SalesChannelDetail? Item, bool Conflict)> Save(long? id, SalesChannelRequest request, CancellationToken ct)
    {
        var name = request.Nombre.Trim();
        var entity = id is null ? new CanalVenta { Activo = true, FechaCreacion = DateTime.UtcNow } : await db.CanalVenta.FindAsync([id.Value], ct);
        if (entity is null) return (null, false);
        var normalizedName = name.ToUpperInvariant();
        // SQL Server traduce ToUpper a UPPER; las sobrecargas con cultura o StringComparison no se traducen.
#pragma warning disable CA1304, CA1311, CA1862
        if (await db.CanalVenta.AnyAsync(x => x.Nombre.ToUpper() == normalizedName && x.CanalVentaId != id, ct)) return (null, true);
#pragma warning restore CA1304, CA1311, CA1862
        entity.Nombre = name;
        entity.Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim();
        entity.ComisionPorcentaje = request.ComisionPorcentaje;
        if (id is null) db.CanalVenta.Add(entity); else entity.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (Map(entity), false);
    }

    public async Task<bool> SetActive(long id, bool active, CancellationToken ct)
    {
        var entity = await db.CanalVenta.FindAsync([id], ct);
        if (entity is null) return false;
        if (entity.Activo != active) { entity.Activo = active; entity.FechaModificacion = DateTime.UtcNow; await db.SaveChangesAsync(ct); }
        return true;
    }

    private static SalesChannelDetail Map(CanalVenta x) => new(x.CanalVentaId, x.Nombre, x.Descripcion, x.ComisionPorcentaje, x.Activo, x.FechaCreacion, x.FechaModificacion);
}
