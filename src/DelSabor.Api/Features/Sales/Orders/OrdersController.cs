using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using Microsoft.AspNetCore.Mvc;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Api.Features.Sales.Sales.Dtos;

namespace DelSabor.Api.Features.Sales.Orders;

[ApiController, Route("api/ventas/pedidos")]
public sealed class OrdersController(OrderFromQuoteService service, OrderQueryService query, DirectOrderService direct, OrderStatusService statuses, OrderPaymentService payments, OrderToSaleService sales) : ControllerBase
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
    [HttpGet("{id:long}")] public async Task<ActionResult<OrderDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } order ? Ok(order with { ResumenPago = await payments.Summary(id, order.Total, ct), Venta = await sales.Existing(id, ct) }) : NotFound();
    [HttpPost("{id:long}/crear-venta")] public async Task<ActionResult<SaleCreated>> CreateSale(long id, CancellationToken ct)
    {
        var (created, existing, error, notFound) = await sales.Create(id, ct);
        if (notFound) return NotFound();
        if (error is not null) { var problem = new ProblemDetails { Status = 409, Title = error }; if (existing is not null) { problem.Extensions["ventaId"] = existing.VentaId; problem.Extensions["folio"] = existing.Folio; } return Conflict(problem); }
        return Created($"/api/ventas/ventas/{created!.VentaId}", created);
    }
    [HttpGet("medios-pago")] public Task<List<PaymentMethodOption>> PaymentMethods(CancellationToken ct) => payments.Methods(ct);
    [HttpGet("{id:long}/pagos")] public async Task<ActionResult<List<OrderPaymentItem>>> Payments(long id, CancellationToken ct) => await payments.List(id, ct) is { } items ? Ok(items) : NotFound();
    [HttpPost("{id:long}/pagos")] public async Task<ActionResult<OrderPaymentResult>> CreatePayment(long id, CreateOrderPaymentRequest request, CancellationToken ct)
    {
        var (result, error, notFound) = await payments.Create(id, request, null, ct);
        if (notFound) return NotFound();
        if (error is not null) { ModelState.AddModelError("", error); return ValidationProblem(ModelState); }
        return CreatedAtAction(nameof(Payments), new { id }, result);
    }
    [HttpPatch("{id:long}/estado")] public async Task<ActionResult<OrderStatusResult>> Status(long id, OrderStatusRequest request, CancellationToken ct)
    {
        var (previous, current, error, notFound) = await statuses.Transition(id, request.Estado, ct);
        if (notFound) return NotFound();
        if (error is not null) return Conflict(new ProblemDetails { Status = 409, Title = error });
        return Ok(new OrderStatusResult(id, previous!, current!));
    }
}
