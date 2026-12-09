using DelSabor.Api.Features.Sales.Pricing.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Pricing.Services;

public sealed class PricingService(DelSaborDbContext db)
{
    // La fecha comercial se interpreta en la zona del negocio, no en la zona del servidor.
    public static DateOnly Today() => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City")));
    private IQueryable<PrecioProducto> Query() => db.PrecioProducto.AsNoTracking().Include(x => x.Producto).Include(x => x.Cliente).Include(x => x.CanalVenta);
    public async Task<List<PriceDto>> List(long? productoId, string? tipo, long? clienteId, long? canalId, bool? active, bool vigente, string? search, CancellationToken ct)
    {
        var today = Today().ToDateTime(TimeOnly.MinValue); var tomorrow = today.AddDays(1); var term = search?.Trim();
        var query = Query().Where(x => (!productoId.HasValue || x.ProductoId == productoId) && (string.IsNullOrEmpty(tipo) || x.TipoPrecio == tipo) && (!clienteId.HasValue || x.ClienteId == clienteId) && (!canalId.HasValue || x.CanalVentaId == canalId) && (!active.HasValue || x.Activo == active) && (!vigente || x.Activo && x.FechaInicio < tomorrow && (x.FechaFin == null || x.FechaFin >= today)) && (string.IsNullOrEmpty(term) || x.Producto.Nombre.Contains(term)));
        return (await query.OrderBy(x => x.Producto.Nombre).ThenBy(x => x.Prioridad).ThenBy(x => x.PrecioProductoId).ToListAsync(ct)).Select(x => Map(x, DateOnly.FromDateTime(today))).ToList();
    }
    public async Task<PriceDto?> Get(long id, CancellationToken ct) { var x = await Query().SingleOrDefaultAsync(x => x.PrecioProductoId == id, ct); return x is null ? null : Map(x, Today()); }
    public async Task<PriceLookups> Lookups(CancellationToken ct) => new(
        await db.Producto.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new PriceLookup(x.ProductoId, x.Nombre, x.Activo)).ToListAsync(ct),
        await db.Cliente.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new PriceLookup(x.ClienteId, x.Nombre, x.Activo)).ToListAsync(ct),
        await db.CanalVenta.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new PriceLookup(x.CanalVentaId, x.Nombre, x.Activo)).ToListAsync(ct));
    public async Task<string?> ValidateReferences(PriceRequest r, PrecioProducto? current, CancellationToken ct)
    {
        if (!await db.Producto.AnyAsync(x => x.ProductoId == r.ProductoId && (x.Activo || current != null && current.ProductoId == x.ProductoId), ct)) return "Selecciona un producto activo.";
        if (r.ClienteId.HasValue && !await db.Cliente.AnyAsync(x => x.ClienteId == r.ClienteId && (x.Activo || current != null && current.ClienteId == x.ClienteId), ct)) return "Selecciona un cliente activo.";
        if (r.CanalVentaId.HasValue && !await db.CanalVenta.AnyAsync(x => x.CanalVentaId == r.CanalVentaId && (x.Activo || current != null && current.CanalVentaId == x.CanalVentaId), ct)) return "Selecciona un canal activo.";
        return null;
    }
    public async Task<(PriceSaveResult? Result, string? Error)> Save(long? id, PriceRequest r, CancellationToken ct)
    {
        var x = id.HasValue ? await db.PrecioProducto.FindAsync([id.Value], ct) : null;
        if (id.HasValue && x is null) return (null, null);
        var error = await ValidateReferences(r, x, ct); if (error is not null) return (null, error);
        var start = r.FechaInicio!.Value.ToDateTime(TimeOnly.MinValue); var end = r.FechaFin?.ToDateTime(TimeOnly.MaxValue);
        var overlap = await db.PrecioProducto.AnyAsync(p => p.Activo && p.PrecioProductoId != id && p.ProductoId == r.ProductoId && p.TipoPrecio == r.TipoPrecio && (p.ClienteId == null || r.ClienteId == null || p.ClienteId == r.ClienteId) && (p.CanalVentaId == null || r.CanalVentaId == null || p.CanalVentaId == r.CanalVentaId) && (end == null || p.FechaInicio <= end) && (p.FechaFin == null || p.FechaFin >= start) && (p.CantidadMaxima == null || r.CantidadMinima == null || p.CantidadMaxima >= r.CantidadMinima) && (r.CantidadMaxima == null || p.CantidadMinima == null || p.CantidadMinima <= r.CantidadMaxima), ct);
        x ??= new PrecioProducto { Activo = true, FechaCreacion = DateTime.UtcNow };
        x.ProductoId = r.ProductoId; x.ClienteId = r.ClienteId; x.CanalVentaId = r.CanalVentaId; x.TipoPrecio = r.TipoPrecio; x.CantidadMinima = r.CantidadMinima; x.CantidadMaxima = r.CantidadMaxima; x.Precio = r.Precio!.Value; x.FechaInicio = start; x.FechaFin = r.FechaFin?.ToDateTime(TimeOnly.MinValue); x.Prioridad = r.Prioridad; x.Motivo = string.IsNullOrWhiteSpace(r.Motivo) ? null : r.Motivo.Trim();
        if (id is null) db.PrecioProducto.Add(x); else x.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); return (new PriceSaveResult((await Get(x.PrecioProductoId, ct))!, overlap), null);
    }
    public async Task<bool> SetActive(long id, bool active, CancellationToken ct) { var x = await db.PrecioProducto.FindAsync([id], ct); if (x is null) return false; if (x.Activo != active) { x.Activo = active; x.FechaModificacion = DateTime.UtcNow; await db.SaveChangesAsync(ct); } return true; }
    private static PriceDto Map(PrecioProducto x, DateOnly today) => new(x.PrecioProductoId, x.ProductoId, x.Producto.Nombre, x.ClienteId, x.Cliente?.Nombre, x.CanalVentaId, x.CanalVenta?.Nombre, x.TipoPrecio, x.CantidadMinima, x.CantidadMaxima, x.Precio, x.FechaInicio, x.FechaFin, x.Prioridad, x.Motivo, x.Activo, x.FechaCreacion, x.FechaModificacion, !x.Activo ? "Inactivo" : DateOnly.FromDateTime(x.FechaInicio) > today ? "Programado" : x.FechaFin.HasValue && DateOnly.FromDateTime(x.FechaFin.Value) < today ? "Vencido" : "Vigente");
}
