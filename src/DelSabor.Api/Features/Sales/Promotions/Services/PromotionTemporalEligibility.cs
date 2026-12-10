using DelSabor.Infrastructure.Persistence.Entities;

namespace DelSabor.Api.Features.Sales.Promotions.Services;

public static class PromotionTemporalEligibility
{
    // La colección PromocionDiaSemana debe estar cargada antes de evaluar.
    public static bool IsApplicableOnDate(Promocion promotion, DateOnly businessDate)
    {
        var weekday = businessDate.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)businessDate.DayOfWeek;
        return promotion.Activa && DateOnly.FromDateTime(promotion.FechaInicio) <= businessDate && DateOnly.FromDateTime(promotion.FechaFin) >= businessDate &&
            promotion.PromocionDiaSemana.Any(x => x.DiaSemana == weekday);
    }
}
