using DelSabor.Api.Features.Sales.Promotions.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Promotions.Services;

public sealed class PromotionService(DelSaborDbContext db)
{
    private IQueryable<Promocion> Query() => db.Promocion.AsNoTracking().Include(x => x.PromocionProducto).ThenInclude(x => x.Producto).Include(x => x.PromocionCategoriaProducto).ThenInclude(x => x.CategoriaProducto).Include(x => x.PromocionCanal).ThenInclude(x => x.CanalVenta).Include(x => x.PromocionDiaSemana).AsSplitQuery();
    public async Task<List<PromotionDto>> List(string? search, string? tipo, string? estado, long? canalId, long? categoriaId, CancellationToken ct)
    {
        var term = search?.Trim(); var today = PricingService.Today().ToDateTime(TimeOnly.MinValue); var tomorrow = today.AddDays(1);
        var query = Query().Where(x => (string.IsNullOrEmpty(term) || x.Nombre.Contains(term)) && (string.IsNullOrEmpty(tipo) || x.TipoPromocion == tipo) && (!canalId.HasValue || !x.PromocionCanal.Any() || x.PromocionCanal.Any(c => c.CanalVentaId == canalId)) && (!categoriaId.HasValue || x.PromocionCategoriaProducto.Any(c => c.CategoriaProductoId == categoriaId)));
        query = estado switch { "Inactiva" => query.Where(x => !x.Activa), "Programada" => query.Where(x => x.Activa && x.FechaInicio >= tomorrow), "Vencida" => query.Where(x => x.Activa && x.FechaFin < today), "Vigente" => query.Where(x => x.Activa && x.FechaInicio < tomorrow && x.FechaFin >= today), _ => query };
        var items = await query.OrderBy(x => x.Nombre).ThenBy(x => x.PromocionId).ToListAsync(ct); return items.Select(x => Map(x, DateOnly.FromDateTime(today))).ToList();
    }
    public async Task<PromotionDto?> Get(long id, CancellationToken ct) { var x = await Query().SingleOrDefaultAsync(x => x.PromocionId == id, ct); return x is null ? null : Map(x, PricingService.Today()); }
    public async Task<PromotionOptions> Options(CancellationToken ct) => new(await db.Producto.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new PromotionOption(x.ProductoId, x.Nombre, x.Activo)).ToListAsync(ct), await db.CategoriaProducto.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new PromotionOption(x.CategoriaProductoId, x.Nombre, x.Activa)).ToListAsync(ct), await db.CanalVenta.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new PromotionOption(x.CanalVentaId, x.Nombre, x.Activo)).ToListAsync(ct));
    public async Task<(PromotionDto? Item, string? Error)> Save(long? id, PromotionRequest r, CancellationToken ct)
    {
        var x = id.HasValue ? await db.Promocion.Include(p => p.PromocionProducto).Include(p => p.PromocionCategoriaProducto).Include(p => p.PromocionCanal).Include(p => p.PromocionDiaSemana).AsSplitQuery().SingleOrDefaultAsync(p => p.PromocionId == id, ct) : null;
        if (id.HasValue && x is null) return (null, null);
        var productIds = r.ProductoIds!; var categoryIds = r.CategoriaIds!; var channelIds = r.CanalIds!;
        var existingProducts = x?.PromocionProducto.Select(p => p.ProductoId).ToArray() ?? []; var existingCategories = x?.PromocionCategoriaProducto.Select(p => p.CategoriaProductoId).ToArray() ?? []; var existingChannels = x?.PromocionCanal.Select(p => p.CanalVentaId).ToArray() ?? [];
        if (await db.Producto.CountAsync(p => productIds.Contains(p.ProductoId) && (p.Activo || existingProducts.Contains(p.ProductoId)), ct) != productIds.Count) return (null, "Selecciona productos existentes y activos.");
        if (await db.CategoriaProducto.CountAsync(p => categoryIds.Contains(p.CategoriaProductoId) && (p.Activa || existingCategories.Contains(p.CategoriaProductoId)), ct) != categoryIds.Count) return (null, "Selecciona categorías existentes y activas.");
        if (await db.CanalVenta.CountAsync(p => channelIds.Contains(p.CanalVentaId) && (p.Activo || existingChannels.Contains(p.CanalVentaId)), ct) != channelIds.Count) return (null, "Selecciona canales existentes y activos.");
        x ??= new Promocion { Activa = true, FechaCreacion = DateTime.UtcNow };
        x.Nombre = r.Nombre.Trim(); x.Descripcion = string.IsNullOrWhiteSpace(r.Descripcion) ? null : r.Descripcion.Trim(); x.TipoPromocion = r.TipoPromocion; x.PorcentajeDescuento = r.PorcentajeDescuento; x.MontoDescuento = r.MontoDescuento; x.PrecioFijo = r.PrecioFijo; x.CantidadLleva = r.CantidadLleva; x.CantidadPaga = r.CantidadPaga; x.ReglaBeneficio = r.ReglaBeneficio; x.AgrupacionNxM = r.AgrupacionNxM; x.FechaInicio = r.FechaInicio!.Value.ToDateTime(TimeOnly.MinValue); x.FechaFin = r.FechaFin!.Value.ToDateTime(TimeOnly.MinValue); x.Prioridad = r.Prioridad;
        if (!id.HasValue) db.Promocion.Add(x); else x.FechaModificacion = DateTime.UtcNow;
        foreach (var link in x.PromocionProducto.Where(p => !productIds.Contains(p.ProductoId)).ToList()) db.PromocionProducto.Remove(link);
        foreach (var link in x.PromocionCategoriaProducto.Where(p => !categoryIds.Contains(p.CategoriaProductoId)).ToList()) db.PromocionCategoriaProducto.Remove(link);
        foreach (var link in x.PromocionCanal.Where(p => !channelIds.Contains(p.CanalVentaId)).ToList()) db.PromocionCanal.Remove(link);
        foreach (var value in productIds.Except(existingProducts)) x.PromocionProducto.Add(new PromocionProducto { ProductoId = value });
        foreach (var value in categoryIds.Except(existingCategories)) x.PromocionCategoriaProducto.Add(new PromocionCategoriaProducto { CategoriaProductoId = value });
        foreach (var value in channelIds.Except(existingChannels)) x.PromocionCanal.Add(new PromocionCanal { CanalVentaId = value });
        var days = r.DiasSemana!.ToArray();
        var existingDays = x.PromocionDiaSemana.Select(d => (int)d.DiaSemana).ToArray();
        foreach (var link in x.PromocionDiaSemana.Where(d => !days.Contains(d.DiaSemana)).ToList()) db.PromocionDiaSemana.Remove(link);
        foreach (var day in days.Except(existingDays)) x.PromocionDiaSemana.Add(new PromocionDiaSemana { DiaSemana = (byte)day });
        // SaveChanges agrupa la promoción y sus vínculos en una transacción en proveedores relacionales.
        await db.SaveChangesAsync(ct); return (await Get(x.PromocionId, ct), null);
    }
    public async Task<bool> SetActive(long id, bool active, CancellationToken ct) { var x = await db.Promocion.FindAsync([id], ct); if (x is null) return false; if (x.Activa != active) { x.Activa = active; x.FechaModificacion = DateTime.UtcNow; await db.SaveChangesAsync(ct); } return true; }
    private static PromotionDto Map(Promocion x, DateOnly today) => new(x.PromocionId, x.Nombre, x.Descripcion, x.TipoPromocion, x.PorcentajeDescuento, x.MontoDescuento, x.PrecioFijo, x.CantidadLleva, x.CantidadPaga, x.ReglaBeneficio, x.AgrupacionNxM, x.FechaInicio, x.FechaFin, x.Prioridad, x.Activa, x.FechaCreacion, x.FechaModificacion, !x.Activa ? "Inactiva" : DateOnly.FromDateTime(x.FechaInicio) > today ? "Programada" : DateOnly.FromDateTime(x.FechaFin) < today ? "Vencida" : "Vigente", x.PromocionProducto.Select(p => new PromotionOption(p.ProductoId, p.Producto.Nombre, p.Producto.Activo)).OrderBy(p => p.Nombre).ToList(), x.PromocionCategoriaProducto.Select(p => new PromotionOption(p.CategoriaProductoId, p.CategoriaProducto.Nombre, p.CategoriaProducto.Activa)).OrderBy(p => p.Nombre).ToList(), x.PromocionCanal.Select(p => new PromotionOption(p.CanalVentaId, p.CanalVenta.Nombre, p.CanalVenta.Activo)).OrderBy(p => p.Nombre).ToList(), x.PromocionDiaSemana.Select(d => (int)d.DiaSemana).OrderBy(d => d).ToList());
}
