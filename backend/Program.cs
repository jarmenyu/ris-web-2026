using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Claims;
using LiftService.Api.Auth;
using LiftService.Api.Data;
using LiftService.Api.Filters;
using LiftService.Api.Services;
using LiftService.Api.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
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
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
var protection = builder.Services.AddDataProtection().SetApplicationName("LiftService");
if (builder.Configuration["DataProtection:KeyDirectory"] is { Length: > 0 } keyDirectory)
{
    protection.PersistKeysToFileSystem(new DirectoryInfo(keyDirectory));
    if (OperatingSystem.IsWindows()) protection.ProtectKeysWithDpapi();
}
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "LiftService.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = false;
    options.Events.OnRedirectToLogin = ctx =>
        Results.Problem(statusCode: 401, title: "Требуется вход.").ExecuteAsync(ctx.HttpContext);
    options.Events.OnRedirectToAccessDenied = ctx =>
        Results.Problem(statusCode: 403, title: "Нет прав.").ExecuteAsync(ctx.HttpContext);
    options.Events.OnValidatePrincipal = async ctx =>
    {
        var id = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var user = int.TryParse(id, out var userId)
            ? await db.Users.AsNoTracking().SingleOrDefaultAsync(
                row => row.Id == userId && row.PasswordHash != null, ctx.HttpContext.RequestAborted)
            : null;
        if (user is null) ctx.RejectPrincipal();
        else ctx.ReplacePrincipal(SessionUser.From(user).Principal());
    };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddPolicy("LocalVue", policy => policy
    .WithOrigins("http://localhost:5173")
    .WithMethods("GET", "POST", "PATCH")
    .WithHeaders("Content-Type")
    .AllowCredentials()));
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Лифт-Сервис API", Version = "v1" });
});

var app = builder.Build();

if (args.Contains("--init-lab-accounts"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Учебные учётные записи настраиваются в среде Development.");
    await using var scope = app.Services.CreateAsyncScope();
    await LabAccounts.Initialize(scope.ServiceProvider.GetRequiredService<AppDbContext>(),
        scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>());
    return;
}

if (app.Environment.IsDevelopment()) app.UseCors("LocalVue");
app.UseAuthentication();
app.UseAuthorization();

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
