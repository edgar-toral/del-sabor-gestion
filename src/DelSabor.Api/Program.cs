using DelSabor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DelSaborDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'DelSaborDatabase' is not configured. Configure it with user secrets or application configuration.");

builder.Services.AddControllers();
builder.Services.AddDbContext<DelSaborDbContext>(options => options.UseSqlServer(connectionString));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
