using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Api.Features.Sales.Sales.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Sales;

[ApiController, Route("api/ventas/ventas")]
public sealed class SalesController(OrderToSaleService service, SaleQueryService query, DirectSaleService direct, SalePaymentService payments, SaleStatusService statuses, PlatformChannelService platforms) : ControllerBase
{
    [HttpGet] public Task<SalePage> List([FromQuery] SaleFilters filters, CancellationToken ct) => query.List(filters, ct);
    [HttpGet("plataformas")] public Task<List<PlatformChannel>> Platforms(CancellationToken ct) => platforms.Options(ct);
    [HttpGet("plataformas/{id:long}/estimacion")] public async Task<ActionResult<PlatformEstimate>> Estimate(long id, [FromQuery] decimal total, CancellationToken ct) => total < 0 || total > 1000000000000m ? BadRequest() : await platforms.Estimate(id, total, ct) is { } estimate ? Ok(estimate) : NotFound();
    [HttpPost] public async Task<ActionResult<SaleCreated>> Create(CreateDirectSaleRequest request, CancellationToken ct)
    {
        var (sale, error) = await direct.Create(request, ct);
        if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); }
        return CreatedAtAction(nameof(Get), new { id = sale!.VentaId }, sale);
    }
    [HttpGet("{id:long}")] public async Task<ActionResult<SaleDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } sale ? Ok(sale) : NotFound();
    [HttpPatch("{id:long}/estado")] public async Task<ActionResult<SaleStatusResult>> Status(long id, SaleStatusRequest request, CancellationToken ct)
    {
        var (previous, current, error, notFound) = await statuses.Transition(id, request.Estado, ct);
        if (notFound) return NotFound();
        if (error is not null) return Conflict(new ProblemDetails { Status = 409, Title = error });
        return Ok(new SaleStatusResult(id, previous!, current!));
    }
    [HttpPost("{id:long}/pagos")] public async Task<ActionResult<SalePaymentResult>> CreatePayment(long id, CreateSalePaymentRequest request, CancellationToken ct)
    {
        var (result, error, notFound) = await payments.Create(id, request, null, ct);
        if (notFound) return NotFound();
        if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); }
        return CreatedAtAction(nameof(Get), new { id }, result);
    }
}
