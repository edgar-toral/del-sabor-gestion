using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class OrderToSaleTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db, string state = "Listo")
    {
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true });
        db.MedioPago.Add(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true });
        db.PrecioProducto.Add(new PrecioProducto { PrecioProductoId = 7, ProductoId = 1, TipoPrecio = "Base", Precio = 50, Activo = true });
        db.Promocion.Add(new Promocion { PromocionId = 10, Nombre = "Anterior", TipoPromocion = "Monto", Activa = false });
        db.Pedido.Add(new Pedido { PedidoId = 1, CotizacionId = 12, CanalVentaId = 1, Estado = state, Subtotal = 1050, DescuentoPromocion = 50, Total = 1000, PedidoDetalle = [new PedidoDetalle { PedidoDetalleId = 2, CotizacionDetalleId = 3, ProductoId = 1, PrecioProductoId = 7, PromocionId = 10, Cantidad = 30, PrecioReferencia = 40, PrecioUnitario = 35, ImporteBruto = 1050, DescuentoPromocion = 50, TotalLinea = 1000, Descripcion = "Brownie", Personalizacion = "Especial" }] });
        await db.SaveChangesAsync();
    }
    [Theory] [InlineData("Listo")] [InlineData("Entregado")]
    public async Task ReadyOrDeliveredOrderCreatesSaleAndPreservesSnapshot(string state)
    {
        await using var db = Db(); await Seed(db, state); var service = new OrderToSaleService(db);
        var result = await service.Create(1, default); Assert.Null(result.Error); var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); var line = Assert.Single(sale.VentaDetalle);
        Assert.Equal("Registrada", sale.Estado); Assert.Equal("Pedido", sale.TipoOrigen); Assert.Equal(1, sale.PedidoId); Assert.Equal(12, sale.CotizacionId); Assert.Equal(2, line.PedidoDetalleId); Assert.Equal(3, line.CotizacionDetalleId); Assert.Equal(35, line.PrecioUnitario); Assert.Equal(40, line.PrecioReferencia); Assert.Equal(10, line.PromocionId); Assert.Equal(50, line.DescuentoPromocion); Assert.Equal("Especial", line.Personalizacion); Assert.Equal(state, (await db.Pedido.SingleAsync()).Estado);
        Assert.NotNull((await service.Create(1, default)).Existing); Assert.Single(await db.Venta.ToListAsync());
    }
    [Theory] [InlineData("Pendiente")] [InlineData("Confirmado")] [InlineData("Programado")] [InlineData("EnProduccion")] [InlineData("Cancelado")]
    public async Task OtherStatesCannotCreateSale(string state)
    { await using var db = Db(); await Seed(db, state); Assert.NotNull((await new OrderToSaleService(db).Create(1, default)).Error); Assert.Empty(await db.Venta.ToListAsync()); }
    [Fact] public async Task TransfersPaymentsWithoutDuplicatingAndLinksLaterPayments()
    {
        await using var db = Db(); await Seed(db); db.PagoCliente.AddRange(new PagoCliente { PagoClienteId = 1, PedidoId = 1, MedioPagoId = 1, Monto = 300, TipoPago = "Anticipo" }, new PagoCliente { PagoClienteId = 2, PedidoId = 1, MedioPagoId = 1, Monto = 200, TipoPago = "Abono" }); await db.SaveChangesAsync();
        var result = await new OrderToSaleService(db).Create(1, default); Assert.Null(result.Error); Assert.Equal(500, result.Created!.ResumenPago.TotalPagado); Assert.Equal(500, result.Created.ResumenPago.SaldoPendiente); Assert.Equal("PagoParcial", result.Created.ResumenPago.EstadoFinanciero); Assert.Equal(2, await db.PagoCliente.CountAsync()); Assert.All(await db.PagoCliente.ToListAsync(), p => { Assert.Equal(1, p.PedidoId); Assert.Equal(result.Created.VentaId, p.VentaId); });
        var payment = await new OrderPaymentService(db).Create(1, new CreateOrderPaymentRequest { MedioPagoId = 1, TipoPago = "Abono", Monto = 100, FechaPago = DateTime.Today }, null, default); Assert.Null(payment.Error); Assert.Equal(result.Created.VentaId, (await db.PagoCliente.OrderByDescending(x => x.PagoClienteId).FirstAsync()).VentaId);
    }
    [Fact] public async Task RejectsMissingOrInconsistentDetails()
    { await using var db = Db(); await Seed(db); var order = await db.Pedido.Include(x => x.PedidoDetalle).SingleAsync(); order.Total = 999; await db.SaveChangesAsync(); Assert.NotNull((await new OrderToSaleService(db).Create(1, default)).Error); Assert.Empty(await db.Venta.ToListAsync()); }
}
