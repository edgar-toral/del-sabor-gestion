using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Promotions.Services;

public sealed class PromotionEvaluationService(DelSaborDbContext db, ILogger<PromotionEvaluationService> logger)
{
    private sealed class Unit(int line, long product, long category, decimal price)
    {
        public int Line = line; public long Product = product; public long Category = category; public decimal Price = price;
        public long? PromotionId; public string? PromotionName; public decimal Discount;
    }

    public async Task<PromotionEvaluationResponse?> Evaluate(PromotionEvaluationRequest request, CancellationToken ct)
    {
        var items = request.Items!;
        var ids = items.Select(x => x.ProductoId).Distinct().ToArray();
        var products = await db.Producto.AsNoTracking().Where(x => ids.Contains(x.ProductoId) && x.Activo)
            .Select(x => new { x.ProductoId, x.CategoriaProductoId }).ToDictionaryAsync(x => x.ProductoId, ct);
        if (products.Count != ids.Length) return null;
        var date = request.Fecha ?? PricingService.Today();
        var day = date.ToDateTime(TimeOnly.MinValue);
        var promotions = await db.Promocion.AsNoTracking()
            .Where(x => x.Activa && x.FechaInicio.Date <= day && x.FechaFin.Date >= day)
            .Include(x => x.PromocionDiaSemana).Include(x => x.PromocionCanal)
            .Include(x => x.PromocionProducto).Include(x => x.PromocionCategoriaProducto)
            .AsSplitQuery().ToListAsync(ct);
        var units = items.SelectMany((item, index) => Enumerable.Range(0, item.Cantidad)
            .Select(_ => new Unit(index, item.ProductoId, products[item.ProductoId].CategoriaProductoId, item.PrecioUnitario))).ToList();
        var candidates = promotions.Where(x => PromotionTemporalEligibility.IsApplicableOnDate(x, date)
            && (!x.PromocionCanal.Any() || x.PromocionCanal.Any(c => c.CanalVentaId == request.CanalVentaId)))
            .OrderBy(x => x.Prioridad).ThenByDescending(x => x.PromocionId).ToList();
        foreach (var promotion in candidates)
        {
            if (!Valid(promotion)) { logger.LogWarning("Promoción {PromocionId} ignorada por configuración inválida", promotion.PromocionId); continue; }
            var productIds = promotion.PromocionProducto.Select(x => x.ProductoId).ToHashSet();
            var categoryIds = promotion.PromocionCategoriaProducto.Select(x => x.CategoriaProductoId).ToHashSet();
            var eligible = units.Where(u => u.PromotionId is null && (productIds.Contains(u.Product) || categoryIds.Contains(u.Category))).ToList();
            if (promotion.TipoPromocion == "NxM") ApplyGroups(promotion, eligible);
            else if (promotion.TipoPromocion == "MontoFijo")
            {
                var remaining = promotion.MontoDescuento!.Value;
                foreach (var unit in eligible.Where(u => u.Price > 0))
                {
                    if (remaining <= 0) break;
                    var discount = Math.Min(unit.Price, remaining); Assign(unit, promotion, discount); remaining -= discount;
                }
            }
            else foreach (var unit in eligible)
            {
                var discount = promotion.TipoPromocion == "Porcentaje" ? Math.Round(unit.Price * promotion.PorcentajeDescuento!.Value / 100m, 2, MidpointRounding.AwayFromZero) : Math.Max(0, unit.Price - promotion.PrecioFijo!.Value);
                if (discount > 0) Assign(unit, promotion, discount);
            }
        }
        static List<AppliedPromotion> Applied(IEnumerable<Unit> source) => source.Where(x => x.PromotionId.HasValue && x.Discount > 0).GroupBy(x => (x.PromotionId, x.PromotionName)).Select(g => new AppliedPromotion(g.Key.PromotionId!.Value, g.Key.PromotionName!, g.Sum(x => x.Discount))).ToList();
        var lines = items.Select((x, i) => { var group = units.Where(u => u.Line == i).ToList(); var gross = x.Cantidad * x.PrecioUnitario; var discount = group.Sum(u => u.Discount); return new PromotionEvaluationLine(x.ProductoId, x.Cantidad, x.PrecioUnitario, gross, discount, gross - discount, Applied(group)); }).ToList();
        var subtotal = lines.Sum(x => x.ImporteBruto); var totalDiscount = lines.Sum(x => x.DescuentoPromocion);
        return new(subtotal, totalDiscount, subtotal - totalDiscount, Applied(units), lines);
    }

    private static bool Valid(Promocion p) => p.Prioridad > 0 && (p.PromocionProducto.Any() || p.PromocionCategoriaProducto.Any()) && p.TipoPromocion switch
    {
        "Porcentaje" => p.PorcentajeDescuento is > 0 and <= 100,
        "MontoFijo" => p.MontoDescuento is > 0,
        "PrecioFijo" => p.PrecioFijo is >= 0,
        "NxM" => p.CantidadPaga is > 0 && p.CantidadLleva > p.CantidadPaga && p.AgrupacionNxM is "ProductosElegibles" or "MismoProducto" && p.ReglaBeneficio is "MenorPrecio" or "MismoPrecio" or "PrecioFijo" && (p.ReglaBeneficio != "PrecioFijo" || p.PrecioFijo is >= 0),
        _ => false
    };
    private static void Assign(Unit u, Promocion p, decimal discount) { u.PromotionId = p.PromocionId; u.PromotionName = p.Nombre; u.Discount = discount; }
    private static void ApplyGroups(Promocion p, List<Unit> eligible)
    {
        // MismoPrecio exige unidades con idéntico precio; MismoProducto agrega también esa restricción de producto.
        var buckets = eligible.GroupBy(u => (Product: p.AgrupacionNxM == "MismoProducto" ? u.Product : 0, Price: p.ReglaBeneficio == "MismoPrecio" ? u.Price : -1));
        var take = p.CantidadLleva!.Value; var benefit = take - p.CantidadPaga!.Value;
        foreach (var bucket in buckets)
        {
            var ordered = bucket.OrderByDescending(u => u.Price).ThenBy(u => u.Line).ToList();
            for (var start = 0; start <= ordered.Count - take; start += take)
            {
                var group = ordered.Skip(start).Take(take).ToList();
                foreach (var unit in group) Assign(unit, p, 0);
                foreach (var unit in group.OrderBy(u => u.Price).ThenBy(u => u.Line).Take(benefit))
                    unit.Discount = p.ReglaBeneficio == "PrecioFijo" ? Math.Max(0, unit.Price - p.PrecioFijo!.Value) : unit.Price;
            }
        }
    }
}
