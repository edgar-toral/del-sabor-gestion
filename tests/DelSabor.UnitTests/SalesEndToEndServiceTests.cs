using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Dashboard;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class SalesEndToEndServiceTests
{
    [Fact]
    public async Task QuoteOrderPaymentsSaleAndDashboardPreserveHistoricalSnapshot()
    {
        await using var db = new DelSaborDbContext(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var day = PricingService.Today(); var date = day.ToDateTime(TimeOnly.MinValue); var weekDay = (byte)(day.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)day.DayOfWeek);
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true });
        db.Cliente.Add(new Cliente { ClienteId = 1, Nombre = "Cliente", TipoCliente = "Particular", Activo = true });
        db.MedioPago.Add(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true });
        db.Producto.AddRange(new Producto { ProductoId = 1, Nombre = "Pastel", CategoriaProductoId = 1, Activo = true }, new Producto { ProductoId = 2, Nombre = "Brownie", CategoriaProductoId = 1, Activo = true });
        db.PrecioProducto.AddRange(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 50, Activo = true, Prioridad = 100, FechaInicio = date.AddDays(-1) }, new PrecioProducto { PrecioProductoId = 2, ProductoId = 2, TipoPrecio = "Base", Precio = 35, Activo = true, Prioridad = 100, FechaInicio = date.AddDays(-1) });
        db.Promocion.Add(new Promocion { PromocionId = 1, Nombre = "2x1", TipoPromocion = "NxM", CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", Prioridad = 10, Activa = true, FechaInicio = date.AddDays(-1), FechaFin = date.AddDays(30), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = weekDay }] });
        await db.SaveChangesAsync();
        var cart = new CommercialCartService(db, new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance), new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance));
        var folios = new TestFolioService(); var quoteStatus = new QuoteStatusService(db, NullLogger<QuoteStatusService>.Instance);
        var saved = await new QuoteSaveService(db, cart, folios, quoteStatus).Save(null, new QuoteSaveRequest { Carrito = new() { ClienteId = 1, CanalVentaId = 1, Fecha = day, Items = [new CartItemRequest { ProductoId = 1, Cantidad = 1, EsPrecioManual = true, PrecioUnitario = 45, MotivoPrecio = "Cliente frecuente", Personalizacion = "Diseño" }, new CartItemRequest { ProductoId = 2, Cantidad = 1 }] }, VigenciaHasta = day.AddDays(3), FechaEvento = day.AddDays(1) }, default);
        Assert.Null(saved.Error); Assert.Matches(@"^COT-\d{4}-\d{4,}$", saved.Saved!.Folio!); Assert.Equal(45, saved.Saved.Total);
        var quoteId = saved.Saved.CotizacionId; Assert.Null((await quoteStatus.Transition(quoteId, "Enviada", null, default)).Error); Assert.Null((await quoteStatus.Transition(quoteId, "Aceptada", null, default)).Error);
        var orders = new OrderFromQuoteService(db, folios); var orderResult = await orders.Create(quoteId, new CreateOrderRequest(), default); Assert.Null(orderResult.Error); var orderId = orderResult.Created!.PedidoId; Assert.Matches(@"^PED-\d{4}-\d{4,}$", orderResult.Created.Folio!);
        Assert.NotNull((await orders.Create(quoteId, new(), default)).Error); Assert.NotNull((await new QuoteToSaleService(db).Create(quoteId, default)).Error);
        var orderPayments = new OrderPaymentService(db); Assert.Null((await orderPayments.Create(orderId, new CreateOrderPaymentRequest { MedioPagoId = 1, TipoPago = "Anticipo", Monto = 10, FechaPago = date }, null, default)).Error);
        var orderStatus = new OrderStatusService(db, NullLogger<OrderStatusService>.Instance); foreach (var next in new[] { "Confirmado", "Programado", "EnProduccion", "Listo" }) Assert.Null((await orderStatus.Transition(orderId, next, default)).Error);
        (await db.PrecioProducto.FindAsync(1L))!.Precio = 99; (await db.Promocion.FindAsync(1L))!.Activa = false; (await db.Producto.FindAsync(1L))!.Nombre = "Nuevo nombre"; await db.SaveChangesAsync();
        var conversion = await new OrderToSaleService(db).Create(orderId, default); Assert.Null(conversion.Error); var saleId = conversion.Created!.VentaId; Assert.Null(conversion.Created.Folio); Assert.NotNull((await new OrderToSaleService(db).Create(orderId, default)).Error);
        var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); var line = sale.VentaDetalle.Single(x => x.ProductoId == 1); var free = sale.VentaDetalle.Single(x => x.ProductoId == 2); Assert.Equal(quoteId, sale.CotizacionId); Assert.Equal(orderId, sale.PedidoId); Assert.Equal(50, line.PrecioReferencia); Assert.Equal(45, line.PrecioUnitario); Assert.Equal(1, line.PrecioProductoId); Assert.Equal("Cliente frecuente", line.MotivoAjustePrecio); Assert.Equal("Diseño", line.Personalizacion); Assert.Equal("Pastel", line.Descripcion); Assert.NotNull(line.PedidoDetalleId); Assert.NotNull(line.CotizacionDetalleId); Assert.Equal(1, free.PromocionId); Assert.Equal(35, free.DescuentoPromocion);
        var pay = new SalePaymentService(db, NullLogger<SalePaymentService>.Instance); Assert.Null((await pay.Create(saleId, new CreateSalePaymentRequest { MedioPagoId = 1, TipoPago = "Abono", Monto = 15, FechaPago = date }, null, default)).Error);
        Assert.Null((await orderStatus.Transition(orderId, "Entregado", default)).Error); Assert.Null((await pay.Create(saleId, new CreateSalePaymentRequest { MedioPagoId = 1, TipoPago = "Liquidacion", Monto = 20, FechaPago = date }, null, default)).Error); Assert.Null((await new SaleStatusService(db, NullLogger<SaleStatusService>.Instance).Transition(saleId, "Completada", default)).Error);
        var detail = (await new OrderToSaleService(db).Get(saleId, default))!; Assert.Equal("Pagado", detail.ResumenPago.EstadoFinanciero); Assert.Equal(45, detail.ResumenPago.TotalPagado); Assert.Equal(0, detail.ResumenPago.SaldoPendiente); Assert.Equal(3, detail.Pagos.Count); Assert.All(await db.PagoCliente.ToListAsync(), p => { Assert.Equal(orderId, p.PedidoId); Assert.Equal(saleId, p.VentaId); });
        var dashboard = await new SalesDashboardService(db, quoteStatus).Get(new(), default, day); Assert.Equal(1, dashboard.Ventas.Cantidad); Assert.Equal(45, dashboard.Ventas.Total); Assert.Equal(45, dashboard.Ventas.Cobrado); Assert.Equal(0, dashboard.Ventas.Saldo);
    }
}
