using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Orders.Services;

public sealed class OrderStatusService(DelSaborDbContext db, ILogger<OrderStatusService> logger)
{
    public static bool CanTransition(string current, string next) => (current, next) switch
    {
        ("Pendiente", "Confirmado" or "Cancelado") => true,
        ("Confirmado", "Programado" or "EnProduccion" or "Cancelado") => true,
        ("Programado", "EnProduccion" or "Cancelado") => true,
        ("EnProduccion", "Listo") => true,
        ("Listo", "Entregado") => true,
        _ => false
    };
    public async Task<(string? Previous, string? Current, string? Error, bool NotFound)> Transition(long id, string next, CancellationToken ct)
    {
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        var query = db.Database.IsSqlServer() ? db.Pedido.FromSqlInterpolated($"SELECT * FROM venta.Pedido WITH (UPDLOCK, HOLDLOCK) WHERE PedidoId = {id}") : db.Pedido.AsQueryable();
        var order = await query.Include(x => x.PedidoDetalle).SingleOrDefaultAsync(x => x.PedidoId == id, ct);
        if (order is null) return (null, null, null, true);
        if (!CanTransition(order.Estado, next)) return (null, order.Estado, $"No se puede cambiar un pedido {order.Estado} a {next}.", false);
        if (next == "Confirmado" && !await ValidForConfirmation(order, ct)) return (null, order.Estado, "El pedido necesita fecha de entrega, canal, líneas y totales válidos para confirmarse.", false);
        var previous = order.Estado; order.Estado = next; order.FechaModificacion = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); if (transaction is not null) await transaction.CommitAsync(ct);
        logger.LogInformation("Pedido {PedidoId}: {EstadoAnterior} → {EstadoActual}", id, previous, next);
        return (previous, next, null, false);
    }
    private async Task<bool> ValidForConfirmation(Pedido p, CancellationToken ct)
    {
        if (!p.FechaEntrega.HasValue || p.CanalVentaId <= 0 || !await db.CanalVenta.AnyAsync(x => x.CanalVentaId == p.CanalVentaId, ct) || p.PedidoDetalle.Count == 0) return false;
        if (p.Subtotal < 0 || p.DescuentoManual < 0 || p.DescuentoPromocion < 0 || p.OtrosCargos < 0 || p.Total < 0) return false;
        if (p.PedidoDetalle.Any(x => x.ProductoId <= 0 || x.Cantidad <= 0 || x.PrecioUnitario < 0 || x.PrecioReferencia < 0 || x.ImporteBruto < 0 || x.DescuentoManual < 0 || x.DescuentoPromocion < 0 || x.TotalLinea < 0 || x.ImporteBruto != Math.Round(x.Cantidad * x.PrecioUnitario, 2, MidpointRounding.AwayFromZero) || x.TotalLinea != x.ImporteBruto - x.DescuentoManual - x.DescuentoPromocion || (x.PrecioReferencia == null || x.PrecioReferencia != x.PrecioUnitario) && string.IsNullOrWhiteSpace(x.MotivoAjustePrecio))) return false;
        return p.Subtotal == p.PedidoDetalle.Sum(x => x.ImporteBruto) && p.DescuentoManual == p.PedidoDetalle.Sum(x => x.DescuentoManual) && p.DescuentoPromocion == p.PedidoDetalle.Sum(x => x.DescuentoPromocion) && p.Total == p.Subtotal - p.DescuentoManual - p.DescuentoPromocion + p.OtrosCargos;
    }
}
