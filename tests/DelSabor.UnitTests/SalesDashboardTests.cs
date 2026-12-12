using DelSabor.Api.Features.Sales.Dashboard;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class SalesDashboardTests
{
    private static readonly DateOnly Today = new(2026, 12, 11);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db)
    {
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Rappi", Activo = true });
        db.MedioPago.Add(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true });
        db.Pedido.AddRange(new Pedido { PedidoId = 1, CanalVentaId = 1, Estado = "Pendiente", FechaEntrega = new(2026, 12, 11, 10, 0, 0) }, new Pedido { PedidoId = 2, CanalVentaId = 1, Estado = "Listo", FechaEntrega = new(2026, 12, 10) }, new Pedido { PedidoId = 3, CanalVentaId = 1, Estado = "Entregado", FechaEntrega = new(2026, 12, 9) });
        db.Cotizacion.AddRange(new Cotizacion { CotizacionId = 1, Estado = "Enviada" }, new Cotizacion { CotizacionId = 2, Estado = "Aceptada" });
        db.Venta.AddRange(new Venta { VentaId = 1, CanalVentaId = 1, TipoOrigen = "Pedido", Estado = "Registrada", Total = 1000, FechaVenta = new(2026, 12, 11), PedidoId = 1 }, new Venta { VentaId = 2, CanalVentaId = 2, TipoOrigen = "Plataforma", Estado = "Registrada", Total = 100, FechaVenta = new(2026, 12, 11) }, new Venta { VentaId = 3, CanalVentaId = 1, TipoOrigen = "Directa", Estado = "Cancelada", Total = 5000, FechaVenta = new(2026, 12, 11) }, new Venta { VentaId = 4, CanalVentaId = 1, TipoOrigen = "Directa", Estado = "Registrada", Total = 200, FechaVenta = new(2026, 12, 5) });
        db.PagoCliente.AddRange(new PagoCliente { PagoClienteId = 1, VentaId = 1, PedidoId = 1, MedioPagoId = 1, TipoPago = "Anticipo", Monto = 600 }, new PagoCliente { PagoClienteId = 2, VentaId = 3, MedioPagoId = 1, TipoPago = "PagoVenta", Monto = 100 }); await db.SaveChangesAsync();
    }
    private static SalesDashboardService Service(DelSaborDbContext db) => new(db, new QuoteStatusService(db, NullLogger<QuoteStatusService>.Instance));
    [Fact] public async Task AggregatesSalesPaymentsAndCurrentOperations()
    {
        await using var db = Db(); await Seed(db); var d = await Service(db).Get(new(), default, Today);
        Assert.Equal(2, d.Ventas.Cantidad); Assert.Equal(1100, d.Ventas.Total); Assert.Equal(600, d.Ventas.Cobrado); Assert.Equal(500, d.Ventas.Saldo); Assert.Equal(1, d.Financiero.SinPago); Assert.Equal(1, d.Financiero.Parcial); Assert.Equal(2, d.Pedidos.Pendientes); Assert.Equal(1, d.Pedidos.Hoy); Assert.Equal(1, d.Pedidos.Atrasados); Assert.Equal(1, d.Pedidos.Listos); Assert.Equal(1, d.Cotizaciones.Abiertas); Assert.Equal(1, d.Cotizaciones.Aceptadas); Assert.Contains(d.Canales, x => x.Nombre == "Rappi" && x.Total == 100); Assert.Contains(d.Origenes, x => x.Origen == "Plataforma"); Assert.Single(d.VentasRecientes.Where(x => x.VentaId == 1)); Assert.Equal(600, d.VentasRecientes.Single(x => x.VentaId == 1).Pagado);
    }
    [Fact] public async Task PeriodFiltersSalesAndLeavesOperationalSnapshotCurrent()
    {
        await using var db = Db(); await Seed(db); var service = Service(db); var seven = await service.Get(new() { Period = "7dias" }, default, Today); Assert.Equal(3, seven.Ventas.Cantidad); Assert.Contains(seven.Origenes, x => x.Origen == "Directa"); Assert.Equal(new DateOnly(2026, 12, 5), seven.Periodo.Desde);
        var yesterday = await service.Get(new() { Period = "ayer" }, default, Today); Assert.Equal(0, yesterday.Ventas.Cantidad); Assert.Equal(2, yesterday.Pedidos.Pendientes);
        var month = await service.Get(new() { Period = "mes" }, default, Today); Assert.Equal(3, month.Ventas.Cantidad); Assert.Equal(new DateOnly(2026, 12, 1), month.Periodo.Desde);
        var custom = await service.Get(new() { Period = "personalizado", DateFrom = new(2026, 12, 5), DateTo = new(2026, 12, 5) }, default, Today); Assert.Equal(1, custom.Ventas.Cantidad); Assert.Equal(200, custom.Ventas.Total);
    }
}
