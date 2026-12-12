using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DelSabor.Api.Features.Sales.Channels.Services;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Api.Features.ProductCatalog;
using DelSabor.Api.Features.Sales.Promotions.Services;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Quotes.Services;
using DelSabor.Api.Features.Sales.Orders.Services;
using DelSabor.Api.Features.Sales.Folios;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Api.Features.Sales.Dashboard;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DelSaborDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'DelSaborDatabase' is not configured. Configure it with user secrets or application configuration.");

builder.Services.AddControllers();
builder.Services.AddDbContext<DelSaborDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<SalesChannelService>();
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<PriceResolutionService>();
builder.Services.AddScoped<ProductCatalogService>();
builder.Services.AddScoped<PromotionService>();
builder.Services.AddScoped<PromotionEvaluationService>();
builder.Services.AddScoped<CommercialCartService>();
builder.Services.AddScoped<QuoteQueryService>();
builder.Services.AddScoped<QuoteStatusService>();
builder.Services.AddScoped<QuoteSaveService>();
builder.Services.AddScoped<OrderFromQuoteService>();
builder.Services.AddScoped<OrderQueryService>();
builder.Services.AddScoped<DirectOrderService>();
builder.Services.AddScoped<OrderStatusService>();
builder.Services.AddScoped<OrderPaymentService>();
builder.Services.AddScoped<OrderToSaleService>();
builder.Services.AddScoped<SaleQueryService>();
builder.Services.AddScoped<DirectSaleService>();
builder.Services.AddScoped<SalePaymentService>();
builder.Services.AddScoped<SaleStatusService>();
builder.Services.AddScoped<QuoteToSaleService>();
builder.Services.AddScoped<PlatformChannelService>();
builder.Services.AddScoped<SalesDashboardService>();
builder.Services.AddScoped<IFolioService, FolioService>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, title) = error switch
    {
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
    };
    await Results.Problem(statusCode: status, title: title, detail: error?.Message).ExecuteAsync(context);
}));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
