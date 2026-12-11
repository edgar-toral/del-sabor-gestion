using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class QuoteQueryTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db)
    {
        var today = PricingService.Today().ToDateTime(TimeOnly.MinValue);
        db.Cliente.AddRange(new Cliente { ClienteId = 1, Nombre = "María López", TipoCliente = "Particular", Activo = true }, new Cliente { ClienteId = 2, Nombre = "Pedro", TipoCliente = "Particular", Activo = false });
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "Red", Activo = false });
        db.Cotizacion.AddRange(
            new Cotizacion { CotizacionId = 1, Folio = "COT-001", ClienteId = 1, CanalVentaId = 1, Estado = "Enviada", FechaCotizacion = today.AddDays(-2), VigenciaHasta = today.AddDays(-1).AddHours(23), FechaEvento = today.AddDays(10), TipoEvento = "Boda", Subtotal = 100, DescuentoPromocion = 10, DescuentoManual = 5, OtrosCargos = 3, Total = 88, Observaciones = "Histórico" },
            new Cotizacion { CotizacionId = 2, Folio = "COT-002", ClienteId = 2, CanalVentaId = 2, Estado = "Borrador", FechaCotizacion = today.AddDays(-1), VigenciaHasta = today, FechaEvento = today.AddDays(20), TipoEvento = "Cumpleaños", Total = 200 },
            new Cotizacion { CotizacionId = 3, Folio = null, ClienteId = null, CanalVentaId = 1, Estado = "Aceptada", FechaCotizacion = today, VigenciaHasta = null, Total = 300 },
            new Cotizacion { CotizacionId = 4, Folio = "COT-004", ClienteId = 1, CanalVentaId = 1, Estado = "Enviada", FechaCotizacion = today, VigenciaHasta = today.AddDays(1), Total = 400 });
        await db.SaveChangesAsync();
    }
    [Fact] public async Task ListOrdersDescendingAndPaginatesDeterministically()
    {
        await using var db = Db(); await Seed(db); var s = new QuoteQueryService(db);
        var first = await s.List(new() { PageSize = 2 }, default); var second = await s.List(new() { Page = 2, PageSize = 2 }, default);
        Assert.Equal(4, first.TotalItems); Assert.Equal(new long[] { 4, 3 }, first.Items.Select(x => x.CotizacionId)); Assert.Equal(new long[] { 2, 1 }, second.Items.Select(x => x.CotizacionId)); Assert.Null(first.Items[1].Folio); Assert.Null(first.Items[1].Cliente);
    }
    [Fact] public async Task SearchesFolioClientAndEvent()
    {
        await using var db = Db(); await Seed(db); var s = new QuoteQueryService(db);
        Assert.Equal(2, (await s.List(new() { Search = "COT-002" }, default)).Items.Single().CotizacionId);
        Assert.Equal(2, (await s.List(new() { Search = "María" }, default)).TotalItems);
        Assert.Equal(1, (await s.List(new() { Search = "Boda" }, default)).Items.Single().CotizacionId);
    }
    [Fact] public async Task FiltersStatusChannelAndCustomer()
    {
        await using var db = Db(); await Seed(db); var s = new QuoteQueryService(db);
        Assert.Equal(1, (await s.List(new() { Estado = "Enviada" }, default)).TotalItems);
        Assert.Equal(2, (await s.List(new() { CanalId = 2 }, default)).Items.Single().CotizacionId);
        Assert.Equal(2, (await s.List(new() { ClienteId = 2 }, default)).Items.Single().CotizacionId);
        var options = await s.Options(default); Assert.Contains(options.Clientes, x => x.Id == 2 && !x.Activo); Assert.Contains(options.Canales, x => x.Id == 2 && !x.Activo);
    }
    [Fact] public async Task DateRangesAreInclusiveAndIgnoreMissingEventDates()
    {
        await using var db = Db(); await Seed(db); var s = new QuoteQueryService(db); var today = PricingService.Today();
        Assert.Equal(2, (await s.List(new() { FechaDesde = today, FechaHasta = today }, default)).TotalItems);
        Assert.Equal(1, (await s.List(new() { EventoDesde = today.AddDays(10), EventoHasta = today.AddDays(10) }, default)).Items.Single().CotizacionId);
    }
    [Fact] public async Task ValidityIncludesTodayAndNullAndNeverChangesStatus()
    {
        await using var db = Db(); await Seed(db); var s = new QuoteQueryService(db);
        Assert.Equal(3, (await s.List(new() { Vigencia = "Vigente" }, default)).TotalItems);
        var expired = (await s.List(new() { Vigencia = "Vencida" }, default)).Items.Single(); Assert.True(expired.Vencida); Assert.Equal("Expirada", expired.Estado);
        Assert.Equal("Expirada", (await db.Cotizacion.FindAsync(1L))!.Estado);
    }
    [Fact] public async Task DetailReturnsHistoricalValuesAndNotFound()
    {
        await using var db = Db(); await Seed(db); var s = new QuoteQueryService(db); var detail = await s.Get(1, default);
        Assert.NotNull(detail); Assert.Equal(100, detail.Cotizacion.Subtotal); Assert.Equal(10, detail.Cotizacion.DescuentoPromocion); Assert.Equal(5, detail.Cotizacion.DescuentoManual); Assert.Equal(3, detail.Cotizacion.OtrosCargos); Assert.Equal(88, detail.Cotizacion.Total); Assert.Equal("Histórico", detail.Observaciones); Assert.Null(await s.Get(99, default));
    }
    [Fact] public void InvalidFiltersAreRejected()
    {
        var filters = new QuoteFilters { FechaDesde = new(2026, 2, 1), FechaHasta = new(2026, 1, 1), PageSize = 101, Estado = "Otro" };
        Assert.False(Validator.TryValidateObject(filters, new ValidationContext(filters), new List<ValidationResult>(), true));
    }
}
