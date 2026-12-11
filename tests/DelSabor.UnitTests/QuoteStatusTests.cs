using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DelSabor.UnitTests;

public sealed class QuoteStatusTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static QuoteStatusService Service(DelSaborDbContext db) => new(db, NullLogger<QuoteStatusService>.Instance);
    private static async Task Seed(DelSaborDbContext db, string state = "Borrador", DateTime? end = null)
    {
        var today = PricingService.Today().ToDateTime(TimeOnly.MinValue);
        db.CanalVenta.Add(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true });
        db.Cotizacion.Add(new Cotizacion { CotizacionId = 1, Estado = state, CanalVentaId = 1, FechaCotizacion = today.AddDays(-2), VigenciaHasta = end, Subtotal = 100, Total = 100, CotizacionDetalle = [new CotizacionDetalle { CotizacionDetalleId = 1, ProductoId = 1, Cantidad = 1, PrecioReferencia = 100, PrecioUnitario = 100, ImporteBruto = 100, TotalLinea = 100, Orden = 1 }] }); await db.SaveChangesAsync();
    }
    [Theory]
    [InlineData("Borrador", "Enviada")] [InlineData("Borrador", "Cancelada")]
    [InlineData("Enviada", "Aceptada")] [InlineData("Enviada", "Rechazada")] [InlineData("Enviada", "Cancelada")]
    public async Task AllowedTransitionsPersist(string from, string to)
    {
        await using var db = Db(); await Seed(db, from); var result = await Service(db).Transition(1, to, null, default);
        Assert.Null(result.Error); Assert.Equal(from, result.Previous); Assert.Equal(to, result.Current); Assert.Equal(to, (await db.Cotizacion.FindAsync(1L))!.Estado); Assert.Equal(100, (await db.CotizacionDetalle.SingleAsync()).PrecioUnitario);
    }
    [Theory]
    [InlineData("Aceptada", "Enviada")] [InlineData("Rechazada", "Aceptada")] [InlineData("Cancelada", "Borrador")] [InlineData("Expirada", "Enviada")] [InlineData("Borrador", "Aceptada")]
    public async Task InvalidTransitionsAreRejected(string from, string to)
    {
        await using var db = Db(); await Seed(db, from); var result = await Service(db).Transition(1, to, null, default); Assert.NotNull(result.Error); Assert.Equal(from, (await db.Cotizacion.FindAsync(1L))!.Estado);
    }
    [Theory] [InlineData("Borrador")] [InlineData("Enviada")]
    public async Task OverdueOpenQuotesExpireAndCannotTransition(string state)
    {
        await using var db = Db(); await Seed(db, state, PricingService.Today().AddDays(-1).ToDateTime(TimeOnly.MinValue)); var result = await Service(db).Transition(1, state == "Borrador" ? "Enviada" : "Aceptada", null, default); Assert.NotNull(result.Error); Assert.Equal("Expirada", (await db.Cotizacion.FindAsync(1L))!.Estado);
    }
    [Fact] public async Task AcceptedAndNoExpiryAreNotExpired()
    {
        await using var db = Db(); await Seed(db, "Aceptada", PricingService.Today().AddDays(-1).ToDateTime(TimeOnly.MinValue)); await Service(db).ExpireOpen(null, default); Assert.Equal("Aceptada", (await db.Cotizacion.FindAsync(1L))!.Estado);
        var q = await db.Cotizacion.FindAsync(1L); q!.Estado = "Enviada"; q.VigenciaHasta = null; await db.SaveChangesAsync(); await Service(db).ExpireOpen(1, default); Assert.Equal("Enviada", q.Estado);
    }
    [Fact] public async Task InvalidSnapshotCannotBeSent()
    {
        await using var db = Db(); await Seed(db); var q = await db.Cotizacion.FindAsync(1L); q!.Total = 1; await db.SaveChangesAsync(); var r = await Service(db).Transition(1, "Enviada", null, default); Assert.NotNull(r.Error); Assert.Equal("Borrador", q.Estado);
    }
    [Fact] public async Task RejectionReasonAppendsWithoutOverwritingObservations()
    {
        await using var db = Db(); await Seed(db, "Enviada"); var q = await db.Cotizacion.FindAsync(1L); q!.Observaciones = "Nota previa"; await db.SaveChangesAsync(); var r = await Service(db).Transition(1, "Rechazada", "No disponible", default); Assert.Null(r.Error); Assert.Equal("Nota previa\nMotivo de rechazo: No disponible", q.Observaciones);
    }
    [Fact] public async Task ExpirationOnDetailAndListIsConsistent()
    {
        await using var db = Db(); await Seed(db, "Enviada", PricingService.Today().AddDays(-1).ToDateTime(TimeOnly.MinValue)); var status = Service(db); var queries = new QuoteQueryService(db, status); var detail = await queries.Get(1, default); Assert.Equal("Expirada", detail!.Cotizacion.Estado); var list = await queries.List(new() { Estado = "Expirada" }, default); Assert.Single(list.Items);
    }
}
