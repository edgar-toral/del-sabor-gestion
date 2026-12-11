using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace DelSabor.Api.Features.Sales.Quotes.Services;

public sealed class QuoteSaveService(DelSaborDbContext db, CommercialCartService carts, QuoteStatusService? statuses = null)
{
    public static bool CanEdit(string state) => state == "Borrador";
    public async Task<(bool Deleted, bool NotFound, string? Error)> Delete(long id, CancellationToken ct)
    {
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        var query = db.Database.IsSqlServer()
            ? db.Cotizacion.FromSqlInterpolated($"SELECT * FROM venta.Cotizacion WITH (UPDLOCK, HOLDLOCK) WHERE CotizacionId = {id}")
            : db.Cotizacion.AsQueryable();
        var quote = await query.Include(x => x.CotizacionDetalle).SingleOrDefaultAsync(x => x.CotizacionId == id, ct);
        if (quote is null) return (false, true, null);
        if ((statuses ?? new QuoteStatusService(db, Microsoft.Extensions.Logging.Abstractions.NullLogger<QuoteStatusService>.Instance)).Expire(quote, DelSabor.Api.Features.Sales.Pricing.Services.PricingService.Today()))
        {
            await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
            return (false, false, "La vigencia terminó y la cotización ha expirado; solo se pueden eliminar borradores.");
        }
        if (!CanEdit(quote.Estado)) return (false, false, "Solo se pueden eliminar cotizaciones en borrador.");
        var detailIds = quote.CotizacionDetalle.Select(x => x.CotizacionDetalleId).ToArray();
        if (await db.Pedido.AnyAsync(x => x.CotizacionId == id, ct) || await db.Venta.AnyAsync(x => x.CotizacionId == id, ct)
            || await db.PedidoDetalle.AnyAsync(x => x.CotizacionDetalleId.HasValue && detailIds.Contains(x.CotizacionDetalleId.Value), ct)
            || await db.VentaDetalle.AnyAsync(x => x.CotizacionDetalleId.HasValue && detailIds.Contains(x.CotizacionDetalleId.Value), ct))
            return (false, false, "No se puede eliminar la cotización porque está vinculada a un pedido o una venta.");
        db.CotizacionDetalle.RemoveRange(quote.CotizacionDetalle); db.Cotizacion.Remove(quote);
        try { await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct); }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 547 })
        {
            return (false, false, "No se puede eliminar la cotización porque tiene registros relacionados.");
        }
        return (true, false, null);
    }
    public async Task<(QuoteSaved? Saved, string? Error, bool NotFound, bool Conflict)> Save(long? id, QuoteSaveRequest request, CancellationToken ct)
    {
        // El proveedor relacional agrupa encabezado, folio y detalle; InMemory solo se usa en pruebas.
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        Cotizacion? quote = null;
        if (id.HasValue)
        {
            // La lectura con bloqueo mantiene el estado editable hasta terminar el reemplazo de líneas.
            var query = db.Database.IsSqlServer()
                ? db.Cotizacion.FromSqlInterpolated($"SELECT * FROM venta.Cotizacion WITH (UPDLOCK, HOLDLOCK) WHERE CotizacionId = {id.Value}")
                : db.Cotizacion.AsQueryable();
            quote = await query.Include(x => x.CotizacionDetalle).SingleOrDefaultAsync(x => x.CotizacionId == id, ct);
        }
        if (id.HasValue && quote is null) return (null, null, true, false);
        if (quote is not null && (statuses ?? new QuoteStatusService(db, Microsoft.Extensions.Logging.Abstractions.NullLogger<QuoteStatusService>.Instance)).Expire(quote, DelSabor.Api.Features.Sales.Pricing.Services.PricingService.Today()))
        {
            await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
            return (null, "La vigencia terminó y la cotización ha expirado.", false, true);
        }
        if (quote is not null && !CanEdit(quote.Estado)) return (null, "Solo se pueden editar cotizaciones en borrador.", false, true);
        if (request.Carrito?.Fecha is null || request.VigenciaHasta < request.Carrito.Fecha) return (null, "Revisa la fecha de cotización y la vigencia.", false, false);
        var calc = await carts.Calculate(request.Carrito, ct);
        if (!calc.EsValido) return (null, string.Join(" ", calc.Errores.Concat(calc.Items.SelectMany(x => x.Errores))), false, false);
        if (calc.Items.Any(x => x.Promociones.Count > 1)) return (null, "Una línea tiene varias promociones y la base de datos admite una por línea. Divide el producto en líneas separadas y vuelve a calcular.", false, false);
        quote ??= new Cotizacion { Estado = "Borrador", FechaCreacion = DateTime.UtcNow };
        if (!id.HasValue) db.Cotizacion.Add(quote);
        else { db.CotizacionDetalle.RemoveRange(quote.CotizacionDetalle); quote.FechaModificacion = DateTime.UtcNow; }
        quote.ClienteId = calc.ClienteId; quote.CanalVentaId = calc.CanalVentaId; quote.FechaCotizacion = calc.Fecha.ToDateTime(TimeOnly.MinValue);
        quote.VigenciaHasta = request.VigenciaHasta?.ToDateTime(TimeOnly.MinValue); quote.FechaEvento = request.FechaEvento?.ToDateTime(TimeOnly.MinValue);
        quote.TipoEvento = Clean(request.TipoEvento); quote.Observaciones = Clean(request.Observaciones);
        quote.Subtotal = calc.Subtotal; quote.DescuentoManual = calc.DescuentoManual; quote.DescuentoPromocion = calc.DescuentoPromocion; quote.Total = calc.Total + quote.OtrosCargos;
        foreach (var (line, index) in calc.Items.Select((value, index) => (value, index)))
            db.CotizacionDetalle.Add(new CotizacionDetalle { Cotizacion = quote, ProductoId = line.ProductoId, PrecioProductoId = line.PrecioReglaId, PromocionId = line.Promociones.SingleOrDefault()?.PromocionId, Descripcion = line.Producto, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioSugerido, PrecioUnitario = line.PrecioUnitario!.Value, ImporteBruto = line.ImporteBruto!.Value, DescuentoManual = line.DescuentoManual, DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.ImporteNeto!.Value, MotivoAjustePrecio = line.EsPrecioManual ? Clean(line.MotivoPrecio) : null, Personalizacion = Clean(line.Personalizacion), Observaciones = Clean(line.Notas), Orden = index + 1 });
        await db.SaveChangesAsync(ct);
        if (!id.HasValue)
        {
            // La identidad es única incluso con operaciones concurrentes; el sufijo evita colisiones con folios históricos.
            var suffix = Guid.NewGuid().ToString("N")[..8];
            quote.Folio = $"COT-{quote.CotizacionId:D6}-{suffix}";
            await db.SaveChangesAsync(ct);
        }
        if (transaction is not null) await transaction.CommitAsync(ct);
        return (new(quote.CotizacionId, quote.Folio, quote.Estado, quote.Total), null, false, false);
    }
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
