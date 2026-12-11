using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Orders.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Orders;

[ApiController, Route("api/ventas/pedidos")]
public sealed class OrdersController(OrderFromQuoteService service) : ControllerBase
{
    [HttpGet("{id:long}")] public async Task<ActionResult<OrderDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } order ? Ok(order) : NotFound();
}
