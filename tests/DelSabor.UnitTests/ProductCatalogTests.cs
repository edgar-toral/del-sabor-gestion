using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.ProductCatalog;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class ProductCatalogTests
{
    private static DelSaborDbContext CreateDb() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static bool Valid(object request) => Validator.TryValidateObject(request, new ValidationContext(request), new List<ValidationResult>(), true);
    [Fact] public async Task CategoryCreateDuplicateAndDeactivate()
    {
        await using var db = CreateDb(); var service = new ProductCatalogService(db);
        var (category, conflict) = await service.SaveCategory(null, new ProductCategoryRequest { Nombre = "  Pastel individual  " }, default);
        Assert.NotNull(category); Assert.False(conflict); Assert.True(category.Activa); Assert.Equal("Pastel individual", category.Nombre);
        Assert.True((await service.SaveCategory(null, new ProductCategoryRequest { Nombre = "PASTEL INDIVIDUAL" }, default)).Conflict);
        Assert.True(await service.SetCategoryActive(category.CategoriaProductoId, false, default)); Assert.False((await service.Category(category.CategoriaProductoId, default))!.Activa); Assert.Equal(1, await db.CategoriaProducto.CountAsync());
    }
    [Fact] public async Task ProductCreateDeactivateAndFilter()
    {
        await using var db = CreateDb(); var service = new ProductCatalogService(db);
        var (first, _) = await service.SaveCategory(null, new ProductCategoryRequest { Nombre = "Postre" }, default);
        var (second, _) = await service.SaveCategory(null, new ProductCategoryRequest { Nombre = "Pastel" }, default);
        var request = new ProductRequest { Nombre = "Brownie", CategoriaProductoId = first!.CategoriaProductoId, TipoProducto = "Postre" };
        Assert.True(Valid(request)); var (product, error) = await service.SaveProduct(null, request, default); Assert.Null(error); Assert.NotNull(product); Assert.True(product.Activo);
        await service.SaveProduct(null, new ProductRequest { Nombre = "Pastel", CategoriaProductoId = second!.CategoriaProductoId, TipoProducto = "Estandar" }, default);
        Assert.Single(await service.Products("brown", first.CategoriaProductoId, true, default)); Assert.Empty(await service.Products("brown", second.CategoriaProductoId, null, default));
        Assert.True(await service.SetProductActive(product.ProductoId, false, default)); Assert.False((await service.Product(product.ProductoId, default))!.Activo); Assert.Equal(2, await db.Producto.CountAsync());
        await service.SetCategoryActive(first.CategoriaProductoId, false, default); Assert.NotNull((await service.SaveProduct(null, request, default)).Error);
    }
    [Fact] public void RejectsMissingNamesCategoryAndInvalidType()
    {
        Assert.False(Valid(new ProductCategoryRequest { Nombre = " " }));
        Assert.False(Valid(new ProductRequest { Nombre = "", CategoriaProductoId = 1, TipoProducto = "Estandar" }));
        Assert.False(Valid(new ProductRequest { Nombre = "Brownie", CategoriaProductoId = 0, TipoProducto = "Postre" }));
        Assert.False(Valid(new ProductRequest { Nombre = "Brownie", CategoriaProductoId = 1, TipoProducto = "Invalido" }));
        Assert.True(Valid(new ProductRequest { Nombre = "Brownie", CategoriaProductoId = 1, TipoProducto = "Complemento" }));
    }
}
