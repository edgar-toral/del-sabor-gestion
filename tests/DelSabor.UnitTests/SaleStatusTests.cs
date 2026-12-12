using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class SaleStatusTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static SaleStatusService Service(DelSaborDbContext db) => new(db, NullLogger<SaleStatusService>.Instance);
    private static async Task Seed(DelSaborDbContext db, string state = "Registrada", decimal paid = 0)
    {
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true });
        db.MedioPago.Add(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true });
        db.Cotizacion.Add(new Cotizacion { CotizacionId = 1, Estado = "Aceptada" });
        db.Pedido.Add(new Pedido { PedidoId = 1, CotizacionId = 1, CanalVentaId = 1, Estado = "Entregado", Total = 1000 });
        db.Venta.Add(new Venta { VentaId = 1, PedidoId = 1, CotizacionId = 1, CanalVentaId = 1, TipoOrigen = "Pedido", Estado = state, Subtotal = 1100, DescuentoPromocion = 100, Total = 1000, VentaDetalle = [new VentaDetalle { VentaDetalleId = 1, ProductoId = 1, Cantidad = 1, PrecioReferencia = 1200, PrecioUnitario = 1100, ImporteBruto = 1100, DescuentoPromocion = 100, TotalLinea = 1000 }] });
        if (paid > 0) db.PagoCliente.Add(new PagoCliente { PagoClienteId = 1, VentaId = 1, PedidoId = 1, MedioPagoId = 1, Monto = paid, TipoPago = "Anticipo" });
        await db.SaveChangesAsync();
    }
    [Theory] [InlineData("Completada")] [InlineData("Cancelada")]
    public async Task RegisteredSaleTransitionsWithoutModifyingSnapshotOrOrigin(string next)
    {
        await using var db = Db(); await Seed(db); var result = await Service(db).Transition(1, next, default); Assert.Null(result.Error); Assert.Equal("Registrada", result.Previous); Assert.Equal(next, result.Current);
        var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); Assert.Equal(next, sale.Estado); Assert.Equal("Pedido", sale.TipoOrigen); Assert.Equal(1, sale.PedidoId); Assert.Equal(1, sale.CotizacionId); Assert.Equal(1000, sale.Total); Assert.Equal(1100, sale.VentaDetalle.Single().PrecioUnitario); Assert.Equal(100, sale.VentaDetalle.Single().DescuentoPromocion); Assert.Equal("Entregado", (await db.Pedido.SingleAsync()).Estado); Assert.Equal("Aceptada", (await db.Cotizacion.SingleAsync()).Estado);
    }
    [Theory] [InlineData("Completada", "Registrada")] [InlineData("Completada", "Cancelada")] [InlineData("Cancelada", "Registrada")] [InlineData("Cancelada", "Completada")] [InlineData("Registrada", "Registrada")]
    public async Task InvalidTransitionsAreRejected(string from, string to)
    { await using var db = Db(); await Seed(db, from); var result = await Service(db).Transition(1, to, default); Assert.NotNull(result.Error); Assert.Equal(from, (await db.Venta.SingleAsync()).Estado); }
    [Theory] [InlineData(600)] [InlineData(1000)]
    public async Task CompletionIsIndependentOfPayment(decimal paid)
    {
        await using var db = Db(); await Seed(db, paid: paid); Assert.Null((await Service(db).Transition(1, "Completada", default)).Error); var detail = (await new OrderToSaleService(db).Get(1, default))!; Assert.Equal("Completada", detail.Estado); Assert.Equal(paid, detail.ResumenPago.TotalPagado); Assert.Equal(1000 - paid, detail.ResumenPago.SaldoPendiente); Assert.Equal(paid == 1000 ? "Pagado" : "PagoParcial", detail.ResumenPago.EstadoFinanciero);
        if (paid < 1000) { var result = await new SalePaymentService(db, NullLogger<SalePaymentService>.Instance).Create(1, new CreateSalePaymentRequest { MedioPagoId = 1, TipoPago = "Abono", Monto = 100, FechaPago = DateTime.Today }, null, default); Assert.Null(result.Error); }
    }
    [Fact] public async Task CancellingKeepsPaymentsAndPreventsMorePayments()
    {
        await using var db = Db(); await Seed(db, paid: 300); Assert.Null((await Service(db).Transition(1, "Cancelada", default)).Error); var detail = (await new OrderToSaleService(db).Get(1, default))!; Assert.Equal("Cancelada", detail.Estado); Assert.Equal(300, detail.ResumenPago.TotalPagado); Assert.Single(detail.Pagos);
        var result = await new SalePaymentService(db, NullLogger<SalePaymentService>.Instance).Create(1, new CreateSalePaymentRequest { MedioPagoId = 1, TipoPago = "PagoVenta", Monto = 100, FechaPago = DateTime.Today }, null, default); Assert.NotNull(result.Error); Assert.Single(await db.PagoCliente.ToListAsync());
    }
    [Fact] public async Task StaleRequestCannotOverrideTerminalStateAndMissingReturnsNotFound()
    { await using var db = Db(); await Seed(db); var service = Service(db); Assert.Null((await service.Transition(1, "Completada", default)).Error); Assert.NotNull((await service.Transition(1, "Cancelada", default)).Error); Assert.Equal("Completada", (await db.Venta.SingleAsync()).Estado); Assert.True((await service.Transition(999, "Cancelada", default)).NotFound); }
}
