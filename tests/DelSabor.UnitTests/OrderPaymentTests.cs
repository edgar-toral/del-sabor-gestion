using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class OrderPaymentTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db, string state = "Pendiente")
    {
        db.Pedido.Add(new Pedido { PedidoId = 1, Estado = state, CanalVentaId = 1, Total = 1000 });
        db.MedioPago.AddRange(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true }, new MedioPago { MedioPagoId = 2, Nombre = "Inactivo", Tipo = "Otro", Activo = false });
        await db.SaveChangesAsync();
    }
    private static CreateOrderPaymentRequest Request(decimal amount, string type = "Anticipo", long method = 1) => new() { MedioPagoId = method, TipoPago = type, Monto = amount, FechaPago = new DateTime(2026, 12, 10) };
    [Fact] public async Task PaymentsDeriveSummaryAndRevalidateRemainingBalance()
    {
        await using var db = Db(); await Seed(db); var service = new OrderPaymentService(db);
        Assert.Equal(new(1000, 0, 1000, "SinPago"), await service.Summary(1, 1000, default));
        var first = await service.Create(1, Request(300), null, default); Assert.Equal(new(1000, 300, 700, "PagoParcial"), first.Result!.Resumen);
        var second = await service.Create(1, Request(400, "Abono"), null, default); Assert.Equal(new(1000, 700, 300, "PagoParcial"), second.Result!.Resumen);
        var final = await service.Create(1, Request(300, "Liquidacion"), null, default); Assert.Equal(new(1000, 1000, 0, "Pagado"), final.Result!.Resumen);
        Assert.NotNull((await service.Create(1, Request(1), null, default)).Error);
        Assert.Equal(3, await db.PagoCliente.CountAsync()); Assert.All(await db.PagoCliente.ToListAsync(), p => { Assert.Null(p.VentaId); Assert.Null(p.ClienteId); });
    }
    [Theory] [InlineData(0)] [InlineData(-1)] public async Task InvalidAmountFails(int amount)
    { await using var db = Db(); await Seed(db); Assert.NotNull((await new OrderPaymentService(db).Create(1, Request(amount), null, default)).Error); }
    [Fact] public async Task RejectsInactiveMethodAndCancelledOrder()
    { await using var db = Db(); await Seed(db); var s = new OrderPaymentService(db); Assert.NotNull((await s.Create(1, Request(10, method: 2), null, default)).Error); (await db.Pedido.SingleAsync()).Estado = "Cancelado"; await db.SaveChangesAsync(); Assert.NotNull((await s.Create(1, Request(10), null, default)).Error); Assert.Empty(await db.PagoCliente.ToListAsync()); }
    [Fact] public async Task DeliveredOrderCanReceivePayment()
    { await using var db = Db(); await Seed(db, "Entregado"); var result = await new OrderPaymentService(db).Create(1, Request(100), null, default); Assert.Null(result.Error); Assert.Equal(900, result.Result!.Resumen.SaldoPendiente); }
    [Fact] public async Task RechecksBalanceAgainstPreviouslySavedPayments()
    { await using var db = Db(); await Seed(db); var s = new OrderPaymentService(db); Assert.Null((await s.Create(1, Request(950), null, default)).Error); var stale = await s.Create(1, Request(100), null, default); Assert.NotNull(stale.Error); Assert.Single(await db.PagoCliente.ToListAsync()); }
}
