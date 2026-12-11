namespace DelSabor.UnitTests;

public sealed class FolioServiceTests
{
    [Fact] public async Task ServiceFlowsUseSeparateConsecutiveSequencesAndYears()
    {
        var folios = new TestFolioService { Date = new DateOnly(2026, 12, 31) };
        Assert.Equal("COT-2026-0001", await folios.GenerateAsync("COT", default));
        Assert.Equal("COT-2026-0002", await folios.GenerateAsync("COT", default));
        Assert.Equal("PED-2026-0001", await folios.GenerateAsync("PED", default));
        Assert.Equal("PED-2026-0002", await folios.GenerateAsync("PED", default));
        folios.Date = new DateOnly(2027, 1, 1);
        Assert.Equal("COT-2027-0001", await folios.GenerateAsync("COT", default));
        Assert.Equal("PED-2027-0001", await folios.GenerateAsync("PED", default));
    }
    [Fact] public async Task SimulatedConcurrentReservationsRemainDistinct()
    {
        var folios = new TestFolioService { Date = new DateOnly(2026, 1, 1) };
        var results = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Task.Run(() => folios.GenerateAsync("PED", default))));
        Assert.Equal(100, results.Distinct().Count());
    }
}
