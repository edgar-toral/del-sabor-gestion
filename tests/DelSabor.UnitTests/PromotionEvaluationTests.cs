using DelSabor.Api.Features.Sales.Promotions.Dtos;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class PromotionEvaluationTests
{
    private static readonly DateOnly Monday = new(2026, 1, 5);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static Promocion Promo(string type = "NxM", int id = 1) => new() { PromocionId = id, Nombre = $"Promo {id}", TipoPromocion = type, Activa = true, Prioridad = 10, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", PromocionDiaSemana = [new() { DiaSemana = 1 }], PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }] };
    private static async Task<PromotionEvaluationResponse> Run(DelSaborDbContext db, decimal[] prices, int[]? quantities = null, long? channel = null, DateOnly? date = null)
    {
        for (var i = 0; i < prices.Length; i++) db.Producto.Add(new Producto { ProductoId = i + 1, Nombre = $"Producto {i}", Activo = true, CategoriaProductoId = 1 });
        await db.SaveChangesAsync();
        var request = new PromotionEvaluationRequest { CanalVentaId = channel, Fecha = date ?? Monday, Items = prices.Select((p, i) => new PromotionEvaluationItem { ProductoId = i + 1, Cantidad = quantities?[i] ?? 1, PrecioUnitario = p }).ToList() };
        return (await new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance).Evaluate(request, default))!;
    }
    [Theory]
    [InlineData(new double[] { 45, 35 }, 35, 45)]
    [InlineData(new double[] { 45, 35, 32, 30 }, 65, 77)]
    [InlineData(new double[] { 45, 35, 30 }, 35, 75)]
    public async Task GroupsDescendingAndDiscountsCheapest(double[] values, int discount, int total)
    {
        await using var db = Db(); db.Promocion.Add(Promo()); var result = await Run(db, values.Select(Convert.ToDecimal).ToArray());
        Assert.Equal(discount, result.DescuentoPromocion); Assert.Equal(total, result.Total); Assert.Equal(0, result.Items[0].DescuentoPromocion); Assert.Equal(35, result.Items[1].DescuentoPromocion);
    }
    [Fact] public async Task QuantityAndSameProductAreGroupedCorrectly()
    {
        await using var db = Db(); var p = Promo(); p.AgrupacionNxM = "MismoProducto"; db.Promocion.Add(p);
        var r = await Run(db, [40, 20], [3, 2]); Assert.Equal(60, r.DescuentoPromocion); Assert.Equal(100, r.Total);
    }
    [Theory]
    [InlineData("Porcentaje", 100, 10, 90)]
    [InlineData("MontoFijo", 100, 30, 70)]
    [InlineData("MontoFijo", 20, 20, 0)]
    [InlineData("PrecioFijo", 450, 51, 399)]
    [InlineData("PrecioFijo", 350, 0, 350)]
    public async Task SimpleBenefitsNeverGoNegative(string type, int price, int discount, int total)
    {
        await using var db = Db(); var p = Promo(type); p.PorcentajeDescuento = 10; p.MontoDescuento = 30; p.PrecioFijo = 399; db.Promocion.Add(p);
        var r = await Run(db, [price]); Assert.Equal(discount, r.DescuentoPromocion); Assert.Equal(total, r.Total);
    }
    [Fact] public async Task PriorityConsumesPaidAndFreeUnitsAndTieUsesHigherId()
    {
        await using var db = Db(); var p = Promo(); var other = Promo("Porcentaje", 2); other.PorcentajeDescuento = 10; db.Promocion.AddRange(p, other);
        var r = await Run(db, [100, 50]); Assert.Equal(15, r.DescuentoPromocion); Assert.Single(r.PromocionesAplicadas); Assert.Equal(2, r.PromocionesAplicadas[0].PromocionId);
    }
    [Fact] public async Task NxMDoesNotStackOnPaidUnit()
    {
        await using var db = Db(); var p = Promo(); var other = Promo("Porcentaje", 2); other.Prioridad = 20; other.PorcentajeDescuento = 10; db.Promocion.AddRange(p, other);
        var r = await Run(db, [45, 35, 30]); Assert.Equal(38, r.DescuentoPromocion); Assert.Equal(3, r.Items[2].DescuentoPromocion);
    }
    [Fact] public async Task FixedNxMBenefitsCheapestAndNeverRaisesPrice()
    {
        await using var db = Db(); var p = Promo(); p.ReglaBeneficio = "PrecioFijo"; p.PrecioFijo = 10; db.Promocion.Add(p);
        var r = await Run(db, [50, 35]); Assert.Equal(25, r.DescuentoPromocion); Assert.Equal(60, r.Total);
    }
    [Fact] public async Task SamePriceRequiresEqualPrices()
    {
        await using var db = Db(); var p = Promo(); p.ReglaBeneficio = "MismoPrecio"; db.Promocion.Add(p);
        var r = await Run(db, [50, 35, 35]); Assert.Equal(35, r.DescuentoPromocion); Assert.Equal(85, r.Total);
    }
    [Fact] public async Task ThreeForTwoDiscountsCheapest()
    {
        await using var db = Db(); var p = Promo(); p.CantidadLleva = 3; p.CantidadPaga = 2; db.Promocion.Add(p);
        var r = await Run(db, [45, 35, 30]); Assert.Equal(30, r.DescuentoPromocion); Assert.Equal(80, r.Total);
    }
    [Fact] public async Task ScopeMatchesProductOrCategoryButNotUnrelatedProduct()
    {
        await using var db = Db(); var p = Promo("Porcentaje"); p.PorcentajeDescuento = 10; p.PromocionProducto.Add(new() { ProductoId = 2 }); db.Promocion.Add(p);
        db.Producto.AddRange(new Producto { ProductoId = 1, Nombre = "Categoría", Activo = true, CategoriaProductoId = 1 }, new Producto { ProductoId = 2, Nombre = "Directo", Activo = true, CategoriaProductoId = 2 }, new Producto { ProductoId = 3, Nombre = "Otro", Activo = true, CategoriaProductoId = 2 }); await db.SaveChangesAsync();
        var req = new PromotionEvaluationRequest { Fecha = Monday, Items = [new() { ProductoId = 1, Cantidad = 1, PrecioUnitario = 100 }, new() { ProductoId = 2, Cantidad = 1, PrecioUnitario = 100 }, new() { ProductoId = 3, Cantidad = 1, PrecioUnitario = 100 }] };
        var r = (await new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance).Evaluate(req, default))!;
        Assert.Equal(10, r.Items[0].DescuentoPromocion); Assert.Equal(10, r.Items[1].DescuentoPromocion); Assert.Equal(0, r.Items[2].DescuentoPromocion);
    }
    [Fact] public async Task InactivePromotionDoesNotApply()
    {
        await using var db = Db(); var p = Promo(); p.Activa = false; db.Promocion.Add(p); Assert.Equal(0, (await Run(db, [45, 35])).DescuentoPromocion);
    }
    [Fact] public async Task ChannelDaysAndEmptyDaysAreRespected()
    {
        await using var db = Db(); var p = Promo(); p.PromocionCanal.Add(new() { CanalVentaId = 2 }); db.Promocion.Add(p);
        var r = await Run(db, [45, 35], channel: 1); Assert.Equal(0, r.DescuentoPromocion);
        var service = new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance); var req = new PromotionEvaluationRequest { CanalVentaId = 2, Fecha = Monday.AddDays(2), Items = [new() { ProductoId = 1, Cantidad = 2, PrecioUnitario = 45 }] };
        Assert.Equal(0, (await service.Evaluate(req, default))!.DescuentoPromocion);
        req = new() { CanalVentaId = 2, Fecha = Monday, Items = req.Items }; Assert.Equal(45, (await service.Evaluate(req, default))!.DescuentoPromocion);
        db.PromocionDiaSemana.RemoveRange(db.PromocionDiaSemana); await db.SaveChangesAsync(); Assert.Equal(0, (await service.Evaluate(req, default))!.DescuentoPromocion);
    }
    [Theory]
    [InlineData(-1)] [InlineData(1)]
    public async Task OutsideValidityDoesNotApply(int direction)
    {
        await using var db = Db(); var p = Promo(); if (direction < 0) p.FechaFin = new(2026, 1, 4); else p.FechaInicio = new(2026, 1, 6); db.Promocion.Add(p);
        Assert.Equal(0, (await Run(db, [45, 35])).DescuentoPromocion);
    }
}
