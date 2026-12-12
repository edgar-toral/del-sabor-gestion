using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class SalePaymentTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static SalePaymentService Service(DelSaborDbContext db) => new(db, NullLogger<SalePaymentService>.Instance);
    private static CreateSalePaymentRequest Request(decimal amount, string type = "PagoVenta", long method = 1) => new() { MedioPagoId = method, TipoPago = type, Monto = amount, FechaPago = new(2026, 12, 10) };
    private static async Task Seed(DelSaborDbContext db, string state = "Registrada", bool hasOrder = false)
    {
        db.MedioPago.AddRange(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true }, new MedioPago { MedioPagoId = 2, Nombre = "Inactivo", Tipo = "Otro", Activo = false });
        if (hasOrder) db.Pedido.Add(new Pedido { PedidoId = 20, CanalVentaId = 1, Estado = "Listo", Total = 1000 });
        db.Venta.Add(new Venta { VentaId = 1, PedidoId = hasOrder ? 20 : null, CanalVentaId = 1, TipoOrigen = hasOrder ? "Pedido" : "Directa", Estado = state, Subtotal = 1000, Total = 1000, VentaDetalle = [new VentaDetalle { VentaDetalleId = 1, ProductoId = 1, Cantidad = 1, PrecioUnitario = 1000, ImporteBruto = 1000, TotalLinea = 1000 }] }); await db.SaveChangesAsync();
    }
    [Fact] public async Task PaymentAbonoAndSettlementUpdateBalanceWithoutChangingSale()
    {
        await using var db = Db(); await Seed(db); var s = Service(db);
        var first = await s.Create(1, Request(300), null, default); Assert.Equal(300, first.Result!.Resumen.TotalPagado); Assert.Equal(700, first.Result.Resumen.SaldoPendiente); Assert.Equal("PagoParcial", first.Result.Resumen.EstadoFinanciero);
        var second = await s.Create(1, Request(400, "Abono"), null, default); Assert.Equal(700, second.Result!.Resumen.TotalPagado); Assert.Equal(300, second.Result.Resumen.SaldoPendiente);
        var third = await s.Create(1, Request(300, "Liquidacion"), null, default); Assert.Equal(1000, third.Result!.Resumen.TotalPagado); Assert.Equal(0, third.Result.Resumen.SaldoPendiente); Assert.Equal("Pagado", third.Result.Resumen.EstadoFinanciero);
        Assert.NotNull((await s.Create(1, Request(1), null, default)).Error); var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); Assert.Equal("Registrada", sale.Estado); Assert.Equal(1000, sale.Total); Assert.Equal(1000, sale.VentaDetalle.Single().PrecioUnitario); Assert.All(await db.PagoCliente.ToListAsync(), p => { Assert.Null(p.PedidoId); Assert.Null(p.ClienteId); Assert.Equal(1, p.VentaId); });
    }
    [Fact] public async Task PaymentFromSaleLinksOrderAndCountsPriorAdvanceOnce()
    {
        await using var db = Db(); await Seed(db, hasOrder: true); db.PagoCliente.Add(new PagoCliente { PagoClienteId = 1, PedidoId = 20, VentaId = 1, MedioPagoId = 1, TipoPago = "Anticipo", Monto = 300 }); await db.SaveChangesAsync();
        var result = await Service(db).Create(1, Request(200, "Abono"), null, default); Assert.Null(result.Error); Assert.Equal(500, result.Result!.Resumen.TotalPagado); Assert.Equal(500, result.Result.Resumen.SaldoPendiente); Assert.Equal(2, await db.PagoCliente.CountAsync()); Assert.All(await db.PagoCliente.ToListAsync(), p => { Assert.Equal(20, p.PedidoId); Assert.Equal(1, p.VentaId); });
        var fromOrder = await new OrderPaymentService(db).Create(20, new CreateOrderPaymentRequest { MedioPagoId = 1, TipoPago = "Abono", Monto = 501, FechaPago = DateTime.Today }, null, default); Assert.NotNull(fromOrder.Error); Assert.Equal(2, await db.PagoCliente.CountAsync());
    }
    [Theory] [InlineData(0)] [InlineData(-1)] public async Task RejectsInvalidAmounts(int amount)
    { await using var db = Db(); await Seed(db); Assert.NotNull((await Service(db).Create(1, Request(amount), null, default)).Error); Assert.Empty(db.PagoCliente); }
    [Fact] public async Task CancelledSaleAndInactiveMethodAreRejected()
    { await using var db = Db(); await Seed(db, "Cancelada"); var s = Service(db); Assert.NotNull((await s.Create(1, Request(100), null, default)).Error); (await db.Venta.SingleAsync()).Estado = "Registrada"; await db.SaveChangesAsync(); Assert.NotNull((await s.Create(1, Request(100, method: 2), null, default)).Error); Assert.Empty(db.PagoCliente); }
    [Fact] public async Task CompletedSaleAllowsPaymentAndRevalidatesBalance()
    { await using var db = Db(); await Seed(db, "Completada"); var s = Service(db); Assert.Null((await s.Create(1, Request(950), null, default)).Error); Assert.NotNull((await s.Create(1, Request(100), null, default)).Error); Assert.Single(db.PagoCliente); }
}
