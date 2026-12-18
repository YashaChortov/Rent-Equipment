using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using RentEquipment.API.Data;
using RentEquipment.API.EndPoints;
using RentEquipment.API.Models;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("MySQL");
var serverVersion = new MySqlServerVersion(new Version(8, 4, 0));

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connString, serverVersion));

// Hybrid Cache: локальный и распределённый кэш.
builder.Services.AddHybridCache();

// Redis.
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.InstanceName = "RentEquipment_";
    options.Configuration =
        builder.Configuration.GetConnectionString("Redis");
});

// Настройка JSON для MVC-контроллеров
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Настройка JSON для Minimal API
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация MediatR, IHttpContextAccessor, SaveImage
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<RentEquipment.API.Use_Cases.SaveImage>();

// 1. Читаем настройки сервера аутентификации из appsettings.json
var authServer = builder.Configuration
    .GetSection("AuthServer")
    .Get<AuthServerData>();

// 2. Добавляем аутентификацию JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.MetadataAddress =
            $"{authServer.Host.TrimEnd('/')}/realms/{authServer.Realm}/.well-known/openid-configuration";

        options.Authority =
            $"{authServer.Host.TrimEnd('/')}/realms/{authServer.Realm}";

        options.Audience = "account";

        options.RequireHttpsMetadata = false;

        // Не преобразовываем названия Claims автоматически.
        options.MapInboundClaims = false;

        // Keycloak передает имя пользователя в preferred_username.
        options.TokenValidationParameters.NameClaimType =
            "preferred_username";

        // Роль администратора передается в Claim с именем role.
        options.TokenValidationParameters.RoleClaimType =
            "role";
    });

// 3. Добавляем сервисы авторизации + политику admin
builder.Services.AddAuthorization(opt =>
    opt.AddPolicy("admin", p => p.RequireRole("POWER-USER")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.SeedAsync(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication(); // Сначала проверяем, кто пришел
app.UseAuthorization();  // Затем проверяем, что ему можно

app.MapControllers();

app.MapEquipmentEndpoints();
app.MapCategoryEndpoints();

app.Run();