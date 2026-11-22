using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Catalogs;

[ApiController]
[Route("api/catalogos/unidades-medida")]
public sealed class UnidadesMedidaController(CatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<UnidadMedidaDto>> List([FromQuery] string? search, [FromQuery] bool? active, CancellationToken ct) => service.ListUnidadesAsync(search, active, ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<UnidadMedidaDto>> Get(long id, CancellationToken ct) => (await service.GetUnidadAsync(id, ct)) is { } item ? Ok(item) : NotFound();
    [HttpPost] public async Task<ActionResult<UnidadMedidaDto>> Create(UnidadMedidaRequest request, CancellationToken ct) { var item = await service.SaveUnidadAsync(null, request, ct); return CreatedAtAction(nameof(Get), new { id = item.UnidadMedidaId }, item); }
    [HttpPut("{id:long}")] public Task<UnidadMedidaDto> Update(long id, UnidadMedidaRequest request, CancellationToken ct) => service.SaveUnidadAsync(id, request, ct);
    [HttpPatch("{id:long}/toggle-active")] public async Task<IActionResult> Toggle(long id, CancellationToken ct) { await service.ToggleUnidadAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/catalogos/categorias-insumo")]
public sealed class CategoriasInsumoController(CatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<CategoriaInsumoDto>> List([FromQuery] string? search, [FromQuery] bool? active, CancellationToken ct) => service.ListCategoriasAsync(search, active, ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<CategoriaInsumoDto>> Get(long id, CancellationToken ct) => (await service.GetCategoriaAsync(id, ct)) is { } item ? Ok(item) : NotFound();
    [HttpPost] public async Task<ActionResult<CategoriaInsumoDto>> Create(CategoriaInsumoRequest request, CancellationToken ct) { var item = await service.SaveCategoriaAsync(null, request, ct); return CreatedAtAction(nameof(Get), new { id = item.CategoriaInsumoId }, item); }
    [HttpPut("{id:long}")] public Task<CategoriaInsumoDto> Update(long id, CategoriaInsumoRequest request, CancellationToken ct) => service.SaveCategoriaAsync(id, request, ct);
    [HttpPatch("{id:long}/toggle-active")] public async Task<IActionResult> Toggle(long id, CancellationToken ct) { await service.ToggleCategoriaAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/erp/proveedores")]
public sealed class ProveedoresController(CatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<ProveedorDto>> List([FromQuery] string? search, [FromQuery] bool? active, CancellationToken ct) => service.ListProveedoresAsync(search, active, ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<ProveedorDto>> Get(long id, CancellationToken ct) => (await service.GetProveedorAsync(id, ct)) is { } item ? Ok(item) : NotFound();
    [HttpGet("{id:long}/insumos")] public Task<List<ProveedorInsumoDto>> Supplies(long id, CancellationToken ct) => service.ListProveedorInsumosAsync(id, null, ct);
    [HttpPost] public async Task<ActionResult<ProveedorDto>> Create(ProveedorRequest request, CancellationToken ct) { var item = await service.SaveProveedorAsync(null, request, ct); return CreatedAtAction(nameof(Get), new { id = item.ProveedorId }, item); }
    [HttpPut("{id:long}")] public Task<ProveedorDto> Update(long id, ProveedorRequest request, CancellationToken ct) => service.SaveProveedorAsync(id, request, ct);
    [HttpPatch("{id:long}/toggle-active")] public async Task<IActionResult> Toggle(long id, CancellationToken ct) { await service.ToggleProveedorAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/erp/insumos")]
public sealed class InsumosController(CatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<InsumoDto>> List([FromQuery] string? search, [FromQuery] long? categoriaInsumoId, [FromQuery] bool? active, [FromQuery] bool? controlaCaducidad, CancellationToken ct) => service.ListInsumosAsync(search, categoriaInsumoId, active, controlaCaducidad, ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<InsumoDto>> Get(long id, CancellationToken ct) => (await service.GetInsumoAsync(id, ct)) is { } item ? Ok(item) : NotFound();
    [HttpGet("{id:long}/proveedores")] public Task<List<ProveedorInsumoDto>> Providers(long id, CancellationToken ct) => service.ListProveedorInsumosAsync(null, id, ct);
    [HttpPost] public async Task<ActionResult<InsumoDto>> Create(InsumoRequest request, CancellationToken ct) { var item = await service.SaveInsumoAsync(null, request, ct); return CreatedAtAction(nameof(Get), new { id = item.InsumoId }, item); }
    [HttpPut("{id:long}")] public Task<InsumoDto> Update(long id, InsumoRequest request, CancellationToken ct) => service.SaveInsumoAsync(id, request, ct);
    [HttpPatch("{id:long}/toggle-active")] public async Task<IActionResult> Toggle(long id, CancellationToken ct) { await service.ToggleInsumoAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/erp/proveedor-insumos")]
public sealed class ProveedorInsumosController(CatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<ProveedorInsumoDto>> List([FromQuery] long? proveedorId, [FromQuery] long? insumoId, CancellationToken ct) => service.ListProveedorInsumosAsync(proveedorId, insumoId, ct);
    [HttpPost] public async Task<ActionResult<ProveedorInsumoDto>> Create(ProveedorInsumoRequest request, CancellationToken ct) { var item = await service.SaveProveedorInsumoAsync(null, request, ct); return CreatedAtAction(nameof(List), item); }
    [HttpPut("{id:long}")] public Task<ProveedorInsumoDto> Update(long id, ProveedorInsumoRequest request, CancellationToken ct) => service.SaveProveedorInsumoAsync(id, request, ct);
    [HttpPatch("{id:long}/toggle-active")] public async Task<IActionResult> Toggle(long id, CancellationToken ct) { await service.ToggleProveedorInsumoAsync(id, ct); return NoContent(); }
}
