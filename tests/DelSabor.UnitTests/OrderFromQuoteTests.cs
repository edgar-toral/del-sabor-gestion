using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class OrderFromQuoteTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db, string state = "Aceptada", bool eventDate = true)
    {
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Pastelería", Activo = true });
        db.Producto.Add(new Producto { ProductoId = 1, Nombre = "Nombre actual", CategoriaProductoId = 1, Activo = true });
        db.PrecioProducto.Add(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 999, Prioridad = 100, Activo = true, FechaInicio = new(2026, 1, 1) });
        db.Cotizacion.Add(new Cotizacion { CotizacionId = 1, Folio = "COT-001", Estado = state, CanalVentaId = 1, FechaCotizacion = new(2026, 1, 1), FechaEvento = eventDate ? new DateTime(2027, 5, 1, 10, 0, 0) : null, Subtotal = 90, DescuentoPromocion = 20, Total = 70, Observaciones = "Entrega especial", CotizacionDetalle = [new CotizacionDetalle { CotizacionDetalleId = 1, ProductoId = 1, PrecioProductoId = 1, PromocionId = 5, Descripcion = "Pastel histórico", Cantidad = 1, PrecioReferencia = 50, PrecioUnitario = 45, ImporteBruto = 45, DescuentoPromocion = 10, TotalLinea = 35, MotivoAjustePrecio = "Acuerdo", Personalizacion = "Diseño dinosaurio", Observaciones = "Nombre Ernesto", Orden = 2 }, new CotizacionDetalle { CotizacionDetalleId = 2, ProductoId = 1, PrecioProductoId = 1, PromocionId = 5, Descripcion = "Brownie histórico", Cantidad = 1, PrecioReferencia = 50, PrecioUnitario = 45, ImporteBruto = 45, DescuentoPromocion = 10, TotalLinea = 35, MotivoAjustePrecio = "Acuerdo", Personalizacion = "Sin nuez", Orden = 1 }] });
        await db.SaveChangesAsync();
    }
    [Fact] public async Task CreatesPendingOrderWithHistoricalSnapshotAndTraceability()
    {
        await using var db = Db(); await Seed(db); var s = new OrderFromQuoteService(db, new TestFolioService());
        var (created, existing, error, _) = await s.Create(1, new(), default); Assert.Null(error); Assert.Null(existing); Assert.NotNull(created); Assert.StartsWith("PED-", created.Folio); Assert.Equal("Pendiente", created.Estado); Assert.Equal(70, created.Total);
        var order = await db.Pedido.Include(x => x.PedidoDetalle).SingleAsync(); Assert.Equal(1, order.CotizacionId); Assert.Equal(new DateTime(2027, 5, 1, 10, 0, 0), order.FechaEntrega); Assert.Equal(PricingService.Today(), DateOnly.FromDateTime(order.FechaPedido)); Assert.Equal("Aceptada", (await db.Cotizacion.FindAsync(1L))!.Estado);
        var lines = order.PedidoDetalle.OrderBy(x => x.Orden).ToList(); Assert.Equal(new[] { 1, 2 }, lines.Select(x => x.Orden)); Assert.Equal(2, lines[0].CotizacionDetalleId); Assert.Equal(1, lines[1].CotizacionDetalleId); Assert.Equal(50, lines[1].PrecioReferencia); Assert.Equal(45, lines[1].PrecioUnitario); Assert.Equal(10, lines[1].DescuentoPromocion); Assert.Equal(35, lines[1].TotalLinea); Assert.Equal(5, lines[1].PromocionId); Assert.Equal("Diseño dinosaurio", lines[1].Personalizacion); Assert.Equal("Nombre Ernesto", lines[1].Observaciones); Assert.Equal("Pastel histórico", lines[1].Descripcion);
        var detail = await s.Get(created.PedidoId, default); Assert.NotNull(detail); Assert.Equal("Brownie histórico", detail.Items[0].Descripcion); Assert.Equal("Pastel histórico", detail.Items[1].Descripcion); Assert.Equal(45, detail.Items[1].PrecioUnitario);
        (await db.Producto.FindAsync(1L))!.Nombre = "Otro nombre"; (await db.PrecioProducto.FindAsync(1L))!.Precio = 2000; await db.SaveChangesAsync();
        detail = await s.Get(created.PedidoId, default); Assert.Equal("Pastel histórico", detail!.Items[1].Descripcion); Assert.Equal(45, detail.Items[1].PrecioUnitario);
    }
    [Theory] [InlineData("Borrador")] [InlineData("Enviada")] [InlineData("Rechazada")] [InlineData("Expirada")] [InlineData("Cancelada")]
    public async Task OtherStatesCannotBeConverted(string status)
    {
        await using var db = Db(); await Seed(db, status); var result = await new OrderFromQuoteService(db, new TestFolioService()).Create(1, new(), default); Assert.NotNull(result.Error); Assert.Empty(db.Pedido);
    }
    [Fact] public async Task DuplicateReturnsExistingOrder()
    {
        await using var db = Db(); await Seed(db); var s = new OrderFromQuoteService(db, new TestFolioService()); var first = await s.Create(1, new(), default); var second = await s.Create(1, new(), default); Assert.NotNull(second.Error); Assert.Equal(first.Created!.PedidoId, second.Existing!.PedidoId); Assert.Single(db.Pedido);
    }
    [Fact] public async Task DeliveryCanBeProvidedOrLeftEmptyIfQuoteHasNoEvent()
    {
        await using var db = Db(); await Seed(db, eventDate: false); var s = new OrderFromQuoteService(db, new TestFolioService()); var date = new DateTime(2027, 6, 1, 12, 0, 0); var result = await s.Create(1, new() { FechaEntrega = date }, default); Assert.Equal(date, (await db.Pedido.FindAsync(result.Created!.PedidoId))!.FechaEntrega);
    }
    [Fact] public async Task DeliveryCanBeNullWhenNoEventIsRecorded()
    {
        await using var db = Db(); await Seed(db, eventDate: false); var result = await new OrderFromQuoteService(db, new TestFolioService()).Create(1, new(), default); Assert.Null((await db.Pedido.FindAsync(result.Created!.PedidoId))!.FechaEntrega);
    }
    [Fact] public async Task InvalidTotalAndMissingLinesAreRejected()
    {
        await using var db = Db(); await Seed(db); var q = await db.Cotizacion.Include(x => x.CotizacionDetalle).SingleAsync(); q.Total = -1; await db.SaveChangesAsync(); var s = new OrderFromQuoteService(db, new TestFolioService()); Assert.NotNull((await s.Create(1, new(), default)).Error); q.Total = 70; db.CotizacionDetalle.RemoveRange(q.CotizacionDetalle); await db.SaveChangesAsync(); Assert.NotNull((await s.Create(1, new(), default)).Error); Assert.Empty(db.Pedido);
    }
    [Fact] public async Task AcceptThenChangeCurrentPriceStillCopiesQuotePrice()
    {
        await using var db = Db(); await Seed(db, "Enviada"); var state = new QuoteStatusService(db, NullLogger<QuoteStatusService>.Instance); Assert.Null((await state.Transition(1, "Aceptada", null, default)).Error); var price = await db.PrecioProducto.FindAsync(1L); price!.Precio = 1234; await db.SaveChangesAsync(); var result = await new OrderFromQuoteService(db, new TestFolioService()).Create(1, new(), default); Assert.NotNull(result.Created); Assert.All(db.PedidoDetalle, x => Assert.Equal(45, x.PrecioUnitario));
    }
}
