using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class SalePaymentService(DelSaborDbContext db, ILogger<SalePaymentService> logger)
{
    public async Task<(SalePaymentResult? Result, string? Error, bool NotFound)> Create(long id, CreateSalePaymentRequest request, long? userId, CancellationToken ct)
    {
        var validation = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new(request), validation, true)) return (null, validation.First().ErrorMessage, false);
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        // Lock the order first, matching order payments and conversion; then lock the sale.
        var source = await db.Venta.AsNoTracking().Where(x => x.VentaId == id).Select(x => new { x.PedidoId }).SingleOrDefaultAsync(ct);
        if (source is null) return (null, null, true);
        if (source.PedidoId is long orderId && db.Database.IsSqlServer())
            await db.Pedido.FromSqlInterpolated($"SELECT * FROM venta.Pedido WITH (UPDLOCK, HOLDLOCK) WHERE PedidoId = {orderId}").SingleOrDefaultAsync(ct);
        var sales = db.Database.IsSqlServer() ? db.Venta.FromSqlInterpolated($"SELECT * FROM venta.Venta WITH (UPDLOCK, HOLDLOCK) WHERE VentaId = {id}") : db.Venta.AsQueryable();
        var sale = await sales.SingleOrDefaultAsync(x => x.VentaId == id, ct);
        if (sale is null) return (null, null, true);
        if (sale.PedidoId != source.PedidoId) throw new InvalidOperationException("El pedido asociado a la venta cambió durante el registro del pago.");
        if (sale.Estado == "Cancelada") return (null, "No se pueden registrar pagos en una venta cancelada.", false);
        if (!await db.MedioPago.AnyAsync(x => x.MedioPagoId == request.MedioPagoId && x.Activo, ct)) return (null, "Selecciona un medio de pago activo.", false);
        var paid = await db.PagoCliente.Where(x => x.VentaId == id).SumAsync(x => (decimal?)x.Monto, ct) ?? 0;
        var summary = OrderPaymentSummary.Calculate(sale.Total, paid);
        if (request.Monto > summary.SaldoPendiente)
        {
            logger.LogWarning("Intento de sobrepago en venta {VentaId}", id);
            return (null, $"El pago excede el saldo pendiente de {summary.SaldoPendiente:C2}.", false);
        }
        var payment = new PagoCliente { VentaId = id, PedidoId = sale.PedidoId, ClienteId = sale.ClienteId, MedioPagoId = request.MedioPagoId, TipoPago = request.TipoPago, Monto = request.Monto, FechaPago = request.FechaPago!.Value, Referencia = request.Referencia?.Trim(), Observaciones = request.Observaciones?.Trim(), UsuarioId = userId, FechaCreacion = DateTime.UtcNow };
        db.PagoCliente.Add(payment); await db.SaveChangesAsync(ct);
        if (transaction is not null) await transaction.CommitAsync(ct);
        logger.LogInformation("Pago {PagoClienteId} registrado en venta {VentaId}", payment.PagoClienteId, id);
        return (new(payment.PagoClienteId, id, OrderPaymentSummary.Calculate(sale.Total, paid + payment.Monto)), null, false);
    }
}
