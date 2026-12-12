using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class SaleStatusService(DelSaborDbContext db, ILogger<SaleStatusService> logger)
{
    public static bool CanTransition(string current, string next) => current == "Registrada" && next is ("Completada" or "Cancelada");

    public async Task<(string? Previous, string? Current, string? Error, bool NotFound)> Transition(long id, string next, CancellationToken ct)
    {
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        // Uses the sale row lock also held by both sale and order payment flows.
        var query = db.Database.IsSqlServer() ? db.Venta.FromSqlInterpolated($"SELECT * FROM venta.Venta WITH (UPDLOCK, HOLDLOCK) WHERE VentaId = {id}") : db.Venta.AsQueryable();
        var sale = await query.SingleOrDefaultAsync(x => x.VentaId == id, ct);
        if (sale is null) return (null, null, null, true);
        if (!CanTransition(sale.Estado, next)) return (null, sale.Estado, $"No se puede cambiar una venta {sale.Estado} a {next}.", false);
        var previous = sale.Estado; sale.Estado = next; sale.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
        logger.LogInformation("Venta {VentaId}: {EstadoAnterior} → {EstadoActual}", id, previous, next);
        return (previous, next, null, false);
    }
}
