using DelSabor.Api.Features.Sales.Promotions.Dtos;
using DelSabor.Api.Features.Sales.Promotions.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Promotions;

[ApiController, Route("api/ventas/promociones")]
public sealed class PromotionsController(PromotionService service, PromotionEvaluationService evaluator) : ControllerBase
{
    [HttpGet] public Task<List<PromotionDto>> List([FromQuery] string? search, [FromQuery] string? tipo, [FromQuery] string? estado, [FromQuery] long? canalId, [FromQuery] long? categoriaId, CancellationToken ct) => service.List(search, tipo, estado, canalId, categoriaId, ct);
    [HttpGet("opciones")] public Task<PromotionOptions> Options(CancellationToken ct) => service.Options(ct);
    [HttpPost("evaluar")] public async Task<ActionResult<PromotionEvaluationResponse>> Evaluate(PromotionEvaluationRequest request, CancellationToken ct)
    {
        var result = await evaluator.Evaluate(request, ct);
        if (result is not null) return Ok(result);
        ModelState.AddModelError(nameof(request.Items), "Selecciona productos existentes y activos.");
        return ValidationProblem(ModelState);
    }
    [HttpGet("{id:long}")] public async Task<ActionResult<PromotionDto>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } x ? Ok(x) : NotFound();
    [HttpPost] public Task<ActionResult<PromotionDto>> Create(PromotionRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPut("{id:long}")] public Task<ActionResult<PromotionDto>> Update(long id, PromotionRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpPatch("{id:long}/estado")] public async Task<IActionResult> Status(long id, PromotionStatusRequest request, CancellationToken ct) => await service.SetActive(id, request.Activa!.Value, ct) ? NoContent() : NotFound();
    private async Task<ActionResult<PromotionDto>> Save(long? id, PromotionRequest request, CancellationToken ct) { var (item, error) = await service.Save(id, request, ct); if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); } if (item is null) return NotFound(); return id.HasValue ? Ok(item) : CreatedAtAction(nameof(Get), new { id = item.PromocionId }, item); }
}
