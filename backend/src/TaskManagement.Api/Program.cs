using System.Text.Json;
using System.Text.Json.Serialization;
using Serilog;
using TaskManagement.Api.Extensions;
using TaskManagement.Api.Filters;
using TaskManagement.Api.Middlewares;
using TaskManagement.Application;
using TaskManagement.Infrastructure;
using TaskManagement.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, _, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

builder.Services
    .AddControllers(options => options.Filters.Add<ValidationFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Management API v1");
        options.RoutePrefix = "swagger";
    });
}

var httpsRedirectionEnabled = app.Configuration.GetValue<bool?>("HttpsRedirection:Enabled")
    ?? !app.Environment.IsDevelopment();

if (httpsRedirectionEnabled)
{
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithTags("Health");

if (app.Configuration.GetValue("Seed:Enabled", true))
{
    await DbSeeder.SeedAsync(app.Services);
}

app.Run();

/// <summary>
/// Penanda partial class agar integration test dapat memakai WebApplicationFactory.
/// </summary>
public partial class Program;
