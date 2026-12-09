using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Channels.Dtos;
using DelSabor.Api.Features.Sales.Channels.Services;
using DelSabor.Api.Features.Sales.Channels;
using DelSabor.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class SalesChannelServiceTests
{
    private static DelSaborDbContext CreateDb() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task CreateControllerReturnsCreatedWithActiveChannel()
    {
        await using var db = CreateDb();
        var controller = new SalesChannelsController(new SalesChannelService(db));
        var response = await controller.Create(new CreateSalesChannelRequest { Nombre = "Rappi", ComisionPorcentaje = 30m }, default);
        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var item = Assert.IsType<SalesChannelDetail>(created.Value);
        Assert.Equal(201, created.StatusCode);
        Assert.True(item.Activo);
        Assert.Equal(30m, item.ComisionPorcentaje);
    }

    [Fact]
    public async Task CreatesTrimsAndRejectsDuplicateName()
    {
        await using var db = CreateDb();
        var service = new SalesChannelService(db);
        var (item, conflict) = await service.Save(null, new CreateSalesChannelRequest { Nombre = "  Mostrador  ", Descripcion = "  Local  ", ComisionPorcentaje = 12.3456m }, default);
        Assert.False(conflict);
        Assert.NotNull(item);
        Assert.Equal("Mostrador", item.Nombre);
        Assert.Equal("Local", item.Descripcion);
        Assert.True(item.Activo);
        var duplicate = await service.Save(null, new CreateSalesChannelRequest { Nombre = "mOsTrAdOr" }, default);
        Assert.True(duplicate.Conflict);
        Assert.Single(await service.List(default));
    }

    [Fact]
    public async Task UpdatesAndChangesStatusWithoutDeleting()
    {
        await using var db = CreateDb();
        var service = new SalesChannelService(db);
        var (item, _) = await service.Save(null, new CreateSalesChannelRequest { Nombre = "Canal" }, default);
        var id = item!.CanalVentaId;
        var updated = await service.Save(id, new UpdateSalesChannelRequest { Nombre = "Canal nuevo", Descripcion = "  Entrega  ", ComisionPorcentaje = 30m }, default);
        Assert.Equal("Canal nuevo", updated.Item!.Nombre);
        Assert.Equal(id, updated.Item.CanalVentaId);
        Assert.Equal(item.FechaCreacion, updated.Item.FechaCreacion);
        Assert.Equal("Entrega", updated.Item.Descripcion);
        Assert.Equal(30m, updated.Item.ComisionPorcentaje);
        Assert.NotNull(updated.Item.FechaModificacion);
        Assert.True(await service.SetActive(id, false, default));
        Assert.False((await service.Get(id, default))!.Activo);
        Assert.Empty(await service.List(default, true));
        Assert.Single(await service.List(default, false));
        Assert.True((await service.Save(null, new CreateSalesChannelRequest { Nombre = "CANAL NUEVO" }, default)).Conflict);
        Assert.True(await service.SetActive(id, true, default));
        Assert.True((await service.Get(id, default))!.Activo);
        Assert.False(await service.SetActive(-1, false, default));
        Assert.Null((await service.Save(-1, new CreateSalesChannelRequest { Nombre = "X" }, default)).Item);
    }

    [Fact]
    public async Task EditingRejectsAnotherChannelsNameButAllowsOwnName()
    {
        await using var db = CreateDb();
        var service = new SalesChannelService(db);
        var (first, _) = await service.Save(null, new CreateSalesChannelRequest { Nombre = "Rappi" }, default);
        var (second, _) = await service.Save(null, new CreateSalesChannelRequest { Nombre = "Local" }, default);
        Assert.False((await service.Save(first!.CanalVentaId, new UpdateSalesChannelRequest { Nombre = "RAPPI" }, default)).Conflict);
        Assert.True((await service.Save(second!.CanalVentaId, new UpdateSalesChannelRequest { Nombre = "rappi" }, default)).Conflict);
        Assert.Equal("Local", (await service.Get(second.CanalVentaId, default))!.Nombre);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0d)]
    [InlineData(100d)]
    public void AcceptsOptionalAndBoundaryCommissions(double? commission)
    {
        var request = new CreateSalesChannelRequest { Nombre = "Canal", ComisionPorcentaje = commission.HasValue ? (decimal)commission.Value : null };
        Assert.True(Validator.TryValidateObject(request, new ValidationContext(request), new List<ValidationResult>(), true));
    }

    [Fact]
    public async Task ListCombinesSearchAndActiveFiltersAndSortsByName()
    {
        await using var db = CreateDb();
        var service = new SalesChannelService(db);
        var (first, _) = await service.Save(null, new CreateSalesChannelRequest { Nombre = "Rappi Eventos" }, default);
        await service.Save(null, new CreateSalesChannelRequest { Nombre = "Rappi" }, default);
        await service.Save(null, new CreateSalesChannelRequest { Nombre = "Local" }, default);
        await service.SetActive(first!.CanalVentaId, false, default);
        var all = await service.List(default, search: "  rApPi  ");
        Assert.Equal(new[] { "Rappi", "Rappi Eventos" }, all.Select(x => x.Nombre));
        Assert.Single(await service.List(default, true, "rappi"));
        Assert.Single(await service.List(default, false, "rappi"));
        Assert.Equal(3, (await service.List(default, search: "  ")).Count);
    }

    [Fact]
    public void RejectsNameLongerThanDatabaseLimit()
    {
        var request = new CreateSalesChannelRequest { Nombre = new string('a', 101) };
        Assert.False(Validator.TryValidateObject(request, new ValidationContext(request), new List<ValidationResult>(), true));
    }

    [Theory]
    [InlineData("", 10)]
    [InlineData("   ", 10)]
    [InlineData("Canal", -1)]
    [InlineData("Canal", 101)]
    [InlineData("Canal", 0.12345)]
    public void RejectsInvalidRequest(string name, double commission)
    {
        var request = new CreateSalesChannelRequest { Nombre = name, ComisionPorcentaje = (decimal)commission };
        Assert.False(Validator.TryValidateObject(request, new ValidationContext(request), new List<ValidationResult>(), true));
    }
}

