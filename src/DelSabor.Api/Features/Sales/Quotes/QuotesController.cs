using DelSabor.Api.Features.Sales.Quotes.Dtos;
using DelSabor.Api.Features.Sales.Quotes.Services;
using Microsoft.AspNetCore.Mvc;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Api.Features.Sales.Sales.Dtos;

namespace DelSabor.Api.Features.Sales.Quotes;

[ApiController, Route("api/ventas/cotizaciones")]
public sealed class QuotesController(QuoteQueryService service, QuoteSaveService writer, QuoteStatusService statuses, OrderFromQuoteService orders, QuoteToSaleService sales) : ControllerBase
{
    [HttpGet] public Task<QuotePage> List([FromQuery] QuoteFilters filters, CancellationToken ct) => service.List(filters, ct);
    [HttpGet("opciones")] public Task<QuoteOptions> Options(CancellationToken ct) => service.Options(ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<QuoteDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } quote ? Ok(quote) : NotFound();
    [HttpPost] public Task<ActionResult<QuoteSaved>> Create(QuoteSaveRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPost("{id:long}/crear-pedido")] public async Task<ActionResult<OrderSummary>> CreateOrder(long id, CreateOrderRequest request, CancellationToken ct)
    {
        var (created, existing, error, notFound) = await orders.Create(id, request, ct);
        if (notFound) return NotFound();
        if (error is not null) { var problem = new ProblemDetails { Status = 409, Title = error }; if (existing is not null) problem.Extensions["pedido"] = existing; return Conflict(problem); }
        return CreatedAtAction("Get", "Orders", new { id = created!.PedidoId }, created);
    }
    [HttpPost("{id:long}/crear-venta")] public async Task<ActionResult<SaleCreated>> CreateSale(long id, CancellationToken ct)
    {
        var (created, existing, order, error, notFound) = await sales.Create(id, ct);
        if (notFound) return NotFound();
        if (error is not null) { var problem = new ProblemDetails { Status = 409, Title = error }; if (existing is not null) problem.Extensions["venta"] = existing; if (order is not null) problem.Extensions["pedido"] = order; return Conflict(problem); }
        return CreatedAtAction("Get", "Sales", new { id = created!.VentaId }, created);
    }
    [HttpPut("{id:long}")] public Task<ActionResult<QuoteSaved>> Update(long id, QuoteSaveRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpPatch("{id:long}/estado")] public async Task<ActionResult<QuoteStatusResult>> Status(long id, QuoteStatusRequest request, CancellationToken ct)
    {
        var (previous, current, error, notFound) = await statuses.Transition(id, request.Estado, request.Motivo, ct);
        if (notFound) return NotFound();
        if (error is not null) return Conflict(new ProblemDetails { Status = 409, Title = error });
        return Ok(new QuoteStatusResult(id, previous!, current!));
    }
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
