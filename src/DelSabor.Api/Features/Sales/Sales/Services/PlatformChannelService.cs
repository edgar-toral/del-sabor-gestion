using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class PlatformChannelService(DelSaborDbContext db)
{
    // Temporal: el esquema no clasifica canales por tipo.
    public static bool IsPlatform(string name) => name.Trim().Equals("Rappi", StringComparison.OrdinalIgnoreCase) || name.Trim().Equals("Uber Eats", StringComparison.OrdinalIgnoreCase) || name.Trim().Equals("DiDi Food", StringComparison.OrdinalIgnoreCase);
    public async Task<List<PlatformChannel>> Options(CancellationToken ct) => (await db.CanalVenta.AsNoTracking().Where(x => x.Activo).OrderBy(x => x.Nombre).Select(x => new PlatformChannel(x.CanalVentaId, x.Nombre)).ToListAsync(ct)).Where(x => IsPlatform(x.Nombre)).ToList();
    public async Task<PlatformEstimate?> Estimate(long channelId, decimal total, CancellationToken ct)
    {
        var channel = await db.CanalVenta.AsNoTracking().SingleOrDefaultAsync(x => x.CanalVentaId == channelId && x.Activo, ct);
        return channel is not null && IsPlatform(channel.Nombre) ? PlatformEstimate.Calculate(total, channel.ComisionPorcentaje) : null;
    }
}
