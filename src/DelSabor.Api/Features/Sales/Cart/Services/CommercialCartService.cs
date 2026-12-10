using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Dtos;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Cart.Services;

public sealed class CommercialCartService(DelSaborDbContext db, PriceResolutionService prices, PromotionEvaluationService promotions)
{
    public async Task<CartOptions> Options(CancellationToken ct) => new(
        await db.Producto.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).Select(x => new CartProductOption(x.ProductoId, x.Nombre, x.CategoriaProductoId, x.CategoriaProducto.Nombre)).ToListAsync(ct),
        await db.Cliente.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).Select(x => new CartOption(x.ClienteId, x.Nombre)).ToListAsync(ct),
        await db.CanalVenta.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).Select(x => new CartOption(x.CanalVentaId, x.Nombre)).ToListAsync(ct));

    public async Task<CartResponse> Calculate(CartRequest request, CancellationToken ct)
    {
        var date = request.Fecha ?? PricingService.Today();
        var errors = new List<string>(); var input = request.Items ?? [];
        if (request.CanalVentaId is null || !await db.CanalVenta.AnyAsync(c => c.CanalVentaId == request.CanalVentaId && c.Activo, ct)) errors.Add("Selecciona un canal activo.");
        if (request.ClienteId.HasValue && !await db.Cliente.AnyAsync(c => c.ClienteId == request.ClienteId && c.Activo, ct)) errors.Add("Selecciona un cliente activo.");
        if (input.Count == 0) errors.Add("Agrega al menos un producto.");
        if (input.Count > 500 || input.Sum(x => (long)Math.Max(0, x?.Cantidad ?? 0)) > 10000) errors.Add("El carrito admite hasta 500 líneas y 10000 unidades.");
        if (input.Count > 500 || input.Sum(x => (long)Math.Max(0, x?.Cantidad ?? 0)) > 10000)
            return new(request.ClienteId, request.CanalVentaId, date, false, false, errors, 0, 0, 0, 0, 0, []);
        var ids = input.Where(x => x is not null).Select(x => x!.ProductoId).Distinct().ToArray();
        var products = await db.Producto.AsNoTracking().Where(x => ids.Contains(x.ProductoId) && x.Activo).ToDictionaryAsync(x => x.ProductoId, ct);
        var lines = new List<CartLine>();
        foreach (var item in input)
        {
            if (item is null) { errors.Add("La línea de producto es inválida."); continue; }
            var lineErrors = new List<string>();
            products.TryGetValue(item.ProductoId, out var product);
            if (product is null) lineErrors.Add("Selecciona un producto activo.");
            if (item.Cantidad is <= 0 or > 10000) lineErrors.Add("La cantidad debe ser un entero entre 1 y 10000.");
            if (!Money(item.DescuentoManual)) lineErrors.Add("El descuento manual debe ser un monto válido con hasta dos decimales.");
            if (item.DescuentoManual > 0 && string.IsNullOrWhiteSpace(item.MotivoDescuento)) lineErrors.Add("Indica el motivo del descuento manual.");
            if (item.EsPrecioManual && (!item.PrecioUnitario.HasValue || !Money(item.PrecioUnitario.Value))) lineErrors.Add("Indica un precio manual válido con hasta dos decimales.");
            if (item.EsPrecioManual && string.IsNullOrWhiteSpace(item.MotivoPrecio)) lineErrors.Add("Indica el motivo del ajuste de precio.");
            if ((item.MotivoPrecio?.Length ?? 0) > 1000 || (item.MotivoDescuento?.Length ?? 0) > 1000 || (item.Personalizacion?.Length ?? 0) > 4000 || (item.Notas?.Length ?? 0) > 4000) lineErrors.Add("El texto de la línea es demasiado largo.");
            PriceResolutionResponse? price = null;
            if (product is not null && item.Cantidad is > 0 and <= 10000)
                price = (await prices.Resolve(new PriceResolutionRequest { ProductoId = item.ProductoId, ClienteId = request.ClienteId, CanalVentaId = request.CanalVentaId, Cantidad = item.Cantidad, Fecha = date }, false, ct)).Resultado;
            var unit = item.EsPrecioManual ? item.PrecioUnitario : price?.Precio;
            if (!item.EsPrecioManual && unit is null) lineErrors.Add("Sin precio configurado.");
            if (unit.HasValue && !Money(unit.Value)) { lineErrors.Add("El precio resuelto no es válido para el carrito."); unit = null; }
            var gross = unit.HasValue && item.Cantidad is > 0 and <= 10000 ? unit * item.Cantidad : null;
            lines.Add(new(item.ProductoId, product?.Nombre, product?.CategoriaProductoId, item.Cantidad, price?.Precio, unit, price?.PrecioReglaId, price?.TipoPrecio, item.EsPrecioManual, item.MotivoPrecio?.Trim(), gross, 0, item.DescuentoManual, item.MotivoDescuento?.Trim(), gross, [], item.Personalizacion, item.Notas, lineErrors));
        }
        // No se evalúan promociones parciales: una línea sin precio puede cambiar los grupos NxM.
        var complete = lines.Count == input.Count && lines.All(x => x.ImporteBruto.HasValue && x.Producto is not null);
        if (complete && lines.Count > 0)
        {
            var evaluated = await promotions.Evaluate(new PromotionEvaluationRequest { ClienteId = request.ClienteId, CanalVentaId = request.CanalVentaId, Fecha = date, Items = lines.Select(x => new PromotionEvaluationItem { ProductoId = x.ProductoId, Cantidad = x.Cantidad, PrecioUnitario = x.PrecioUnitario!.Value }).ToList() }, ct);
            if (evaluated is null) { errors.Add("No se pudieron evaluar las promociones para los productos seleccionados."); complete = false; }
            else for (var i = 0; i < lines.Count; i++)
            {
                var line = lines[i]; var promotion = evaluated.Items[i]; var available = promotion.ImporteNeto;
                if (line.DescuentoManual > available) line.Errores.Add("El descuento manual supera el importe disponible después de promociones.");
                var manual = Money(line.DescuentoManual) && line.DescuentoManual <= available ? line.DescuentoManual : 0;
                lines[i] = line with { DescuentoPromocion = promotion.DescuentoPromocion, ImporteNeto = available - manual, Promociones = promotion.Promociones };
            }
        }
        var subtotal = lines.Sum(x => x.ImporteBruto ?? 0); var promoTotal = lines.Sum(x => x.DescuentoPromocion);
        var manualTotal = complete ? lines.Sum(x => x.ImporteBruto!.Value - x.DescuentoPromocion - x.ImporteNeto!.Value) : 0;
        return new(request.ClienteId, request.CanalVentaId, date, complete && errors.Count == 0 && lines.All(x => x.Errores.Count == 0), complete, errors, subtotal, promoTotal, manualTotal, 0, subtotal - promoTotal - manualTotal, lines);
    }
    private static bool Money(decimal value) => value is >= 0 and <= 1000000000m && decimal.Round(value, 2) == value;
}
