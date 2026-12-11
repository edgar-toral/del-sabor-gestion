using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Api.Features.Sales.Quotes.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Quotes;

[ApiController, Route("api/ventas/cotizaciones")]
public sealed class QuotesController(QuoteQueryService service, QuoteSaveService writer) : ControllerBase
{
    [HttpGet] public Task<QuotePage> List([FromQuery] QuoteFilters filters, CancellationToken ct) => service.List(filters, ct);
    [HttpGet("opciones")] public Task<QuoteOptions> Options(CancellationToken ct) => service.Options(ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<QuoteDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } quote ? Ok(quote) : NotFound();
    [HttpPost] public Task<ActionResult<QuoteSaved>> Create(QuoteSaveRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPut("{id:long}")] public Task<ActionResult<QuoteSaved>> Update(long id, QuoteSaveRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpDelete("{id:long}")] public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var (deleted, notFound, error) = await writer.Delete(id, ct);
        if (notFound) return NotFound();
        if (!deleted) return Conflict(new ProblemDetails { Status = 409, Title = error });
        return NoContent();
    }
    private async Task<ActionResult<QuoteSaved>> Save(long? id, QuoteSaveRequest request, CancellationToken ct)
    {
        var (saved, error, notFound, conflict) = await writer.Save(id, request, ct);
        if (notFound) return NotFound();
        if (conflict) return Conflict(new ProblemDetails { Status = 409, Title = error });
        if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); }
        return id.HasValue ? Ok(saved) : CreatedAtAction(nameof(Get), new { id = saved!.CotizacionId }, saved);
    }
}
