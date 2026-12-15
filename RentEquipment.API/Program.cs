using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RentEquipment.API.Data;
using RentEquipment.API.EndPoints;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("MySQL");
var serverVersion = new MySqlServerVersion(new Version(8, 4, 0));

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connString, serverVersion));

//builder.Services.AddControllers();

// Настройка JSON для MVC-контроллеров
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Настройка JSON для Minimal API (MapGet/MapPost и т.п.)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрациz MediatR и IHttpContextAccessor
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<RentEquipment.API.Use_Cases.SaveImage>();

// 1. Получаем настройки Keycloak
var keycloakConfig = builder.Configuration.GetSection("Keycloak");
var host = keycloakConfig["Host"];
var realm = keycloakConfig["Realm"];

// 2. Добавляем аутентификацию JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Адрес вашего Realm в Keycloak
        options.Authority = $"{host}/realms/{realm}";
        // ID клиента, для которого выпускаются токены
        options.Audience = keycloakConfig["ClientId"];

        // Для локальной разработки по HTTP (без HTTPS)
        options.RequireHttpsMetadata = false;

        // Стандартные проверки токена
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });

// 3. Добавляем сервисы авторизации
builder.Services.AddAuthorization();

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

app.UseAuthorization();

app.UseAuthentication(); // Сначала проверяем, кто пришел
app.UseAuthorization();  // Затем проверяем, что ему можно

app.MapControllers();

app.MapEquipmentEndpoints();
app.MapCategoryEndpoints();

app.Run();
