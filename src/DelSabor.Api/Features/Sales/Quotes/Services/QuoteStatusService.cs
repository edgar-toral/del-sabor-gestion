using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Quotes.Services;

public sealed class QuoteStatusService(DelSaborDbContext db, ILogger<QuoteStatusService> logger)
{
    public static bool CanTransition(string current, string next) => (current, next) switch
    {
        ("Borrador", "Enviada" or "Cancelada") => true,
        ("Enviada", "Aceptada" or "Rechazada" or "Cancelada") => true,
        _ => false
    };
    public static bool IsExpiredOpen(Cotizacion quote, DateOnly today) => quote.Estado is "Borrador" or "Enviada" && quote.VigenciaHasta.HasValue && DateOnly.FromDateTime(quote.VigenciaHasta.Value) < today;
    public bool Expire(Cotizacion quote, DateOnly today)
    {
        if (!IsExpiredOpen(quote, today)) return false;
        var previous = quote.Estado; quote.Estado = "Expirada"; quote.FechaModificacion = DateTime.UtcNow;
        logger.LogInformation("Cotización {CotizacionId}: {EstadoAnterior} → Expirada", quote.CotizacionId, previous);
        return true;
    }
    public async Task ExpireOpen(long? id, CancellationToken ct)
    {
        var today = PricingService.Today().ToDateTime(TimeOnly.MinValue);
        var query = db.Cotizacion.Where(x => (x.Estado == "Borrador" || x.Estado == "Enviada") && x.VigenciaHasta != null && x.VigenciaHasta.Value.Date < today && (!id.HasValue || x.CotizacionId == id));
        if (db.Database.IsRelational())
        {
            var now = DateTime.UtcNow;
            var count = await query.ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Estado, "Expirada").SetProperty(x => x.FechaModificacion, now), ct);
            if (count > 0) logger.LogInformation("Se marcaron {Cantidad} cotizaciones como expiradas", count);
        }
        else
        {
            var quotes = await query.ToListAsync(ct);
            foreach (var quote in quotes) Expire(quote, DateOnly.FromDateTime(today));
            if (quotes.Count > 0) await db.SaveChangesAsync(ct);
        }
    }
    public async Task<(string? Previous, string? Current, string? Error, bool NotFound)> Transition(long id, string next, string? reason, CancellationToken ct)
    {
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        var query = db.Database.IsSqlServer() ? db.Cotizacion.FromSqlInterpolated($"SELECT * FROM venta.Cotizacion WITH (UPDLOCK, HOLDLOCK) WHERE CotizacionId = {id}") : db.Cotizacion.AsQueryable();
        var quote = await query.Include(x => x.CotizacionDetalle).SingleOrDefaultAsync(x => x.CotizacionId == id, ct);
        if (quote is null) return (null, null, null, true);
        if (Expire(quote, PricingService.Today()))
        {
            await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
            return (null, quote.Estado, "La vigencia terminó y la cotización ha expirado.", false);
        }
        if (!CanTransition(quote.Estado, next)) return (null, quote.Estado, $"No se puede cambiar una cotización {quote.Estado} a {next}.", false);
        if (next == "Enviada" && !await ValidForSending(quote, ct)) return (null, quote.Estado, "La cotización debe tener canal, vigencia, líneas y totales válidos antes de marcarse como enviada.", false);
        if (next == "Rechazada" && !string.IsNullOrWhiteSpace(reason))
        {
            var addition = $"Motivo de rechazo: {reason.Trim()}";
            var combined = string.IsNullOrWhiteSpace(quote.Observaciones) ? addition : $"{quote.Observaciones}\n{addition}";
            if (combined.Length > 2000) return (null, quote.Estado, "El motivo no cabe en las observaciones existentes.", false);
            quote.Observaciones = combined;
        }
        var previous = quote.Estado; quote.Estado = next; quote.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
        logger.LogInformation("Cotización {CotizacionId}: {EstadoAnterior} → {EstadoActual}", id, previous, next);
        return (previous, next, null, false);
    }
    private async Task<bool> ValidForSending(Cotizacion q, CancellationToken ct)
    {
        if (!q.CanalVentaId.HasValue || !await db.CanalVenta.AnyAsync(x => x.CanalVentaId == q.CanalVentaId, ct) || q.CotizacionDetalle.Count == 0 || q.VigenciaHasta.HasValue && q.VigenciaHasta.Value.Date < q.FechaCotizacion.Date) return false;
        if (q.Subtotal < 0 || q.DescuentoManual < 0 || q.DescuentoPromocion < 0 || q.OtrosCargos < 0 || q.Total < 0) return false;
        if (q.CotizacionDetalle.Any(x => x.ProductoId <= 0 || x.Cantidad <= 0 || x.PrecioUnitario < 0 || x.PrecioReferencia < 0 || x.ImporteBruto < 0 || x.DescuentoManual < 0 || x.DescuentoPromocion < 0 || x.TotalLinea < 0 || x.ImporteBruto != x.Cantidad * x.PrecioUnitario || x.TotalLinea != x.ImporteBruto - x.DescuentoManual - x.DescuentoPromocion || (x.PrecioReferencia == null || x.PrecioReferencia != x.PrecioUnitario) && string.IsNullOrWhiteSpace(x.MotivoAjustePrecio))) return false;
        return q.Subtotal == q.CotizacionDetalle.Sum(x => x.ImporteBruto) && q.DescuentoManual == q.CotizacionDetalle.Sum(x => x.DescuentoManual) && q.DescuentoPromocion == q.CotizacionDetalle.Sum(x => x.DescuentoPromocion) && q.Total == q.Subtotal - q.DescuentoManual - q.DescuentoPromocion + q.OtrosCargos;
    }
}
