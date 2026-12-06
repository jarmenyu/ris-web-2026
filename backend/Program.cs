using LiftService.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<IAppInfoService, AppInfoService>();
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
