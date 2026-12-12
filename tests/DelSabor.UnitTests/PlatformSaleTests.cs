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

public sealed class PlatformSaleTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static DirectSaleService Service(DelSaborDbContext db) => new(db, new CommercialCartService(db, new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance), new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance)));
    private static CreateDirectSaleRequest Request(long channel, int qty = 1, bool items = true) => new() { TipoOrigen = "Plataforma", Carrito = new() { CanalVentaId = channel, Fecha = new(2026, 1, 5), Items = items ? [new CartItemRequest { ProductoId = 1, Cantidad = qty }] : [] } };
    private static async Task Seed(DelSaborDbContext db)
    {
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Rappi", Activo = true, ComisionPorcentaje = 30 }, new CanalVenta { CanalVentaId = 2, Nombre = "Uber Eats", Activo = true }, new CanalVenta { CanalVentaId = 3, Nombre = "Pastelería", Activo = true }, new CanalVenta { CanalVentaId = 4, Nombre = "DiDi Food", Activo = false });
        db.Producto.Add(new Producto { ProductoId = 1, Nombre = "Brownie", CategoriaProductoId = 1, Activo = true });
        db.PrecioProducto.AddRange(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 35, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 2, ProductoId = 1, TipoPrecio = "Canal", CanalVentaId = 1, Precio = 50, Activo = true, Prioridad = 10, FechaInicio = new(2026, 1, 1) });
        await db.SaveChangesAsync();
    }
    [Fact] public async Task PlatformSaleUsesChannelPriceAndCurrentCommissionWithoutChangingTotal()
    {
        await using var db = Db(); await Seed(db); var result = await Service(db).Create(Request(1, 20), default); Assert.Null(result.Error); Assert.Equal(1000, result.Sale!.Total); Assert.Equal(300, result.Sale.EstimacionPlataforma!.ComisionEstimada); Assert.Equal(700, result.Sale.EstimacionPlataforma.NetoEstimado); Assert.Equal("SinPago", result.Sale.ResumenPago.EstadoFinanciero);
        var sale = await db.Venta.Include(x => x.VentaDetalle).SingleAsync(); Assert.Equal("Plataforma", sale.TipoOrigen); Assert.Equal(1000, sale.Total); Assert.Equal(0, sale.DescuentoManual); Assert.Equal(0, sale.DescuentoPromocion); Assert.Equal(50, sale.VentaDetalle.Single().PrecioUnitario); Assert.Null(sale.ClienteId); Assert.Empty(db.PagoCliente);
        (await db.CanalVenta.FindAsync(1L))!.ComisionPorcentaje = 25; (await db.PrecioProducto.FindAsync(2L))!.Precio = 90; await db.SaveChangesAsync(); var detail = (await new OrderToSaleService(db).Get(sale.VentaId, default))!; Assert.Equal(25, detail.EstimacionPlataforma!.ComisionPorcentaje); Assert.Equal(250, detail.EstimacionPlataforma.ComisionEstimada); Assert.Equal(50, detail.Items.Single().PrecioUnitario);
    }
    [Fact] public async Task NullCommissionAndInvalidChannelsAreHandled()
    {
        await using var db = Db(); await Seed(db); var options = await new PlatformChannelService(db).Options(default); Assert.Equal(2, options.Count); Assert.Null((await new PlatformChannelService(db).Estimate(2, 100, default))!.ComisionEstimada); var service = Service(db); Assert.NotNull((await service.Create(Request(3), default)).Error); Assert.NotNull((await service.Create(Request(4), default)).Error); Assert.NotNull((await service.Create(Request(1, items: false), default)).Error); Assert.Empty(db.Venta);
    }
    [Fact] public async Task PromotionIsAppliedOnlyForSelectedPlatform()
    {
        await using var db = Db(); await Seed(db); db.Promocion.Add(new Promocion { PromocionId = 1, Nombre = "Rappi", TipoPromocion = "Porcentaje", PorcentajeDescuento = 10, Prioridad = 1, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCanal = [new() { CanalVentaId = 1 }], PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] }); await db.SaveChangesAsync();
        var service = Service(db); var rappi = await service.Create(Request(1), default); var uber = await service.Create(Request(2), default); Assert.Null(rappi.Error); Assert.Null(uber.Error); Assert.Equal(45, rappi.Sale!.Total); Assert.Equal(35, uber.Sale!.Total);
    }
}
