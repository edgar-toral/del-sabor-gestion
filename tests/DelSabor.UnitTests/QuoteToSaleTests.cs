using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class QuoteToSaleTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db, string state = "Aceptada")
    {
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true });
        db.Producto.Add(new Producto { ProductoId = 1, Nombre = "Nombre actual", Activo = true });
        db.PrecioProducto.Add(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 50, Activo = true });
        db.Promocion.Add(new Promocion { PromocionId = 8, Nombre = "Promoción anterior", TipoPromocion = "Monto", Activa = false });
        db.Cotizacion.Add(new Cotizacion { CotizacionId = 1, Folio = "COT-2026-015", Estado = state, CanalVentaId = 1, Subtotal = 70, DescuentoPromocion = 35, Total = 35, Observaciones = "Especial", CotizacionDetalle = [new CotizacionDetalle { CotizacionDetalleId = 5, ProductoId = 1, PrecioProductoId = 1, PromocionId = 8, Descripcion = "Producto histórico", Cantidad = 2, PrecioReferencia = 50, PrecioUnitario = 35, ImporteBruto = 70, DescuentoPromocion = 35, TotalLinea = 35, MotivoAjustePrecio = "Acuerdo", Personalizacion = "Diseño", Observaciones = "Caja", Orden = 1 }] });
        await db.SaveChangesAsync();
    }
    [Fact] public async Task AcceptedQuoteCreatesSaleUsingHistoricalSnapshotWithoutOrderOrPayments()
    {
        await using var db = Db(); await Seed(db); var result = await new QuoteToSaleService(db).Create(1, default); Assert.Null(result.Error); Assert.NotNull(result.Created); Assert.Equal("Registrada", result.Created.Estado); Assert.Equal("SinPago", result.Created.ResumenPago.EstadoFinanciero); Assert.Equal(35, result.Created.ResumenPago.SaldoPendiente);
        var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); Assert.Equal("Cotizacion", sale.TipoOrigen); Assert.Equal(1, sale.CotizacionId); Assert.Null(sale.PedidoId); Assert.Equal("Especial", sale.Observaciones); var line = Assert.Single(sale.VentaDetalle); Assert.Equal(5, line.CotizacionDetalleId); Assert.Null(line.PedidoDetalleId); Assert.Equal(50, line.PrecioReferencia); Assert.Equal(35, line.PrecioUnitario); Assert.Equal(8, line.PromocionId); Assert.Equal(35, line.DescuentoPromocion); Assert.Equal("Producto histórico", line.Descripcion); Assert.Equal("Diseño", line.Personalizacion); Assert.Equal("Caja", line.Observaciones);
        Assert.Empty(db.Pedido); Assert.Empty(db.PedidoDetalle); Assert.Empty(db.PagoCliente); Assert.Equal("Aceptada", (await db.Cotizacion.SingleAsync()).Estado);
        var item = Assert.Single((await new SaleQueryService(db).List(new(), default)).Items); Assert.Equal("Cotizacion", item.TipoOrigen); Assert.Equal("COT-2026-015", item.CotizacionFolio); var quote = await new QuoteQueryService(db).Get(1, default); Assert.Equal(sale.VentaId, quote!.Venta!.VentaId);
        Assert.NotNull((await new OrderFromQuoteService(db, new TestFolioService()).Create(1, new CreateOrderRequest(), default)).Error);
    }
    [Theory] [InlineData("Borrador")] [InlineData("Enviada")] [InlineData("Rechazada")] [InlineData("Expirada")] [InlineData("Cancelada")]
    public async Task RejectsOtherQuoteStates(string state)
    { await using var db = Db(); await Seed(db, state); Assert.NotNull((await new QuoteToSaleService(db).Create(1, default)).Error); Assert.Empty(db.Venta); }
    [Fact] public async Task ExistingOrderPreventsSale()
    { await using var db = Db(); await Seed(db); db.Pedido.Add(new Pedido { PedidoId = 2, CotizacionId = 1, Folio = "PED-2026-001", Estado = "Pendiente", CanalVentaId = 1 }); await db.SaveChangesAsync(); var r = await new QuoteToSaleService(db).Create(1, default); Assert.NotNull(r.Error); Assert.Equal(2, r.Order!.PedidoId); Assert.Empty(db.Venta); }
    [Fact] public async Task ExistingSalePreventsSaleAndOrder()
    { await using var db = Db(); await Seed(db); var s = new QuoteToSaleService(db); var first = await s.Create(1, default); var second = await s.Create(1, default); Assert.Equal(first.Created!.VentaId, second.Sale!.VentaId); Assert.NotNull(second.Error); Assert.Single(db.Venta); Assert.NotNull((await new OrderFromQuoteService(db, new TestFolioService()).Create(1, new(), default)).Error); Assert.Empty(db.Pedido); }
    [Fact] public async Task InvalidTotalsAndMissingItemsAreRejected()
    { await using var db = Db(); await Seed(db); var q = await db.Cotizacion.Include(x => x.CotizacionDetalle).SingleAsync(); q.Total = -1; await db.SaveChangesAsync(); var s = new QuoteToSaleService(db); Assert.NotNull((await s.Create(1, default)).Error); q.Total = 35; db.CotizacionDetalle.RemoveRange(q.CotizacionDetalle); await db.SaveChangesAsync(); Assert.NotNull((await s.Create(1, default)).Error); Assert.Empty(db.Venta); }
    [Fact] public async Task MissingQuoteIsNotFound()
    { await using var db = Db(); Assert.True((await new QuoteToSaleService(db).Create(999, default)).NotFound); }
}
