using Microsoft.AspNetCore.Mvc;

namespace DelSabor.Api.Features.Sales.Dashboard;

[ApiController, Route("api/ventas/dashboard")]
public sealed class SalesDashboardController(SalesDashboardService service) : ControllerBase
{
    [HttpGet] public Task<SalesDashboard> Get([FromQuery] DashboardFilters filters, CancellationToken ct) => service.Get(filters, ct);
}
