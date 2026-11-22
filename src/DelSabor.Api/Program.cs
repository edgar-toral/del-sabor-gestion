using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DelSabor.Api.Features.Catalogs;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DelSaborDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'DelSaborDatabase' is not configured. Configure it with user secrets or application configuration.");

builder.Services.AddControllers();
builder.Services.AddDbContext<DelSaborDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<CatalogService>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, title) = error switch
    {
        CatalogNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
        CatalogConflictException => (StatusCodes.Status409Conflict, "Conflict"),
        CatalogValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
    };
    await Results.Problem(statusCode: status, title: title, detail: error?.Message).ExecuteAsync(context);
}));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
