using DelSabor.Api.Features.Catalogs;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class CatalogServiceTests
{
    [Fact]
    public async Task CreatesUnitAndRejectsExactDuplicate()
    {
        await using var db = CreateDb();
        var service = new CatalogService(db);

        var unit = await service.SaveUnidadAsync(null, new UnidadMedidaRequest { Nombre = "Kilogramo", Abreviatura = "kg" }, CancellationToken.None);

        Assert.Equal("Kilogramo", unit.Nombre);
        await Assert.ThrowsAsync<CatalogConflictException>(() => service.SaveUnidadAsync(null, new UnidadMedidaRequest { Nombre = "Kilogramo", Abreviatura = "kgs" }, CancellationToken.None));
    }

    [Fact]
    public async Task CreatesSupplierSupplyRelationshipAfterDependenciesExist()
    {
        await using var db = CreateDb();
        var service = new CatalogService(db);
        var unit = await service.SaveUnidadAsync(null, new UnidadMedidaRequest { Nombre = "Kilogramo", Abreviatura = "kg" }, CancellationToken.None);
        var category = await service.SaveCategoriaAsync(null, new CategoriaInsumoRequest { Nombre = "Ingrediente" }, CancellationToken.None);
        var supplier = await service.SaveProveedorAsync(null, new ProveedorRequest { Nombre = "MX Cheap" }, CancellationToken.None);
        var supply = await service.SaveInsumoAsync(null, new InsumoRequest { Nombre = "Harina", CategoriaInsumoId = category.CategoriaInsumoId, UnidadBaseId = unit.UnidadMedidaId, ControlaCaducidad = true, StockMinimo = 10 }, CancellationToken.None);

        var link = await service.SaveProveedorInsumoAsync(null, new ProveedorInsumoRequest { ProveedorId = supplier.ProveedorId, InsumoId = supply.InsumoId, UnidadMedidaId = unit.UnidadMedidaId, NombrePresentacion = "Costal", ContenidoCantidad = 10, PrecioReferencia = 250 }, CancellationToken.None);

        Assert.Equal("MX Cheap", link.Proveedor);
        Assert.Equal("Harina", link.Insumo);
        Assert.Equal(10, link.ContenidoCantidad);
    }

    [Fact]
    public async Task AllowsMultiplePresentationsForSameSupplierAndSupply()
    {
        await using var db = CreateDb();
        var service = new CatalogService(db);
        var unit = await service.SaveUnidadAsync(null, new UnidadMedidaRequest { Nombre = "Pieza", Abreviatura = "pz" }, CancellationToken.None);
        var category = await service.SaveCategoriaAsync(null, new CategoriaInsumoRequest { Nombre = "Presentacion" }, CancellationToken.None);
        var supplier = await service.SaveProveedorAsync(null, new ProveedorRequest { Nombre = "Desechables Balloon" }, CancellationToken.None);
        var supply = await service.SaveInsumoAsync(null, new InsumoRequest { Nombre = "Molde redondo dorado 8.5 oz", CategoriaInsumoId = category.CategoriaInsumoId, UnidadBaseId = unit.UnidadMedidaId }, CancellationToken.None);

        await service.SaveProveedorInsumoAsync(null, new ProveedorInsumoRequest { ProveedorId = supplier.ProveedorId, InsumoId = supply.InsumoId, UnidadMedidaId = unit.UnidadMedidaId, NombrePresentacion = "Paquete 250", ContenidoCantidad = 250, PrecioReferencia = 1000 }, CancellationToken.None);
        await service.SaveProveedorInsumoAsync(null, new ProveedorInsumoRequest { ProveedorId = supplier.ProveedorId, InsumoId = supply.InsumoId, UnidadMedidaId = unit.UnidadMedidaId, NombrePresentacion = "Paquete 50", ContenidoCantidad = 50, PrecioReferencia = 230 }, CancellationToken.None);

        var links = await service.ListProveedorInsumosAsync(supplier.ProveedorId, supply.InsumoId, CancellationToken.None);
        Assert.Equal(2, links.Count);
    }

    private static DelSaborDbContext CreateDb() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
