using DelSabor.Api.Features.Sales.Cart.Dtos;
using DelSabor.Api.Features.Sales.Cart.Services;
using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Cart;

[ApiController, Route("api/ventas/carrito")]
public sealed class CommercialCartController(CommercialCartService service) : ControllerBase
{
    [HttpGet("opciones")] public Task<CartOptions> Options(CancellationToken ct) => service.Options(ct);
    [HttpPost("calcular")] public Task<CartResponse> Calculate(CartRequest request, CancellationToken ct) => service.Calculate(request, ct);
}
