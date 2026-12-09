using DelSabor.Api.Features.Sales.Channels.Dtos;
using DelSabor.Api.Features.Sales.Channels.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Channels;

[ApiController, Route("api/ventas/canales")]
public sealed class SalesChannelsController(SalesChannelService service) : ControllerBase
{
    [HttpGet] public Task<List<SalesChannelListItem>> List([FromQuery] string? search, [FromQuery] bool? active, CancellationToken ct, [FromQuery] bool? activo = null) => service.List(ct, active ?? activo, search);
    [HttpGet("{id:long}")] public async Task<ActionResult<SalesChannelDetail>> Get(long id, CancellationToken ct) => await service.Get(id, ct) is { } item ? Ok(item) : NotFound();
    [HttpPost] public Task<ActionResult<SalesChannelDetail>> Create(CreateSalesChannelRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPut("{id:long}")] public Task<ActionResult<SalesChannelDetail>> Update(long id, UpdateSalesChannelRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpPatch("{id:long}/estado")] public async Task<IActionResult> SetActive(long id, SalesChannelStatusRequest request, CancellationToken ct) => await service.SetActive(id, request.Activo!.Value, ct) ? NoContent() : NotFound();

    private async Task<ActionResult<SalesChannelDetail>> Save(long? id, SalesChannelRequest request, CancellationToken ct)
    {
        try
        {
            var (item, conflict) = await service.Save(id, request, ct);
            if (conflict) return Problem(statusCode: 409, title: "Nombre duplicado", detail: "Ya existe un canal con ese nombre.");
            if (item is null) return NotFound();
            return id is null ? CreatedAtAction(nameof(Get), new { id = item.CanalVentaId }, item) : Ok(item);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Problem(statusCode: 409, title: "Nombre duplicado", detail: "Ya existe un canal con ese nombre.");
        }
    }
}
