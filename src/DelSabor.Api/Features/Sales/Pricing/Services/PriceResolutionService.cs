using DelSabor.Api.Features.Sales.Pricing.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Pricing.Services;

public sealed class PriceResolutionService(DelSaborDbContext db, ILogger<PriceResolutionService> logger)
{
    public async Task<PriceResolutionDiagnostic> Resolve(PriceResolutionRequest request, bool diagnostic, CancellationToken ct)
    {
        var date = request.Fecha ?? PricingService.Today();
        var day = date.ToDateTime(TimeOnly.MinValue);
        // El CRUD almacena fechas de calendario: el último día es inclusivo.
        var query = db.PrecioProducto.AsNoTracking().Where(x => x.ProductoId == request.ProductoId);
        if (!diagnostic) query = query.Where(x => x.Activo && x.FechaInicio.Date <= day && (x.FechaFin == null || x.FechaFin.Value.Date >= day));
        var rules = await query.ToListAsync(ct);
        var assessed = rules.Select(x => (Rule: x, Reason: Reason(x, request, day))).ToList();
        var invalidCount = assessed.Count(x => x.Reason is "Regla con datos inválidos" or "Tipo o condición requerida inválidos");
        if (invalidCount > 0) logger.LogWarning("Se ignoraron {Cantidad} reglas inconsistentes para producto {ProductoId}", invalidCount, request.ProductoId);
        var candidates = assessed.Where(x => x.Reason is null).Select(x => x.Rule)
            .OrderBy(x => x.Prioridad).ThenBy(x => Specificity(x.TipoPrecio)).ThenByDescending(x => x.PrecioProductoId).ToList();
        var selected = candidates.FirstOrDefault();
        if (selected is null) logger.LogInformation("No se encontró precio para producto {ProductoId} en {Fecha}", request.ProductoId, date);
        else if (candidates.Count(x => x.Prioridad == selected.Prioridad) > 1)
            logger.LogWarning("Reglas con prioridad empatada para producto {ProductoId}; seleccionada {ReglaId}", request.ProductoId, selected.PrecioProductoId);
        var result = new PriceResolutionResponse(request.ProductoId, request.ClienteId, request.CanalVentaId, request.Cantidad!.Value, date, selected is not null, selected?.Precio, selected?.PrecioProductoId, selected?.TipoPrecio, selected?.Prioridad, selected?.Motivo);
        return new(result, diagnostic ? assessed.Select(x => new PriceRuleDiagnostic(x.Rule.PrecioProductoId, x.Rule.TipoPrecio, x.Rule.Precio, x.Rule.Prioridad, x.Reason is null, x.Reason)).ToList() : []);
    }

    private static string? Reason(PrecioProducto x, PriceResolutionRequest r, DateTime day)
    {
        if (!x.Activo) return "Inactiva";
        if (x.FechaInicio.Date > day) return "Aún no vigente";
        if (x.FechaFin.HasValue && x.FechaFin.Value.Date < day) return "Vencida";
        if (x.FechaFin.HasValue && x.FechaFin.Value.Date < x.FechaInicio.Date || x.Prioridad <= 0 || x.Precio < 0 || x.CantidadMinima is <= 0 || x.CantidadMaxima is <= 0 || x.CantidadMaxima.HasValue && (!x.CantidadMinima.HasValue || x.CantidadMaxima < x.CantidadMinima)) return "Regla con datos inválidos";
        if (x.TipoPrecio is not ("Base" or "Cliente" or "Volumen" or "Canal" or "Especial") || x.TipoPrecio == "Cliente" && x.ClienteId is null || x.TipoPrecio == "Canal" && x.CanalVentaId is null || x.TipoPrecio == "Volumen" && x.CantidadMinima is null) return "Tipo o condición requerida inválidos";
        if (x.ClienteId.HasValue && x.ClienteId != r.ClienteId) return "Cliente distinto";
        if (x.CanalVentaId.HasValue && x.CanalVentaId != r.CanalVentaId) return "Canal distinto";
        if (x.CantidadMinima.HasValue && r.Cantidad < x.CantidadMinima || x.CantidadMaxima.HasValue && r.Cantidad > x.CantidadMaxima) return "Cantidad fuera del rango";
        return null;
    }
    private static int Specificity(string type) => type switch { "Cliente" => 0, "Volumen" => 1, "Canal" => 2, "Especial" => 3, "Base" => 4, _ => 5 };
}
