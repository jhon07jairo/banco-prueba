using BancoApi.Application;
using BancoApi.Domain;
using BancoApi.Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

// EF Core SQL Server
builder.Services.AddDbContext<AppDbContext>(opt =>
	opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// DI
builder.Services.AddScoped<IClientesRepository, ClientesRepository>();
builder.Services.AddScoped<ICuentasRepository, CuentasRepository>();
builder.Services.AddScoped<IMovimientosRepository, MovimientosRepository>();
builder.Services.AddScoped<IBankingService, BankingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<ClienteCreateValidator>();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Middleware de excepciones uniformes
app.Use(async (ctx, next) =>
{
	try { await next(); }
	catch (BusinessException bx)
	{
		ctx.Response.StatusCode = 400;
		await ctx.Response.WriteAsJsonAsync(new { error = bx.Message });
	}
	catch (Exception ex)
	{
		ctx.Response.StatusCode = 500;
		await ctx.Response.WriteAsJsonAsync(new { error = "Error interno", detail = ex.Message });
	}
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapControllers();
app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
