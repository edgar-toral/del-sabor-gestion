using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Api.Features.Sales.Quotes.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Quotes;

[ApiController, Route("api/ventas/cotizaciones")]
public sealed class QuotesController(QuoteQueryService service) : ControllerBase
{
    [HttpGet] public Task<QuotePage> List([FromQuery] QuoteFilters filters, CancellationToken ct) => service.List(filters, ct);
    [HttpGet("opciones")] public Task<QuoteOptions> Options(CancellationToken ct) => service.Options(ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<QuoteDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } quote ? Ok(quote) : NotFound();
}
