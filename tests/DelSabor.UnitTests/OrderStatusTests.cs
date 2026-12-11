using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class OrderStatusTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static OrderStatusService Service(DelSaborDbContext db) => new(db, NullLogger<OrderStatusService>.Instance);
    private static async Task Seed(DelSaborDbContext db, string state = "Pendiente")
    {
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true });
        db.Pedido.Add(new Pedido { PedidoId = 1, Estado = state, CanalVentaId = 1, FechaEntrega = DateTime.UtcNow.AddDays(1), Subtotal = 100, DescuentoPromocion = 10, Total = 90, PedidoDetalle = [new PedidoDetalle { PedidoDetalleId = 1, ProductoId = 1, Cantidad = 1, PrecioReferencia = 100, PrecioUnitario = 100, ImporteBruto = 100, DescuentoPromocion = 10, TotalLinea = 90, Descripcion = "Producto histórico", Orden = 1 }] }); await db.SaveChangesAsync();
    }
    [Theory]
    [InlineData("Pendiente", "Confirmado")] [InlineData("Pendiente", "Cancelado")]
    [InlineData("Confirmado", "Programado")] [InlineData("Confirmado", "EnProduccion")] [InlineData("Confirmado", "Cancelado")]
    [InlineData("Programado", "EnProduccion")] [InlineData("Programado", "Cancelado")]
    [InlineData("EnProduccion", "Listo")] [InlineData("Listo", "Entregado")]
    public async Task AllowedTransitionsArePersisted(string from, string to)
    {
        await using var db = Db(); await Seed(db, from); var result = await Service(db).Transition(1, to, default);
        Assert.Null(result.Error); Assert.Equal(from, result.Previous); Assert.Equal(to, result.Current); var order = await db.Pedido.Include(x => x.PedidoDetalle).SingleAsync(); Assert.Equal(to, order.Estado); Assert.Equal(90, order.Total); Assert.Equal(100, order.PedidoDetalle.Single().PrecioUnitario); Assert.Equal(10, order.PedidoDetalle.Single().DescuentoPromocion);
    }
    [Theory]
    [InlineData("Pendiente", "Entregado")] [InlineData("Listo", "EnProduccion")] [InlineData("EnProduccion", "Confirmado")] [InlineData("Entregado", "Listo")] [InlineData("Cancelado", "Pendiente")] [InlineData("EnProduccion", "Cancelado")] [InlineData("Listo", "Cancelado")] [InlineData("Entregado", "Cancelado")]
    public async Task InvalidTransitionsAndLateCancellationsAreRejected(string from, string to)
    {
        await using var db = Db(); await Seed(db, from); var result = await Service(db).Transition(1, to, default); Assert.NotNull(result.Error); Assert.Equal(from, (await db.Pedido.FindAsync(1L))!.Estado);
    }
    [Fact] public async Task ConfirmationRejectsMissingDateLinesAndIncorrectTotals()
    {
        await using var db = Db(); await Seed(db); var service = Service(db); var order = await db.Pedido.Include(x => x.PedidoDetalle).SingleAsync(); var delivery = order.FechaEntrega;
        order.FechaEntrega = null; await db.SaveChangesAsync(); Assert.NotNull((await service.Transition(1, "Confirmado", default)).Error);
        order.FechaEntrega = delivery; order.Total = -1; await db.SaveChangesAsync(); Assert.NotNull((await service.Transition(1, "Confirmado", default)).Error);
        order.Total = 90; db.PedidoDetalle.RemoveRange(order.PedidoDetalle); await db.SaveChangesAsync(); Assert.NotNull((await service.Transition(1, "Confirmado", default)).Error); Assert.Equal("Pendiente", order.Estado);
    }
    [Fact] public async Task StaleTransitionUsesCurrentState()
    {
        await using var db = Db(); await Seed(db, "Listo"); var service = Service(db); Assert.Null((await service.Transition(1, "Entregado", default)).Error); var stale = await service.Transition(1, "EnProduccion", default); Assert.NotNull(stale.Error); Assert.Equal("Entregado", stale.Current);
    }
    [Fact] public async Task CompletedOrCancelledOrderIsNotLateInListOrDetail()
    {
        await using var db = Db(); await Seed(db, "Listo"); var order = await db.Pedido.FindAsync(1L); order!.FechaEntrega = DateTime.UtcNow.AddDays(-2); await db.SaveChangesAsync();
        Assert.True((await new OrderFromQuoteService(db, new TestFolioService()).Get(1, default))!.Atrasado); Assert.Null((await Service(db).Transition(1, "Entregado", default)).Error); Assert.False((await new OrderFromQuoteService(db, new TestFolioService()).Get(1, default))!.Atrasado);
        var list = await new OrderQueryService(db).List(new OrderFilters(), default); Assert.False(list.Items.Single().Atrasado);
        order.Estado = "Pendiente"; await db.SaveChangesAsync(); Assert.Null((await Service(db).Transition(1, "Cancelado", default)).Error); Assert.False((await new OrderFromQuoteService(db, new TestFolioService()).Get(1, default))!.Atrasado); Assert.False((await new OrderQueryService(db).List(new OrderFilters(), default)).Items.Single().Atrasado);
    }
    [Fact] public async Task MissingOrderIsNotFound()
    {
        await using var db = Db(); Assert.True((await Service(db).Transition(999, "Cancelado", default)).NotFound);
    }
}
