using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class QuoteSaveTests
{
    private static readonly DateOnly Day = new(2026, 1, 5);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static QuoteSaveService Service(DelSaborDbContext db) => new(db, new CommercialCartService(db, new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance), new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance)), new TestFolioService());
    private static CartItemRequest Item(long id = 1, int quantity = 1, bool manual = false, decimal? price = null, string? reason = null) => new() { ProductoId = id, Cantidad = quantity, EsPrecioManual = manual, PrecioUnitario = price, MotivoPrecio = reason, Personalizacion = "Sin nuez", Notas = "Nota" };
    private static QuoteSaveRequest Request(long channel = 1, params CartItemRequest[] items) => new() { Carrito = new() { CanalVentaId = channel, Fecha = Day, Items = items.ToList<CartItemRequest?>() }, VigenciaHasta = PricingService.Today().AddYears(1), TipoEvento = "Boda" };
    private static async Task Seed(DelSaborDbContext db)
    {
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Rappi", Activo = true });
        db.Producto.AddRange(new Producto { ProductoId = 1, Nombre = "Brownie", CategoriaProductoId = 1, Activo = true }, new Producto { ProductoId = 2, Nombre = "Mousse", CategoriaProductoId = 1, Activo = true });
        db.PrecioProducto.AddRange(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 50, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 2, ProductoId = 2, TipoPrecio = "Base", Precio = 35, Activo = true, Prioridad = 100, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 3, ProductoId = 1, TipoPrecio = "Canal", CanalVentaId = 2, Precio = 60, Activo = true, Prioridad = 10, FechaInicio = new(2026, 1, 1) }, new PrecioProducto { PrecioProductoId = 4, ProductoId = 1, TipoPrecio = "Volumen", CantidadMinima = 100, Precio = 30, Activo = true, Prioridad = 1, FechaInicio = new(2026, 1, 1) });
        await db.SaveChangesAsync();
    }
    [Fact] public async Task CreatesDraftAndPreservesSnapshotAfterPriceChanges()
    {
        await using var db = Db(); await Seed(db); var service = Service(db); var (saved, error, _, _) = await service.Save(null, Request(1, Item()), default);
        Assert.Null(error); Assert.NotNull(saved); Assert.StartsWith("COT-", saved.Folio); Assert.Equal("Borrador", saved.Estado); Assert.Equal(50, saved.Total);
        var detail = await new QuoteQueryService(db).Get(saved.CotizacionId, default); Assert.NotNull(detail); var line = Assert.Single(detail.Items); Assert.Equal(50, line.PrecioReferencia); Assert.Equal(50, line.PrecioUnitario); Assert.Equal("Brownie", line.Descripcion); Assert.Equal("Sin nuez", line.Personalizacion); Assert.Equal("Nota", line.Observaciones);
        (await db.PrecioProducto.FindAsync(1L))!.Precio = 90; (await db.Producto.FindAsync(1L))!.Nombre = "Nuevo nombre"; await db.SaveChangesAsync();
        detail = await new QuoteQueryService(db).Get(saved.CotizacionId, default); Assert.Equal(50, detail!.Items[0].PrecioUnitario); Assert.Equal("Brownie", detail.Items[0].Descripcion);
    }
    [Fact] public async Task ManualPriceAndReasonAreStored()
    {
        await using var db = Db(); await Seed(db); var (saved, error, _, _) = await Service(db).Save(null, Request(1, Item(manual: true, price: 45, reason: "Cliente frecuente")), default);
        Assert.Null(error); var detail = await new QuoteQueryService(db).Get(saved!.CotizacionId, default); Assert.Equal(50, detail!.Items[0].PrecioReferencia); Assert.Equal(45, detail.Items[0].PrecioUnitario); Assert.Equal("Cliente frecuente", detail.Items[0].MotivoAjustePrecio);
    }
    [Fact] public async Task MissingPriceCanBeSavedWithManualPriceAndReason()
    {
        await using var db = Db(); await Seed(db); db.PrecioProducto.RemoveRange(db.PrecioProducto); await db.SaveChangesAsync();
        var (saved, error, _, _) = await Service(db).Save(null, Request(1, Item(manual: true, price: 45, reason: "Acuerdo")), default);
        Assert.Null(error); var detail = await new QuoteQueryService(db).Get(saved!.CotizacionId, default); Assert.Null(detail!.Items[0].PrecioReferencia); Assert.Equal(45, detail.Items[0].PrecioUnitario);
    }
    [Fact] public async Task PromotionAndLineOrderAreSavedAndRemovalRecalculates()
    {
        await using var db = Db(); await Seed(db); db.Promocion.Add(new Promocion { PromocionId = 1, Nombre = "2x1", TipoPromocion = "NxM", CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", Prioridad = 10, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] }); await db.SaveChangesAsync();
        var service = Service(db); var (saved, error, _, _) = await service.Save(null, Request(1, Item(), Item(2)), default); Assert.Null(error); Assert.Equal(50, saved!.Total);
        var detail = await new QuoteQueryService(db).Get(saved.CotizacionId, default); Assert.Equal(35, detail!.Cotizacion.DescuentoPromocion); Assert.Equal(1, detail.Items[1].PromocionId); Assert.Equal(new[] { 1, 2 }, detail.Items.Select(x => x.Orden));
        var (updated, _, _, _) = await service.Save(saved.CotizacionId, Request(1, Item()), default); Assert.Equal(50, updated!.Total); detail = await new QuoteQueryService(db).Get(saved.CotizacionId, default); Assert.Single(detail!.Items); Assert.Equal(0, detail.Cotizacion.DescuentoPromocion);
    }
    [Fact] public async Task QuantityAndChannelRecalculateOnUpdate()
    {
        await using var db = Db(); await Seed(db); var service = Service(db); var (saved, _, _, _) = await service.Save(null, Request(1, Item()), default);
        var (channel, _, _, _) = await service.Save(saved!.CotizacionId, Request(2, Item()), default); Assert.Equal(60, channel!.Total);
        var (volume, _, _, _) = await service.Save(saved.CotizacionId, Request(2, Item(quantity: 100)), default); Assert.Equal(3000, volume!.Total);
    }
    [Fact] public async Task RejectsInvalidAndNonDraftWithoutChangingQuote()
    {
        await using var db = Db(); await Seed(db); var service = Service(db);
        Assert.NotNull((await service.Save(null, Request(1), default)).Error);
        Assert.NotNull((await service.Save(null, Request(1, Item(manual: true, price: 45)), default)).Error);
        (await db.Producto.FindAsync(1L))!.Activo = false; await db.SaveChangesAsync(); Assert.NotNull((await service.Save(null, Request(1, Item()), default)).Error); Assert.Empty(db.Cotizacion);
        (await db.Producto.FindAsync(1L))!.Activo = true; await db.SaveChangesAsync(); var (created, _, _, _) = await service.Save(null, Request(1, Item()), default);
        var entity = await db.Cotizacion.FindAsync(created!.CotizacionId); entity!.Estado = "Enviada"; await db.SaveChangesAsync(); var update = await service.Save(created.CotizacionId, Request(1, Item(quantity: 2)), default); Assert.True(update.Conflict); Assert.Equal(50, entity.Total);
    }
    [Fact] public async Task PreservesLegacyFolioAndOtherCharges()
    {
        await using var db = Db(); await Seed(db); var service = Service(db); var (created, _, _, _) = await service.Save(null, Request(1, Item()), default); var entity = await db.Cotizacion.FindAsync(created!.CotizacionId); entity!.Folio = null; entity.OtrosCargos = 7; await db.SaveChangesAsync();
        var (updated, _, _, _) = await service.Save(created.CotizacionId, Request(1, Item()), default); Assert.Null(updated!.Folio); Assert.Equal(57, updated.Total);
    }
    [Fact] public async Task RejectsMultiplePromotionsOnOneLineWithoutSaving()
    {
        await using var db = Db(); await Seed(db);
        db.Promocion.AddRange(new Promocion { PromocionId = 1, Nombre = "2x1", TipoPromocion = "NxM", CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", Prioridad = 1, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] }, new Promocion { PromocionId = 2, Nombre = "10%", TipoPromocion = "Porcentaje", PorcentajeDescuento = 10, Prioridad = 2, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] }); await db.SaveChangesAsync();
        var result = await Service(db).Save(null, Request(1, Item(quantity: 3)), default); Assert.Contains("varias promociones", result.Error); Assert.Empty(db.Cotizacion);
    }
    [Fact] public async Task DeleteRemovesQuoteAndDetailsAndReportsMissing()
    {
        await using var db = Db(); await Seed(db); var service = Service(db);
        var (saved, _, _, _) = await service.Save(null, Request(1, Item(), Item(2)), default);
        var result = await service.Delete(saved!.CotizacionId, default);
        Assert.True(result.Deleted); Assert.Empty(db.Cotizacion); Assert.Empty(db.CotizacionDetalle);
        Assert.True((await service.Delete(saved.CotizacionId, default)).NotFound);
    }
    [Fact] public async Task DeleteRefusesLinkedOrderWithoutRemovingAnything()
    {
        await using var db = Db(); await Seed(db); var service = Service(db);
        var (saved, _, _, _) = await service.Save(null, Request(1, Item()), default);
        db.Pedido.Add(new Pedido { PedidoId = 1, CotizacionId = saved!.CotizacionId, CanalVentaId = 1, Estado = "Pendiente" }); await db.SaveChangesAsync();
        var result = await service.Delete(saved.CotizacionId, default);
        Assert.False(result.Deleted); Assert.Contains("vinculada", result.Error); Assert.Single(db.Cotizacion); Assert.Single(db.CotizacionDetalle);
    }
    [Fact] public async Task DeleteRefusesSaleDetailLinkedToQuoteLine()
    {
        await using var db = Db(); await Seed(db); var service = Service(db);
        var (saved, _, _, _) = await service.Save(null, Request(1, Item()), default);
        var detail = await db.CotizacionDetalle.SingleAsync(); db.VentaDetalle.Add(new VentaDetalle { VentaDetalleId = 1, VentaId = 1, CotizacionDetalleId = detail.CotizacionDetalleId, ProductoId = 1 }); await db.SaveChangesAsync();
        var result = await service.Delete(saved!.CotizacionId, default);
        Assert.False(result.Deleted); Assert.Single(db.Cotizacion); Assert.Single(db.CotizacionDetalle);
    }
    [Fact] public async Task SentDraftCannotBeEditedOrDeleted()
    {
        await using var db = Db(); await Seed(db); var service = Service(db);
        var (saved, _, _, _) = await service.Save(null, Request(1, Item()), default);
        var status = new QuoteStatusService(db, NullLogger<QuoteStatusService>.Instance);
        Assert.Null((await status.Transition(saved!.CotizacionId, "Enviada", null, default)).Error);
        Assert.True((await service.Save(saved.CotizacionId, Request(1, Item(quantity: 2)), default)).Conflict);
        Assert.False((await service.Delete(saved.CotizacionId, default)).Deleted);
        Assert.Equal(50, (await db.Cotizacion.FindAsync(saved.CotizacionId))!.Total);
    }
}
