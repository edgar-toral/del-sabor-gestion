using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class CommercialCartTests
{
    private static readonly DateOnly Day = new(2026, 1, 5);
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static CommercialCartService Service(DelSaborDbContext db) => new(db, new PriceResolutionService(db, NullLogger<PriceResolutionService>.Instance), new PromotionEvaluationService(db, NullLogger<PromotionEvaluationService>.Instance));
    private static PrecioProducto Price(long id, long product, string type, decimal price, int priority = 100) => new() { PrecioProductoId = id, ProductoId = product, TipoPrecio = type, Precio = price, Prioridad = priority, Activo = true, FechaInicio = new(2026, 1, 1) };
    private static async Task Seed(DelSaborDbContext db, params decimal[] prices)
    {
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Rappi", Activo = true });
        db.Cliente.Add(new Cliente { ClienteId = 7, Nombre = "Cliente", TipoCliente = "Particular", Activo = true });
        for (int i = 0; i < prices.Length; i++) { db.Producto.Add(new Producto { ProductoId = i + 1, Nombre = $"Producto {i}", CategoriaProductoId = 1, Activo = true }); db.PrecioProducto.Add(Price(i + 1, i + 1, "Base", prices[i])); }
        await db.SaveChangesAsync();
    }
    private static CartRequest Request(params CartItemRequest[] items) => new() { CanalVentaId = 1, Fecha = Day, Items = items.ToList<CartItemRequest?>() };
    private static CartItemRequest Item(long id = 1, int quantity = 1, bool manual = false, decimal? price = null, string? reason = null, decimal discount = 0, string? discountReason = null) => new() { ProductoId = id, Cantidad = quantity, EsPrecioManual = manual, PrecioUnitario = price, MotivoPrecio = reason, DescuentoManual = discount, MotivoDescuento = discountReason };
    private static Promocion NxM() => new() { PromocionId = 1, Nombre = "2x1", TipoPromocion = "NxM", CantidadLleva = 2, CantidadPaga = 1, ReglaBeneficio = "MenorPrecio", AgrupacionNxM = "ProductosElegibles", Prioridad = 10, Activa = true, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), PromocionCategoriaProducto = [new() { CategoriaProductoId = 1 }], PromocionDiaSemana = [new() { DiaSemana = 1 }] };
    [Fact] public async Task BaseAndManualPriceAndReset()
    {
        await using var db = Db(); await Seed(db, 50); var service = Service(db);
        var automatic = await service.Calculate(Request(Item()), default); Assert.True(automatic.EsValido); Assert.Equal(50, automatic.Items[0].PrecioSugerido); Assert.Equal(50, automatic.Items[0].PrecioUnitario);
        var manual = await service.Calculate(Request(Item(quantity: 2, manual: true, price: 45, reason: "Cliente frecuente")), default); Assert.Equal(50, manual.Items[0].PrecioSugerido); Assert.Equal(45, manual.Items[0].PrecioUnitario); Assert.Equal(90, manual.Total);
        var reset = await service.Calculate(Request(Item(quantity: 2)), default); Assert.Equal(50, reset.Items[0].PrecioUnitario); Assert.False(reset.Items[0].EsPrecioManual);
    }
    [Fact] public async Task ContextChangesPriceAndPreservesManualPrice()
    {
        await using var db = Db(); await Seed(db, 35); var channel = Price(2, 1, "Canal", 50, 30); channel.CanalVentaId = 2; var customer = Price(3, 1, "Cliente", 25, 20); customer.ClienteId = 7; var volume = Price(4, 1, "Volumen", 30, 10); volume.CantidadMinima = 100; db.PrecioProducto.AddRange(channel, customer, volume); await db.SaveChangesAsync(); var s = Service(db);
        var byChannel = await s.Calculate(new() { CanalVentaId = 2, Fecha = Day, Items = [Item()] }, default); Assert.Equal(50, byChannel.Items[0].PrecioSugerido);
        var byCustomer = await s.Calculate(new() { CanalVentaId = 2, ClienteId = 7, Fecha = Day, Items = [Item()] }, default); Assert.Equal(25, byCustomer.Items[0].PrecioSugerido);
        var byVolume = await s.Calculate(new() { CanalVentaId = 2, ClienteId = 7, Fecha = Day, Items = [Item(quantity: 120, manual: true, price: 45, reason: "Acuerdo")] }, default); Assert.Equal(30, byVolume.Items[0].PrecioSugerido); Assert.Equal(45, byVolume.Items[0].PrecioUnitario);
    }
    [Theory] [InlineData(2, 80, 35, 45)] [InlineData(4, 142, 65, 77)]
    public async Task NxMUsesAllLinesAndRemovalRecalculates(int count, int subtotal, int discount, int total)
    {
        await using var db = Db(); await Seed(db, 45, 35, 32, 30); db.Promocion.Add(NxM()); await db.SaveChangesAsync(); var s = Service(db);
        var r = await s.Calculate(Request(Enumerable.Range(1, count).Select(x => Item(x)).ToArray()), default); Assert.True(r.EsValido); Assert.Equal(subtotal, r.Subtotal); Assert.Equal(discount, r.DescuentoPromocion); Assert.Equal(total, r.Total);
        var removed = await s.Calculate(Request(Item()), default); Assert.Equal(0, removed.DescuentoPromocion); Assert.Equal(45, removed.Total);
    }
    [Fact] public async Task ChannelChangeAffectsPromotions()
    {
        await using var db = Db(); await Seed(db, 45, 35); var p = NxM(); p.PromocionCanal.Add(new() { CanalVentaId = 2 }); db.Promocion.Add(p); await db.SaveChangesAsync(); var s = Service(db);
        Assert.Equal(0, (await s.Calculate(Request(Item(), Item(2)), default)).DescuentoPromocion);
        Assert.Equal(35, (await s.Calculate(new() { CanalVentaId = 2, Fecha = Day, Items = [Item(), Item(2)] }, default)).DescuentoPromocion);
    }
    [Fact] public async Task ManualDiscountAppliedAfterPromotionAndExcessRejected()
    {
        await using var db = Db(); await Seed(db, 100); var p = NxM(); p.TipoPromocion = "Porcentaje"; p.PorcentajeDescuento = 20; db.Promocion.Add(p); await db.SaveChangesAsync(); var s = Service(db);
        var valid = await s.Calculate(Request(Item(discount: 10, discountReason: "Acuerdo")), default); Assert.True(valid.EsValido); Assert.Equal(70, valid.Total);
        var invalid = await s.Calculate(Request(Item(discount: 90, discountReason: "Acuerdo")), default); Assert.False(invalid.EsValido); Assert.Equal(80, invalid.Total); Assert.Contains(invalid.Items[0].Errores, e => e.Contains("supera"));
    }
    [Fact] public async Task MissingPriceAndReasonsInvalidateCart()
    {
        await using var db = Db(); await Seed(db, 50); db.PrecioProducto.RemoveRange(db.PrecioProducto); await db.SaveChangesAsync(); var s = Service(db);
        var noPrice = await s.Calculate(Request(Item()), default); Assert.False(noPrice.EsValido); Assert.False(noPrice.TotalesCompletos); Assert.Null(noPrice.Items[0].PrecioUnitario);
        var missingReason = await s.Calculate(Request(Item(manual: true, price: 0)), default); Assert.False(missingReason.EsValido); Assert.Equal(0, missingReason.Items[0].PrecioUnitario);
        var manual = await s.Calculate(Request(Item(manual: true, price: 45, reason: "Acuerdo")), default); Assert.True(manual.EsValido); Assert.Null(manual.Items[0].PrecioSugerido);
        var noDiscountReason = await s.Calculate(Request(Item(manual: true, price: 45, reason: "Acuerdo", discount: 5)), default); Assert.False(noDiscountReason.EsValido);
    }
    [Fact] public async Task MissingChannelOrInvalidQuantityInvalidatesCart()
    {
        await using var db = Db(); await Seed(db, 35); var s = Service(db);
        Assert.False((await s.Calculate(new() { Fecha = Day, Items = [Item()] }, default)).EsValido);
        var invalid = await s.Calculate(Request(Item(quantity: 0)), default); Assert.False(invalid.EsValido); Assert.False(invalid.TotalesCompletos);
        Assert.False((await s.Calculate(Request(), default)).EsValido);
    }
}
