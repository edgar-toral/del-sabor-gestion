using System.Collections.Concurrent;
using DelSabor.Api.Features.Sales.Folios;
using DelSabor.Api.Features.Sales.Pricing.Services;

namespace DelSabor.UnitTests;

// Simulación para comprobar la integración de los servicios; la concurrencia y rollback reales requieren SQL Server.
internal sealed class TestFolioService : IFolioService
{
    private readonly ConcurrentDictionary<(string Type, int Year), long> counters = new();
    public DateOnly? Date { get; set; }
    public Task<string> GenerateAsync(string documentType, CancellationToken ct)
    {
        var year = (Date ?? PricingService.Today()).Year;
        var value = counters.AddOrUpdate((documentType, year), 1, (_, current) => current + 1);
        return Task.FromResult($"{documentType}-{year}-{value:D4}");
    }
}
