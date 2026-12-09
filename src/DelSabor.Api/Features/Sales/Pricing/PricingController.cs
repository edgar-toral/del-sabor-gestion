using DelSabor.Api.Features.Sales.Pricing.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Pricing;

[ApiController, Route("api/ventas/precios")]
public sealed class PricingController(PricingService service, PriceResolutionService resolver, IHostEnvironment environment) : ControllerBase
{
    [HttpGet] public Task<List<PriceDto>> List([FromQuery] long? productoId, [FromQuery] string? tipo, [FromQuery] long? clienteId, [FromQuery] long? canalId, [FromQuery] bool? active, [FromQuery] bool vigente, [FromQuery] string? search, CancellationToken ct) => service.List(productoId, tipo, clienteId, canalId, active, vigente, search, ct);
    [HttpGet("opciones")] public Task<PriceLookups> Lookups(CancellationToken ct) => service.Lookups(ct);
    [HttpPost("resolver")] public async Task<PriceResolutionResponse> Resolve(PriceResolutionRequest request, CancellationToken ct) => (await resolver.Resolve(request, false, ct)).Resultado;
    [HttpPost("resolver/diagnostico")] public async Task<ActionResult<PriceResolutionDiagnostic>> Diagnose(PriceResolutionRequest request, CancellationToken ct) => environment.IsDevelopment() ? Ok(await resolver.Resolve(request, true, ct)) : NotFound();
    [HttpGet("{id:long}")] public async Task<ActionResult<PriceDto>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } x ? Ok(x) : NotFound();
    [HttpPost] public Task<ActionResult<PriceSaveResult>> Create(PriceRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPut("{id:long}")] public Task<ActionResult<PriceSaveResult>> Update(long id, PriceRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpPatch("{id:long}/estado")] public async Task<IActionResult> Status(long id, PriceStatusRequest request, CancellationToken ct) => await service.SetActive(id, request.Activo!.Value, ct) ? NoContent() : NotFound();
    private async Task<ActionResult<PriceSaveResult>> Save(long? id, PriceRequest request, CancellationToken ct) { var (result, error) = await service.Save(id, request, ct); if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); } if (result is null) return NotFound(); return id.HasValue ? Ok(result) : CreatedAtAction(nameof(Get), new { id = result.Precio.PrecioProductoId }, result); }
}
