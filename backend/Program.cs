using System.Text.Json;
using System.Text.Json.Serialization;
using LiftService.Api.Data;
using LiftService.Api.Filters;
using LiftService.Api.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Задайте ConnectionStrings:Default для PostgreSQL. См. инструкцию ЛР10 в README.");
}

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
    options.ModelMetadataDetailsProviders.Add(
        new SystemTextJsonValidationMetadataProvider(JsonNamingPolicy.CamelCase));
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<IAppInfoService, AppInfoService>();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<LiftRequestService>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Лифт-Сервис API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("v1/swagger.json", "Лифт-Сервис API v1");
    });
}

app.MapGet("/health", () => TypedResults.Text("ok"))
    .WithName("GetHealth")
    .WithTags("Служебные маршруты");

app.MapControllers();
app.Run();
