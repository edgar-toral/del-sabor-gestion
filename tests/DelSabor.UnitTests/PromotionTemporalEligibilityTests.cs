using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Infrastructure.Persistence.Entities;

namespace DelSabor.UnitTests;

public sealed class PromotionTemporalEligibilityTests
{
    private static Promocion Promotion(params byte[] days) => new() { Activa = true, FechaInicio = new DateTime(2026, 12, 1), FechaFin = new DateTime(2026, 12, 31), PromocionDiaSemana = days.Select(day => new PromocionDiaSemana { DiaSemana = day }).ToList() };
    [Fact] public void EmptyDaysRejectMondayAndSunday() { var p = Promotion(); Assert.False(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 7))); Assert.False(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 13))); }
    [Fact] public void SevenDaysPermitMondayAndSunday() { var p = Promotion(1, 2, 3, 4, 5, 6, 7); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 7))); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 13))); }
    [Fact] public void MondayTuesdayRejectWednesday() { var p = Promotion(1, 2); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 7))); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 8))); Assert.False(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 9))); }
    [Fact] public void FridaySaturdaySundayUseDatabaseConvention() { var p = Promotion(5, 6, 7); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 11))); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 12))); Assert.True(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 13))); Assert.False(PromotionTemporalEligibility.IsApplicableOnDate(Promotion(1), new DateOnly(2026, 12, 13))); }
    [Fact] public void InactiveOrOutsideDatesNeverApply() { var p = Promotion(1); Assert.False(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2027, 1, 4))); p.Activa = false; Assert.False(PromotionTemporalEligibility.IsApplicableOnDate(p, new DateOnly(2026, 12, 7))); }
}
