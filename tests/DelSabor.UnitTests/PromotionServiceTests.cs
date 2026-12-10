using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Promotions.Dtos;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class PromotionServiceTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static bool Valid(PromotionRequest r) => Validator.TryValidateObject(r, new ValidationContext(r), new List<ValidationResult>(), true);
    private static PromotionRequest Request(string type = "Porcentaje", decimal? percent = 10, decimal? amount = null, decimal? price = null, int? take = null, int? pay = null, DateOnly? end = null, List<long>? products = null, List<long>? categories = null, List<long>? channels = null, List<int>? days = null) => new() { Nombre = "Promoción", TipoPromocion = type, PorcentajeDescuento = percent, MontoDescuento = amount, PrecioFijo = price, CantidadLleva = take, CantidadPaga = pay, ReglaBeneficio = type == "NxM" ? "MenorPrecio" : null, AgrupacionNxM = type == "NxM" ? "ProductosElegibles" : null, FechaInicio = new DateOnly(2026, 1, 1), FechaFin = end ?? new DateOnly(2026, 12, 31), Prioridad = 100, ProductoIds = products ?? [], CategoriaIds = categories ?? [1], CanalIds = channels ?? [], DiasSemana = days ?? [] };
    private static async Task Seed(DelSaborDbContext db) { db.CategoriaProducto.AddRange(new CategoriaProducto { CategoriaProductoId = 1, Nombre = "Individual", Activa = true }, new CategoriaProducto { CategoriaProductoId = 2, Nombre = "Inactiva", Activa = false }); db.Producto.AddRange(new Producto { ProductoId = 1, CategoriaProductoId = 1, Nombre = "Brownie", Activo = true }, new Producto { ProductoId = 2, CategoriaProductoId = 1, Nombre = "Inactivo", Activo = false }); db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }); await db.SaveChangesAsync(); }

    [Fact] public async Task ValidPercentCreatesAndCategoryAloneIsEnough()
    {
        await using var db = Db(); await Seed(db); var r = Request(); Assert.True(Valid(r)); var (item, error) = await new PromotionService(db).Save(null, r, default);
        Assert.Null(error); Assert.NotNull(item); Assert.True(item.Activa); Assert.Single(item.Categorias); Assert.Empty(item.Productos); Assert.Empty(item.Canales);
    }
    [Fact] public void RequiredValidationCases()
    {
        Assert.False(Valid(Request(percent: 150)));
        Assert.False(Valid(Request("MontoFijo", percent: null)));
        Assert.False(Valid(Request("PrecioFijo", percent: null)));
        Assert.True(Valid(Request("NxM", percent: null, take: 2, pay: 1)));
        Assert.True(Valid(Request("NxM", percent: null, take: 3, pay: 2)));
        Assert.True(Valid(Request("PrecioFijo", percent: null, price: 0)));
        Assert.False(Valid(Request("NxM", percent: null, take: 2, pay: 2)));
        Assert.False(Valid(Request(end: new DateOnly(2025, 12, 31))));
        Assert.False(Valid(Request(products: [], categories: [])));
        Assert.False(Valid(Request("MontoFijo", percent: 10, amount: 50)));
    }
    [Fact] public async Task InactiveNewReferencesAreRejected()
    {
        await using var db = Db(); await Seed(db); var service = new PromotionService(db);
        Assert.NotNull((await service.Save(null, Request(products: [2], categories: []), default)).Error);
        Assert.NotNull((await service.Save(null, Request(categories: [2]), default)).Error);
    }
    [Fact] public async Task EditPreservesExistingInactiveScopesAndReplacesOnlyChanges()
    {
        await using var db = Db(); await Seed(db); var service = new PromotionService(db);
        var (created, _) = await service.Save(null, Request(products: [1], categories: [1], channels: [1]), default); Assert.NotNull(created);
        var product = await db.Producto.FindAsync(1L); product!.Activo = false; await db.SaveChangesAsync();
        var (edited, error) = await service.Save(created.PromocionId, Request(products: [1], categories: [], channels: [1]), default);
        Assert.Null(error); Assert.NotNull(edited); Assert.Single(edited.Productos); Assert.Empty(edited.Categorias); Assert.Single(edited.Canales); Assert.False(edited.Productos[0].Activo);
        Assert.True(await service.SetActive(created.PromocionId, false, default)); Assert.False((await service.Get(created.PromocionId, default))!.Activa); Assert.Equal(1, await db.Promocion.CountAsync());
    }
    [Fact] public async Task ChannelFilterIncludesGlobalAndSpecificButNotOtherChannels()
    {
        await using var db = Db(); await Seed(db); db.CanalVenta.Add(new CanalVenta { CanalVentaId = 2, Nombre = "Red", Activo = true }); await db.SaveChangesAsync(); var service = new PromotionService(db);
        await service.Save(null, Request(), default); await service.Save(null, Request(channels: [1]), default); await service.Save(null, Request(channels: [2]), default);
        Assert.Equal(2, (await service.List(null, null, null, 1, null, default)).Count);
    }
    [Fact] public async Task DaysAreReplacedThenClearedAndAllSevenPersisted()
    {
        await using var db = Db(); await Seed(db); var service = new PromotionService(db);
        var (created, _) = await service.Save(null, Request(days: [1, 2]), default); Assert.Equal(new[] { 1, 2 }, created!.DiasSemana);
        var (changed, _) = await service.Save(created.PromocionId, Request(days: [5, 6]), default); Assert.Equal(new[] { 5, 6 }, changed!.DiasSemana);
        Assert.Equal(new[] { 5, 6 }, (await service.Get(created.PromocionId, default))!.DiasSemana);
        var (cleared, _) = await service.Save(created.PromocionId, Request(days: []), default); Assert.Empty(cleared!.DiasSemana); Assert.Empty(await db.PromocionDiaSemana.ToListAsync());
        var (all, _) = await service.Save(created.PromocionId, Request(days: [1, 2, 3, 4, 5, 6, 7]), default); Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, all!.DiasSemana); Assert.Equal(7, await db.PromocionDiaSemana.CountAsync());
    }
    [Fact] public void RejectsInvalidAndDuplicateDays()
    {
        Assert.False(Valid(Request(days: [0, 8]))); Assert.False(Valid(Request(days: [1, 1, 2]))); Assert.True(Valid(Request(days: [1, 2])));
    }
}
