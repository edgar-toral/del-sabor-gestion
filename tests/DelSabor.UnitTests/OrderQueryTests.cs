using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class OrderQueryTests
{
    private static readonly DateTime Now = new(2026, 12, 10, 12, 0, 0);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db)
    {
        db.Cliente.AddRange(new Cliente { ClienteId = 1, Nombre = "María López", TipoCliente = "Particular", Activo = true }, new Cliente { ClienteId = 2, Nombre = "Pedro", TipoCliente = "Particular", Activo = false });
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Red", Activo = false });
        db.Cotizacion.Add(new Cotizacion { CotizacionId = 1, Folio = "COT-001", Estado = "Aceptada" });
        db.Pedido.AddRange(
            new Pedido { PedidoId = 1, Folio = "PED-001", ClienteId = 1, CanalVentaId = 1, CotizacionId = 1, Estado = "EnProduccion", FechaPedido = Now.AddDays(-3), FechaEntrega = Now.AddDays(-1), Total = 100 },
            new Pedido { PedidoId = 2, Folio = "PED-002", ClienteId = 2, CanalVentaId = 2, Estado = "Entregado", FechaPedido = Now.AddDays(-2), FechaEntrega = Now.AddDays(-1), Total = 200 },
            new Pedido { PedidoId = 3, Folio = "PED-003", CanalVentaId = 1, Estado = "Pendiente", FechaPedido = Now.Date, FechaEntrega = Now.AddHours(-1), Total = 300 },
            new Pedido { PedidoId = 4, Folio = "PED-004", CanalVentaId = 1, Estado = "Pendiente", FechaPedido = Now.Date, FechaEntrega = Now.AddDays(1), Total = 400 },
            new Pedido { PedidoId = 5, Folio = "PED-005", CanalVentaId = 1, Estado = "Cancelado", FechaPedido = Now.Date, FechaEntrega = Now.AddDays(2), Total = 500 },
            new Pedido { PedidoId = 6, Folio = null, CanalVentaId = 1, Estado = "Pendiente", FechaPedido = Now.Date, FechaEntrega = null, Total = 600 });
        await db.SaveChangesAsync();
    }
    private static Task<OrderPage> List(DelSaborDbContext db, OrderFilters? filter = null) => new OrderQueryService(db).List(filter ?? new(), default, Now);
    [Fact] public async Task DefaultOrderPaginatesAndKeepsNullDeliveryLast()
    {
        await using var db = Db(); await Seed(db); var all = await List(db); Assert.Equal(6, all.TotalItems); Assert.Equal(new long[] { 2, 1, 3, 4, 5, 6 }, all.Items.Select(x => x.PedidoId));
        var page = await List(db, new() { Page = 2, PageSize = 2 }); Assert.Equal(new long[] { 3, 4 }, page.Items.Select(x => x.PedidoId)); Assert.Null(all.Items.Last().Cliente); Assert.Null(all.Items.Last().CotizacionId);
    }
    [Fact] public async Task SearchAndEntityFilters()
    {
        await using var db = Db(); await Seed(db); Assert.Equal(1, (await List(db, new() { Search = "PED-001" })).Items.Single().PedidoId); Assert.Equal(1, (await List(db, new() { Search = "María" })).Items.Single().PedidoId); Assert.Equal(1, (await List(db, new() { Search = "COT-001" })).Items.Single().PedidoId); Assert.Equal(1, (await List(db, new() { Estado = "EnProduccion" })).Items.Single().PedidoId); Assert.Equal(2, (await List(db, new() { CanalId = 2 })).Items.Single().PedidoId); Assert.Equal(2, (await List(db, new() { ClienteId = 2 })).Items.Single().PedidoId);
        var options = await new OrderQueryService(db).Options(default); Assert.Contains(options.Clientes, x => x.Id == 2 && !x.Activo); Assert.Contains(options.Canales, x => x.Id == 2 && !x.Activo);
    }
    [Fact] public async Task DateRangesAreInclusive()
    {
        await using var db = Db(); await Seed(db); var today = DateOnly.FromDateTime(Now); Assert.Equal(4, (await List(db, new() { FechaDesde = today, FechaHasta = today })).TotalItems); Assert.Equal(2, (await List(db, new() { EntregaDesde = today.AddDays(-1), EntregaHasta = today.AddDays(-1) })).TotalItems);
    }
    [Fact] public async Task OperationalFiltersUseCalendarDaysAndExcludeCompletedWhenAppropriate()
    {
        await using var db = Db(); await Seed(db); Assert.Equal(3, (await List(db, new() { Operativo = "Hoy" })).Items.Single().PedidoId); Assert.Equal(4, (await List(db, new() { Operativo = "Manana" })).Items.Single().PedidoId); Assert.Equal(4, (await List(db, new() { Operativo = "Proximos" })).Items.Single().PedidoId); Assert.Equal(1, (await List(db, new() { Operativo = "Atrasados" })).Items.Single().PedidoId);
    }
    [Fact] public async Task LateIndicatorUsesTimeWithoutChangingStatus()
    {
        await using var db = Db(); await Seed(db); var items = (await List(db)).Items; Assert.True(items.Single(x => x.PedidoId == 1).Atrasado); Assert.False(items.Single(x => x.PedidoId == 2).Atrasado); Assert.True(items.Single(x => x.PedidoId == 3).Atrasado); Assert.False(items.Single(x => x.PedidoId == 5).Atrasado); Assert.Equal("EnProduccion", (await db.Pedido.FindAsync(1L))!.Estado);
    }
    [Fact] public void RejectsInvalidDatesPageAndFilter()
    {
        var f = new OrderFilters { EntregaDesde = new(2026, 12, 15), EntregaHasta = new(2026, 12, 1), PageSize = 101, Operativo = "Otro" }; Assert.False(Validator.TryValidateObject(f, new ValidationContext(f), new List<ValidationResult>(), true));
    }
}
