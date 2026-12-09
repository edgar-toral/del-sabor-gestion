using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Pricing.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class PriceResolutionTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static PrecioProducto Rule(long id, string type, decimal price, int priority = 100) => new() { PrecioProductoId = id, ProductoId = 1, TipoPrecio = type, Precio = price, Prioridad = priority, Activo = true, FechaInicio = new DateTime(2026, 1, 1), FechaCreacion = new DateTime(2026, 1, 1) };
    private static async Task<PriceResolutionDiagnostic> Resolve(DelSaborDbContext db, decimal quantity = 1, long? client = null, long? channel = null, bool debug = false, DateOnly? date = null) => await new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance).Resolve(new PriceResolutionRequest { ProductoId = 1, Cantidad = quantity, ClienteId = client, CanalVentaId = channel, Fecha = date ?? Day }, debug, default);
    private static async Task Seed(DelSaborDbContext db, params PrecioProducto[] rules) { db.PrecioProducto.AddRange(rules); await db.SaveChangesAsync(); }

    [Fact] public async Task A_BaseFallbackAndZeroPriceAreValid()
    {
        await using var db = Db(); await Seed(db, Rule(1, "Base", 35)); var result = (await Resolve(db)).Resultado; Assert.True(result.PrecioEncontrado); Assert.Equal(35m, result.Precio);
        db.PrecioProducto.Single().Precio = 0; await db.SaveChangesAsync(); result = (await Resolve(db)).Resultado; Assert.True(result.PrecioEncontrado); Assert.Equal(0m, result.Precio);
    }
    [Fact] public async Task B_ChannelMatchesOrFallsBack()
    {
        await using var db = Db(); var channel = Rule(2, "Canal", 50, 60); channel.CanalVentaId = 3; await Seed(db, Rule(1, "Base", 35), channel);
        Assert.Equal(50m, (await Resolve(db, channel: 3)).Resultado.Precio); Assert.Equal(35m, (await Resolve(db, channel: 4)).Resultado.Precio);
    }
    [Theory] [InlineData(50, 35)] [InlineData(100, 30)] [InlineData(150, 30)] public async Task C_VolumeBounds(int quantity, int expected)
    {
        await using var db = Db(); var volume = Rule(2, "Volumen", 30, 40); volume.CantidadMinima = 100; await Seed(db, Rule(1, "Base", 35), volume); Assert.Equal(expected, (await Resolve(db, quantity)).Resultado.Precio);
    }
    [Fact] public async Task D_CustomerMatchesOrFallsBack()
    {
        await using var db = Db(); var client = Rule(2, "Cliente", 28, 20); client.ClienteId = 7; await Seed(db, Rule(1, "Base", 35), client);
        Assert.Equal(28m, (await Resolve(db, client: 7)).Resultado.Precio); Assert.Equal(35m, (await Resolve(db, client: 8)).Resultado.Precio);
    }
    [Fact] public async Task E_LowerPriorityBeatsChannel()
    {
        await using var db = Db(); var channel = Rule(2, "Canal", 50, 60); channel.CanalVentaId = 3; var volume = Rule(3, "Volumen", 30, 40); volume.CantidadMinima = 100; await Seed(db, Rule(1, "Base", 35), channel, volume);
        var result = (await Resolve(db, 120, channel: 3)).Resultado; Assert.Equal(30m, result.Precio); Assert.Equal(40, result.Prioridad);
    }
    [Fact] public async Task F_G_H_ExpiredFutureInactiveAreNotEligibleAndDebugExplains()
    {
        await using var db = Db(); var expired = Rule(2, "Especial", 10, 1); expired.FechaFin = new DateTime(2026, 6, 14); var future = Rule(3, "Especial", 11, 1); future.FechaInicio = new DateTime(2026, 6, 16); var inactive = Rule(4, "Especial", 12, 1); inactive.Activo = false;
        await Seed(db, Rule(1, "Base", 35), expired, future, inactive); var debug = await Resolve(db, debug: true); Assert.Equal(35m, debug.Resultado.Precio); Assert.Equal(3, debug.Reglas.Count(x => !x.Elegible));
    }
    [Fact] public async Task I_NoPriceReturnsNullNotZero()
    {
        await using var db = Db(); var result = (await Resolve(db)).Resultado; Assert.False(result.PrecioEncontrado); Assert.Null(result.Precio); Assert.Null(result.PrecioReglaId);
    }
    [Fact] public async Task CombinedConditionsAllApplyAndMaximumIsInclusive()
    {
        await using var db = Db(); var combo = Rule(2, "Cliente", 24, 1); combo.ClienteId = 7; combo.CanalVentaId = 3; combo.CantidadMinima = 100; combo.CantidadMaxima = 200; await Seed(db, Rule(1, "Base", 35), combo);
        Assert.Equal(24m, (await Resolve(db, 200, 7, 3)).Resultado.Precio); Assert.Equal(35m, (await Resolve(db, 201, 7, 3)).Resultado.Precio); Assert.Equal(35m, (await Resolve(db, 100, 7, 4)).Resultado.Precio); Assert.Equal(35m, (await Resolve(db, 100, 8, 3)).Resultado.Precio);
    }
    [Fact] public async Task TiesUseSpecificityThenHighestId()
    {
        await using var db = Db(); var channel = Rule(5, "Canal", 50, 10); channel.CanalVentaId = 3; var volume1 = Rule(2, "Volumen", 30, 10); volume1.CantidadMinima = 1; var volume2 = Rule(3, "Volumen", 29, 10); volume2.CantidadMinima = 1; await Seed(db, Rule(1, "Base", 35, 10), channel, volume1, volume2);
        var result = (await Resolve(db, channel: 3)).Resultado; Assert.Equal(3, result.PrecioReglaId); Assert.Equal(29m, result.Precio);
    }
    [Fact] public async Task SpecialDoesNotAutomaticallyWinAndClientWinsPriorityTie()
    {
        await using var db = Db(); var special = Rule(1, "Especial", 5, 80); var client = Rule(2, "Cliente", 28, 40); client.ClienteId = 7; var volume = Rule(3, "Volumen", 30, 40); volume.CantidadMinima = 1; await Seed(db, special, client, volume);
        Assert.Equal(28m, (await Resolve(db, client: 7)).Resultado.Precio); Assert.Equal(30m, (await Resolve(db)).Resultado.Precio);
    }
    [Fact] public async Task InclusiveEndDateAndInvalidRules()
    {
        await using var db = Db(); var current = Rule(1, "Base", 35); current.FechaFin = Day.ToDateTime(TimeOnly.MinValue); var broken = Rule(2, "Cliente", 1, 1); await Seed(db, current, broken);
        var debug = await Resolve(db, debug: true); Assert.Equal(35m, debug.Resultado.Precio); Assert.Contains(debug.Reglas, x => x.PrecioReglaId == 2 && !x.Elegible); Assert.False((await Resolve(db, date: Day.AddDays(1))).Resultado.PrecioEncontrado);
    }
    [Fact] public void RejectsMissingProductAndNonpositiveQuantity()
    {
        var request = new PriceResolutionRequest { ProductoId = 0, Cantidad = 0 }; Assert.False(Validator.TryValidateObject(request, new ValidationContext(request), new List<ValidationResult>(), true));
    }
}
