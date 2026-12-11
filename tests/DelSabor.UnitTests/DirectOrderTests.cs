using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DelSabor.UnitTests;

public sealed class DirectOrderTests
{
    private static readonly DateOnly Day = new(2026, 1, 5);
    private static readonly DateTime Delivery = new(2027, 1, 5, 15, 30, 0);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static DirectOrderService Service(DelSaborDbContext db) => new(db, new CommercialCartService(db, new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance), new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance)), new TestFolioService());
    private static CartItemRequest Item(long id = 1, int quantity = 1, bool manual = false, decimal? price = null, string? reason = null) => new() { ProductoId = id, Cantidad = quantity, EsPrecioManual = manual, PrecioUnitario = price, MotivoPrecio = reason, Personalizacion = "Diseño dinosaurio", Notas = "Caja alta" };
    private static CreateDirectOrderRequest Request(long channel = 1, long? customer = null, params CartItemRequest[] items) => new() { Carrito = new() { ClienteId = customer, CanalVentaId = channel, Fecha = Day, Items = items.ToList<CartItemRequest?>() }, FechaEntrega = Delivery, Observaciones = "Por la tarde" };
    private static async Task Seed(DelSaborDbContext db)
    {
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Rappi", Activo = true }, new CanalVenta { CanalVentaId = 3, Nombre = "Inactivo", Activo = false });
        db.Cliente.AddRange(new Cliente { ClienteId = 1, Nombre = "Cliente", TipoCliente = "Particular", Activo = true }, new Cliente { ClienteId = 2, Nombre = "Inactivo", TipoCliente = "Particular", Activo = false });
        db.Producto.AddRange(new Producto { ProductoId = 1, Nombre = "Brownie", CategoriaProductoId = 1, Activo = true }, new Producto { ProductoId = 2, Nombre = "Mousse", CategoriaProductoId = 1, Activo = true });
        db.PrecioProducto.AddRange(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 50, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 2, ProductoId = 2, TipoPrecio = "Base", Precio = 35, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 3, ProductoId = 1, TipoPrecio = "Canal", CanalVentaId = 2, Precio = 60, Activo = true, Prioridad = 10, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 4, ProductoId = 1, TipoPrecio = "Volumen", CantidadMinima = 100, Precio = 30, Activo = true, Prioridad = 1, FechaInicio = new(2026, 1, 1) }); await db.SaveChangesAsync();
    }
    [Theory] [InlineData(null)] [InlineData(1L)] public async Task CreatesDirectOrderWithHistoricalSnapshot(long? customer)
    {
        await using var db = Db(); await Seed(db); var (saved, error) = await Service(db).Create(Request(1, customer, Item()), Guid.NewGuid(), default); Assert.Null(error); Assert.NotNull(saved);
        var order = await db.Pedido.Include(x => x.PedidoDetalle).SingleAsync(); Assert.Null(order.CotizacionId); Assert.Equal(customer, order.ClienteId); Assert.Equal("Pendiente", order.Estado); Assert.Equal(Delivery, order.FechaEntrega); Assert.StartsWith("PED-", order.Folio); var line = Assert.Single(order.PedidoDetalle); Assert.Null(line.CotizacionDetalleId); Assert.Equal("Brownie", line.Descripcion); Assert.Equal("Diseño dinosaurio", line.Personalizacion); Assert.Equal("Caja alta", line.Observaciones); Assert.Equal(50, line.PrecioUnitario);
        (await db.PrecioProducto.FindAsync(1L))!.Precio = 999; (await db.Producto.FindAsync(1L))!.Nombre = "Nombre nuevo"; await db.SaveChangesAsync(); var detail = await new OrderFromQuoteService(db, new TestFolioService()).Get(saved.PedidoId, default); Assert.Equal("Brownie", detail!.Items.Single().Descripcion); Assert.Equal(50, detail.Items.Single().PrecioUnitario);
    }
    [Fact] public async Task ChannelVolumeAndManualPricesAreResolved()
    {
        await using var db = Db(); await Seed(db); var s = Service(db);
        var (channel, _) = await s.Create(Request(2, null, Item()), Guid.NewGuid(), default); Assert.Equal(60, channel!.Total);
        var (volume, _) = await s.Create(Request(2, null, Item(quantity: 100)), Guid.NewGuid(), default); Assert.Equal(3000, volume!.Total);
        var (manual, _) = await s.Create(Request(1, null, Item(manual: true, price: 45, reason: "Acuerdo")), Guid.NewGuid(), default); var detail = await new OrderFromQuoteService(db, new TestFolioService()).Get(manual!.PedidoId, default); Assert.Equal(50, detail!.Items[0].PrecioReferencia); Assert.Equal(45, detail.Items[0].PrecioUnitario); Assert.Equal("Acuerdo", detail.Items[0].MotivoAjustePrecio);
    }
    [Fact] public async Task PromotionAcrossLinesIsSaved()
    {
        await using var db = Db(); await Seed(db); db.Promocion.Add(new Promocion { PromocionId = 1, Nombre = "2x1", TipoPromocion = "NxM", CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", Prioridad = 10, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] }); await db.SaveChangesAsync(); var (saved, error) = await Service(db).Create(Request(1, null, Item(), Item(2)), Guid.NewGuid(), default); Assert.Null(error); Assert.Equal(50, saved!.Total); var order = await db.Pedido.Include(x => x.PedidoDetalle).SingleAsync(); Assert.Equal(35, order.DescuentoPromocion); Assert.Equal(1, order.PedidoDetalle.Single(x => x.ProductoId == 2).PromocionId);
    }
    [Fact] public async Task InvalidInputDoesNotCreateOrder()
    {
        await using var db = Db(); await Seed(db); var s = Service(db); Assert.NotNull((await s.Create(Request(), Guid.NewGuid(), default)).Error); Assert.NotNull((await s.Create(Request(3, null, Item()), Guid.NewGuid(), default)).Error); Assert.NotNull((await s.Create(Request(1, 2, Item()), Guid.NewGuid(), default)).Error); Assert.NotNull((await s.Create(Request(1, null, Item(manual: true, price: 45)), Guid.NewGuid(), default)).Error); (await db.Producto.FindAsync(1L))!.Activo = false; await db.SaveChangesAsync(); Assert.NotNull((await s.Create(Request(1, null, Item()), Guid.NewGuid(), default)).Error); Assert.Empty(db.Pedido);
    }
    [Fact] public async Task RetryReturnsSameOrderEvenIfPriceChanges()
    {
        await using var db = Db(); await Seed(db); var s = Service(db); var key = Guid.NewGuid(); var first = await s.Create(Request(1, null, Item()), key, default); (await db.PrecioProducto.FindAsync(1L))!.Precio = 999; await db.SaveChangesAsync(); var retry = await s.Create(Request(1, null, Item()), key, default); Assert.Equal(first.Order!.PedidoId, retry.Order!.PedidoId); Assert.Equal(50, retry.Order.Total); Assert.Equal(key, (await db.Pedido.SingleAsync()).IdempotencyKey); Assert.Single(db.Pedido);
    }
    [Fact] public async Task MissingDeliveryAndEmptyKeyAreRejected()
    {
        await using var db = Db(); await Seed(db); var s = Service(db);
        var missing = new CreateDirectOrderRequest { Carrito = Request(1, null, Item()).Carrito }; Assert.NotNull((await s.Create(missing, Guid.NewGuid(), default)).Error);
        Assert.NotNull((await s.Create(Request(1, null, Item()), Guid.Empty, default)).Error); Assert.Empty(db.Pedido);
    }
    [Fact] public async Task RetryRecognizesHistoricalGuidFolioWithoutModifyingIt()
    {
        await using var db = Db(); await Seed(db); var key = Guid.NewGuid(); var legacyFolio = $"PED-{key:N}";
        db.Pedido.Add(new Pedido { PedidoId = 99, Folio = legacyFolio, CanalVentaId = 1, Estado = "Pendiente", Total = 45 }); await db.SaveChangesAsync();
        var result = await Service(db).Create(Request(1, null, Item()), key, default);
        Assert.Equal(99, result.Order!.PedidoId); Assert.Equal(legacyFolio, result.Order.Folio); Assert.Null((await db.Pedido.FindAsync(99L))!.IdempotencyKey); Assert.Single(db.Pedido);
    }
    [Fact] public async Task FailureAfterReservationDoesNotPersistAnOrder()
    {
        var interceptor = new FailingSaveInterceptor();
        await using var db = new DelSaborDbContext(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).AddInterceptors(interceptor).Options);
        await Seed(db); interceptor.Fail = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => Service(db).Create(Request(1, null, Item()), Guid.NewGuid(), default));
        db.ChangeTracker.Clear(); Assert.Empty(await db.Pedido.ToListAsync()); Assert.Empty(await db.PedidoDetalle.ToListAsync());
    }
    private sealed class FailingSaveInterceptor : SaveChangesInterceptor
    {
        public bool Fail { get; set; }
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) => Fail ? throw new InvalidOperationException("Fallo de prueba") : base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
