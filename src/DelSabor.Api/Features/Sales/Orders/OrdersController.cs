using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Orders;

[ApiController, Route("api/ventas/pedidos")]
public sealed class OrdersController(OrderFromQuoteService service, OrderQueryService query, DirectOrderService direct, OrderStatusService statuses) : ControllerBase
{
    [HttpGet] public Task<OrderPage> List([FromQuery] OrderFilters filters, CancellationToken ct) => query.List(filters, ct);
    [HttpGet("opciones")] public Task<OrderOptions> Options(CancellationToken ct) => query.Options(ct);
    [HttpPost] public async Task<ActionResult<OrderSummary>> Create(CreateDirectOrderRequest request, [FromHeader(Name = "Idempotency-Key")] Guid key, CancellationToken ct)
    {
        if (key == Guid.Empty) { ModelState.AddModelError("Idempotency-Key", "Indica una clave de solicitud válida."); return ValidationProblem(ModelState); }
        var (order, error) = await direct.Create(request, key, ct);
        if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); }
        return CreatedAtAction(nameof(Get), new { id = order!.PedidoId }, order);
    }
    [HttpGet("{id:long}")] public async Task<ActionResult<OrderDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } order ? Ok(order) : NotFound();
    [HttpPatch("{id:long}/estado")] public async Task<ActionResult<OrderStatusResult>> Status(long id, OrderStatusRequest request, CancellationToken ct)
    {
        var (previous, current, error, notFound) = await statuses.Transition(id, request.Estado, ct);
        if (notFound) return NotFound();
        if (error is not null) return Conflict(new ProblemDetails { Status = 409, Title = error });
        return Ok(new OrderStatusResult(id, previous!, current!));
    }
}
