using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class DirectSaleTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static DirectSaleService Service(DelSaborDbContext db) => new(db, new CommercialCartService(db, new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance), new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance)));
    private static CartItemRequest Item(long id = 1, int quantity = 1, bool manual = false, decimal? price = null, string? reason = null) => new() { ProductoId = id, Cantidad = quantity, EsPrecioManual = manual, PrecioUnitario = price, MotivoPrecio = reason, Personalizacion = "Diseño", Notas = "Caja" };
    private static CreateDirectSaleRequest Request(long channel = 1, long? customer = null, params CartItemRequest[] items) => new() { Carrito = new() { ClienteId = customer, CanalVentaId = channel, Fecha = new(2026, 1, 5), Items = items.ToList<CartItemRequest?>() }, Observaciones = "Mostrador" };
    private static async Task Seed(DelSaborDbContext db)
    {
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Rappi", Activo = true }, new CanalVenta { CanalVentaId = 3, Nombre = "Inactivo", Activo = false });
        db.Cliente.AddRange(new Cliente { ClienteId = 1, Nombre = "Cliente", TipoCliente = "Particular", Activo = true }, new Cliente { ClienteId = 2, Nombre = "Inactivo", TipoCliente = "Particular", Activo = false });
        db.Producto.AddRange(new Producto { ProductoId = 1, Nombre = "Brownie", CategoriaProductoId = 1, Activo = true }, new Producto { ProductoId = 2, Nombre = "Mousse", CategoriaProductoId = 1, Activo = true });
        db.PrecioProducto.AddRange(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 45, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 2, ProductoId = 2, TipoPrecio = "Base", Precio = 35, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 3, ProductoId = 1, TipoPrecio = "Canal", CanalVentaId = 2, Precio = 50, Activo = true, Prioridad = 10, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 4, ProductoId = 1, TipoPrecio = "Volumen", CantidadMinima = 100, Precio = 30, Activo = true, Prioridad = 1, FechaInicio = new(2026, 1, 1) });
        await db.SaveChangesAsync();
    }
    [Theory] [InlineData(null)] [InlineData(1L)] public async Task CreatesDirectSaleAndPreservesSnapshot(long? customer)
    {
        await using var db = Db(); await Seed(db); var (created, error) = await Service(db).Create(Request(1, customer, Item()), default); Assert.Null(error); Assert.NotNull(created);
        var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); Assert.Equal("Directa", sale.TipoOrigen); Assert.Equal("Registrada", sale.Estado); Assert.Null(sale.PedidoId); Assert.Null(sale.CotizacionId); Assert.Equal(customer, sale.ClienteId); Assert.Equal(45, sale.Total); Assert.Equal("SinPago", created.ResumenPago.EstadoFinanciero); Assert.Equal(45, created.ResumenPago.SaldoPendiente);
        var line = Assert.Single(sale.VentaDetalle); Assert.Null(line.PedidoDetalleId); Assert.Null(line.CotizacionDetalleId); Assert.Equal("Brownie", line.Descripcion); Assert.Equal("Diseño", line.Personalizacion); Assert.Equal("Caja", line.Observaciones);
        (await db.PrecioProducto.FindAsync(1L))!.Precio = 50; (await db.Producto.FindAsync(1L))!.Nombre = "Nuevo"; await db.SaveChangesAsync(); var detail = await new OrderToSaleService(db).Get(sale.VentaId, default); Assert.Equal("Brownie", detail!.Items.Single().Descripcion); Assert.Equal(45, detail.Items.Single().PrecioUnitario);
        Assert.Equal("Directa", (await new SaleQueryService(db).List(new(), default)).Items.Single().TipoOrigen);
    }
    [Fact] public async Task ResolvesChannelVolumeAndManualPrices()
    {
        await using var db = Db(); await Seed(db); var s = Service(db);
        Assert.Equal(50, (await s.Create(Request(2, null, Item()), default)).Sale!.Total);
        Assert.Equal(3600, (await s.Create(Request(2, null, Item(quantity: 120)), default)).Sale!.Total);
        var manual = (await s.Create(Request(2, null, Item(manual: true, price: 45, reason: "Cliente frecuente")), default)).Sale!;
        var line = await db.VentaDetalle.SingleAsync(x => x.VentaId == manual.VentaId); Assert.Equal(50, line.PrecioReferencia); Assert.Equal(45, line.PrecioUnitario); Assert.Equal("Cliente frecuente", line.MotivoAjustePrecio);
    }
    [Fact] public async Task AppliesPromotionAndKeepsHistoricalDiscount()
    {
        await using var db = Db(); await Seed(db); var promotion = new Promocion { PromocionId = 1, Nombre = "2x1", TipoPromocion = "NxM", CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", Prioridad = 10, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] }; db.Promocion.Add(promotion); await db.SaveChangesAsync();
        var (sale, error) = await Service(db).Create(Request(1, null, Item(), Item(2)), default); Assert.Null(error); Assert.Equal(45, sale!.Total); promotion.Activa = false; await db.SaveChangesAsync(); var lines = await db.VentaDetalle.Where(x => x.VentaId == sale.VentaId).ToListAsync(); Assert.Equal(35, lines.Sum(x => x.DescuentoPromocion)); Assert.Equal(1, lines.Single(x => x.ProductoId == 2).PromocionId);
    }
    [Fact] public async Task RejectsInvalidCartAndInactiveReferences()
    {
        await using var db = Db(); await Seed(db); var s = Service(db); Assert.NotNull((await s.Create(Request(), default)).Error); Assert.NotNull((await s.Create(Request(3, null, Item()), default)).Error); Assert.NotNull((await s.Create(Request(1, 2, Item()), default)).Error); Assert.NotNull((await s.Create(Request(1, null, Item(manual: true, price: 40)), default)).Error); (await db.Producto.FindAsync(1L))!.Activo = false; await db.SaveChangesAsync(); Assert.NotNull((await s.Create(Request(1, null, Item()), default)).Error); Assert.Empty(db.Venta);
    }
}
