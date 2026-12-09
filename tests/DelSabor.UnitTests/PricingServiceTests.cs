using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Pricing.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class PricingServiceTests
{
    private static DelSaborDbContext CreateDb() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static bool Valid(PriceRequest request) => Validator.TryValidateObject(request, new ValidationContext(request), new List<ValidationResult>(), true);
    private static PriceRequest Base(long product = 1) => new() { ProductoId = product, TipoPrecio = "Base", Precio = 35, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 100 };
    private static async Task Seed(DelSaborDbContext db) { db.Producto.Add(new Producto { ProductoId = 1, Nombre = "Brownie", Activo = true }); db.Producto.Add(new Producto { ProductoId = 2, Nombre = "Inactivo", Activo = false }); db.Cliente.Add(new Cliente { ClienteId = 1, Nombre = "Buffet", TipoCliente = "Empresa", Activo = true }); await db.SaveChangesAsync(); }

    [Fact] public async Task BaseCanBeCreatedAndDeactivatedWithoutDeletion()
    {
        await using var db = CreateDb(); await Seed(db); var service = new PricingService(db);
        var request = Base(); Assert.True(Valid(request)); var (result, error) = await service.Save(null, request, default);
        Assert.Null(error); Assert.NotNull(result); Assert.Equal(35, result.Precio.Precio); Assert.True(result.Precio.Activo);
        Assert.True(await service.SetActive(result.Precio.PrecioProductoId, false, default)); Assert.False((await service.Get(result.Precio.PrecioProductoId, default))!.Activo); Assert.Equal(1, await db.PrecioProducto.CountAsync());
    }
    [Fact] public async Task ClientRequiresReferenceAndActiveProductForCreation()
    {
        await using var db = CreateDb(); await Seed(db); var service = new PricingService(db);
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Cliente", Precio = 28, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        var client = new PriceRequest { ProductoId = 1, TipoPrecio = "Cliente", ClienteId = 1, Precio = 28, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 };
        Assert.True(Valid(client)); Assert.NotNull((await service.Save(null, client, default)).Result);
        Assert.NotNull((await service.Save(null, Base(2), default)).Error);
    }
    [Fact] public void RejectsInvalidConditionalAndValueRules()
    {
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Canal", Precio = 10, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Volumen", CantidadMinima = 100, CantidadMaxima = 50, Precio = 10, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Base", Precio = 10, FechaInicio = new DateOnly(2026, 2, 1), FechaFin = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Base", Precio = -1, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Especial", Precio = 1, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
    }
    [Fact] public async Task OverlappingVolumeWarnsButSaves()
    {
        await using var db = CreateDb(); await Seed(db); var service = new PricingService(db);
        PriceRequest Volume(decimal min, decimal max) => new() { ProductoId = 1, TipoPrecio = "Volumen", Precio = 30, CantidadMinima = min, CantidadMaxima = max, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 100 };
        var first = await service.Save(null, Volume(100, 299), default); var second = await service.Save(null, Volume(200, 400), default);
        Assert.False(first.Result!.PosibleSolapamiento); Assert.True(second.Result!.PosibleSolapamiento); Assert.Equal(2, await db.PrecioProducto.CountAsync());
    }
    [Fact] public async Task StatusAndCurrentFiltersUseInclusiveBusinessDates()
    {
        await using var db = CreateDb(); await Seed(db); var service = new PricingService(db); var today = PricingService.Today();
        PriceRequest Request(DateOnly start, DateOnly? end = null) => new() { ProductoId = 1, TipoPrecio = "Base", Precio = 35, FechaInicio = start, FechaFin = end, Prioridad = 100 };
        var current = await service.Save(null, Request(today, today), default);
        var future = await service.Save(null, Request(today.AddDays(1)), default);
        var expired = await service.Save(null, Request(today.AddDays(-2), today.AddDays(-1)), default);
        Assert.Equal("Vigente", (await service.Get(current.Result!.Precio.PrecioProductoId, default))!.Estado);
        Assert.Equal("Programado", (await service.Get(future.Result!.Precio.PrecioProductoId, default))!.Estado);
        Assert.Equal("Vencido", (await service.Get(expired.Result!.Precio.PrecioProductoId, default))!.Estado);
        Assert.Single(await service.List(null, null, null, null, null, true, null, default));
        await service.SetActive(current.Result.Precio.PrecioProductoId, false, default);
        Assert.Equal("Inactivo", (await service.Get(current.Result.Precio.PrecioProductoId, default))!.Estado);
    }
    [Fact] public async Task CombinedConditionsCanBeSavedEditedAndResolved()
    {
        await using var db = CreateDb(); await Seed(db);
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 3, Nombre = "Rappi", Activo = true }); await db.SaveChangesAsync();
        var service = new PricingService(db); var day = new DateOnly(2026, 6, 15);
        PriceRequest Combined(decimal price) => new() { ProductoId = 1, TipoPrecio = "Cliente", ClienteId = 1, CanalVentaId = 3, CantidadMinima = 100, CantidadMaxima = 200, Precio = price, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 20 };
        Assert.True(Valid(Combined(24))); var created = await service.Save(null, Combined(24), default); Assert.NotNull(created.Result);
        var updated = await service.Save(created.Result.Precio.PrecioProductoId, Combined(25), default);
        Assert.Equal(1, updated.Result!.Precio.ClienteId); Assert.Equal(3, updated.Result.Precio.CanalVentaId); Assert.Equal(100m, updated.Result.Precio.CantidadMinima); Assert.Equal(200m, updated.Result.Precio.CantidadMaxima);
        var resolver = new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance);
        var matching = await resolver.Resolve(new PriceResolutionRequest { ProductoId = 1, ClienteId = 1, CanalVentaId = 3, Cantidad = 100, Fecha = day }, false, default);
        var notMatching = await resolver.Resolve(new PriceResolutionRequest { ProductoId = 1, ClienteId = 1, CanalVentaId = 3, Cantidad = 99, Fecha = day }, false, default);
        Assert.Equal(25m, matching.Resultado.Precio); Assert.False(notMatching.Resultado.PrecioEncontrado);
    }
    [Fact] public void CombinedConditionsKeepBaseAndQuantityValidation()
    {
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Base", ClienteId = 1, Precio = 10, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        Assert.False(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Cliente", ClienteId = 1, CantidadMaxima = 50, Precio = 10, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
        Assert.True(Valid(new PriceRequest { ProductoId = 1, TipoPrecio = "Canal", ClienteId = 1, CanalVentaId = 3, CantidadMinima = 100, Precio = 10, FechaInicio = new DateOnly(2026, 1, 1), Prioridad = 1 }));
    }
}
