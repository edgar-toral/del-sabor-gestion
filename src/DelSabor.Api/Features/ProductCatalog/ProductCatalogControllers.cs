using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.ProductCatalog;

[ApiController, Route("api/catalogos/categorias-producto")]
public sealed class ProductCategoriesController(ProductCatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<ProductCategoryDto>> List([FromQuery] string? search, [FromQuery] bool? active, CancellationToken ct) => service.Categories(search, active, ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<ProductCategoryDto>> Get(long id, CancellationToken ct) => await service.Category(id, ct) is { } x ? Ok(x) : NotFound();
    [HttpPost] public Task<ActionResult<ProductCategoryDto>> Create(ProductCategoryRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPut("{id:long}")] public Task<ActionResult<ProductCategoryDto>> Update(long id, ProductCategoryRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpPatch("{id:long}/estado")] public async Task<IActionResult> Status(long id, CatalogStatusRequest request, CancellationToken ct) => await service.SetCategoryActive(id, request.Activo!.Value, ct) ? NoContent() : NotFound();
    private async Task<ActionResult<ProductCategoryDto>> Save(long? id, ProductCategoryRequest request, CancellationToken ct)
    {
        try { var (item, conflict) = await service.SaveCategory(id, request, ct); if (conflict) return Problem(statusCode: 409, title: "Nombre duplicado", detail: "Ya existe una categoría con ese nombre."); if (item is null) return NotFound(); return id.HasValue ? Ok(item) : CreatedAtAction(nameof(Get), new { id = item.CategoriaProductoId }, item); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) { return Problem(statusCode: 409, title: "Nombre duplicado", detail: "Ya existe una categoría con ese nombre."); }
    }
}

[ApiController, Route("api/erp/productos")]
public sealed class ProductsController(ProductCatalogService service) : ControllerBase
{
    [HttpGet] public Task<List<ProductDto>> List([FromQuery] string? search, [FromQuery] long? categoryId, [FromQuery] bool? active, CancellationToken ct) => service.Products(search, categoryId, active, ct);
    [HttpGet("{id:long}")] public async Task<ActionResult<ProductDto>> Get(long id, CancellationToken ct) => await service.Product(id, ct) is { } x ? Ok(x) : NotFound();
    [HttpPost] public Task<ActionResult<ProductDto>> Create(ProductRequest request, CancellationToken ct) => Save(null, request, ct);
    [HttpPut("{id:long}")] public Task<ActionResult<ProductDto>> Update(long id, ProductRequest request, CancellationToken ct) => Save(id, request, ct);
    [HttpPatch("{id:long}/estado")] public async Task<IActionResult> Status(long id, CatalogStatusRequest request, CancellationToken ct) => await service.SetProductActive(id, request.Activo!.Value, ct) ? NoContent() : NotFound();
    private async Task<ActionResult<ProductDto>> Save(long? id, ProductRequest request, CancellationToken ct) { var (item, error) = await service.SaveProduct(id, request, ct); if (error is not null) { ModelState.AddModelError(nameof(request.CategoriaProductoId), error); return ValidationProblem(ModelState); } if (item is null) return NotFound(); return id.HasValue ? Ok(item) : CreatedAtAction(nameof(Get), new { id = item.ProductoId }, item); }
}
