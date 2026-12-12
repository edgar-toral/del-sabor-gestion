using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Orders.Services;

public sealed class OrderPaymentService(DelSaborDbContext db)
{
    public async Task<OrderPaymentSummary> Summary(long id, decimal total, CancellationToken ct) =>
        OrderPaymentSummary.Calculate(total, await db.PagoCliente.Where(x => x.PedidoId == id).SumAsync(x => (decimal?)x.Monto, ct) ?? 0);

    public async Task<List<OrderPaymentItem>?> List(long id, CancellationToken ct)
    {
        if (!await db.Pedido.AnyAsync(x => x.PedidoId == id, ct)) return null;
        return await db.PagoCliente.AsNoTracking().Where(x => x.PedidoId == id).OrderByDescending(x => x.FechaPago).ThenByDescending(x => x.PagoClienteId)
            .Select(x => new OrderPaymentItem(x.PagoClienteId, x.FechaPago, x.TipoPago, x.MedioPago.Nombre, x.Monto, x.Referencia, x.Observaciones, x.Usuario != null ? x.Usuario.Nombre : null)).ToListAsync(ct);
    }
    public Task<List<PaymentMethodOption>> Methods(CancellationToken ct) => db.MedioPago.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).Select(x => new PaymentMethodOption(x.MedioPagoId, x.Nombre)).ToListAsync(ct);

    public async Task<(OrderPaymentResult? Result, string? Error, bool NotFound)> Create(long id, CreateOrderPaymentRequest request, long? userId, CancellationToken ct)
    {
        var validation = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(request, new(request), validation, true)) return (null, validation.First().ErrorMessage, false);
        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        // The same row lock is used by order status changes, so cancellation and payments serialize.
        var orders = db.Database.IsSqlServer() ? db.Pedido.FromSqlInterpolated($"SELECT * FROM venta.Pedido WITH (UPDLOCK, HOLDLOCK) WHERE PedidoId = {id}") : db.Pedido.AsQueryable();
        var order = await orders.SingleOrDefaultAsync(x => x.PedidoId == id, ct);
        if (order is null) return (null, null, true);
        if (order.Estado == "Cancelado") return (null, "No se pueden registrar pagos en un pedido cancelado.", false);
        if (!await db.MedioPago.AnyAsync(x => x.MedioPagoId == request.MedioPagoId && x.Activo, ct)) return (null, "Selecciona un medio de pago activo.", false);
        var summary = await Summary(id, order.Total, ct);
        if (request.Monto > summary.SaldoPendiente) return (null, $"El monto excede el saldo pendiente de {summary.SaldoPendiente:C2}.", false);
        var saleId = await db.Venta.AsNoTracking().Where(x => x.PedidoId == id).Select(x => (long?)x.VentaId).SingleOrDefaultAsync(ct);
        if (saleId.HasValue)
        {
            var sales = db.Database.IsSqlServer() ? db.Venta.FromSqlInterpolated($"SELECT * FROM venta.Venta WITH (UPDLOCK, HOLDLOCK) WHERE VentaId = {saleId.Value}") : db.Venta.AsQueryable();
            var sale = await sales.SingleAsync(x => x.VentaId == saleId.Value, ct);
            if (sale.Estado == "Cancelada") return (null, "No se pueden registrar pagos en una venta cancelada.", false);
            var salePaid = await db.PagoCliente.Where(x => x.VentaId == saleId.Value).SumAsync(x => (decimal?)x.Monto, ct) ?? 0;
            var saleBalance = OrderPaymentSummary.Calculate(sale.Total, salePaid).SaldoPendiente;
            if (request.Monto > saleBalance) return (null, $"El monto excede el saldo pendiente de la venta de {saleBalance:C2}.", false);
        }
        var payment = new PagoCliente { PedidoId = id, ClienteId = order.ClienteId, VentaId = saleId, MedioPagoId = request.MedioPagoId, TipoPago = request.TipoPago, Monto = request.Monto, FechaPago = request.FechaPago!.Value, Referencia = request.Referencia?.Trim(), Observaciones = request.Observaciones?.Trim(), UsuarioId = userId, FechaCreacion = DateTime.UtcNow };
        db.PagoCliente.Add(payment); await db.SaveChangesAsync(ct);
        if (tx is not null) await tx.CommitAsync(ct);
        return (new(payment.PagoClienteId, id, OrderPaymentSummary.Calculate(order.Total, summary.TotalPagado + payment.Monto)), null, false);
    }
}
