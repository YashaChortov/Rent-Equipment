using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

using RentEquipment.UI.Extensions;
using RentEquipment.UI.HelperClasses;

var builder = WebApplication.CreateBuilder(args);

// Регистрация собственных сервисов.
builder.RegisterCustomServices();

builder.Services.AddControllersWithViews();

// Хранилище для сессий.
builder.Services.AddDistributedMemoryCache();

// Сессии пользователей.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Закрываем область Admin от пользователей без POWER-USER.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder(
        "Admin",
        "/",
        "admin");
});

// Данные Keycloak.
var keycloakData = builder.Configuration
    .GetSection("Keycloak")
    .Get<KeycloakData>()
    ?? throw new InvalidOperationException(
        "Не найдены настройки Keycloak");

// Адрес Realm.
var authority =
    $"{keycloakData.Host.TrimEnd('/')}/realms/{keycloakData.Realm}";

// --------------------------------------------------
// АУТЕНТИФИКАЦИЯ
// --------------------------------------------------

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme = "keycloak";
    })

    // Локальная Cookie-сессия приложения.
    .AddCookie(options =>
    {
        options.AccessDeniedPath = "/Account/AccessDenied";
    })

    // Аутентификация через Keycloak.
    .AddOpenIdConnect("keycloak", options =>
    {
        options.Authority = authority;

        options.MetadataAddress =
            $"{authority}/.well-known/openid-configuration";

        options.ClientId = keycloakData.ClientId;
        options.ClientSecret = keycloakData.ClientSecret;

        options.SignInScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.ResponseType = "code";

        // Сохраняем access_token в Cookie-сессии.
        options.SaveTokens = true;

        // Запрашиваем пользовательские Claims.
        options.GetClaimsFromUserInfoEndpoint = true;

        // Keycloak работает локально по HTTP.
        options.RequireHttpsMetadata = false;

        // Сохраняем исходные названия Claims.
        options.MapInboundClaims = false;

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("roles");

        // Настраиваем имена Claims.
        options.TokenValidationParameters.NameClaimType =
            "preferred_username";

        options.TokenValidationParameters.RoleClaimType =
            "role";

        options.Events.OnTokenValidated = context =>
        {
            var identity = context.Principal?.Identity as ClaimsIdentity;

            if (identity == null)
                return Task.CompletedTask;

            // Keycloak передаёт Realm Roles внутри realm_access.roles.
            var realmAccessClaim = context.Principal?
                .FindFirst("realm_access");

            if (realmAccessClaim != null)
            {
                try
                {
                    using var document =
                        JsonDocument.Parse(realmAccessClaim.Value);

                    if (document.RootElement.TryGetProperty(
                            "roles", out var roles))
                    {
                        foreach (var role in roles.EnumerateArray())
                        {
                            var roleName = role.GetString();

                            if (!string.IsNullOrEmpty(roleName) &&
                                !identity.HasClaim("role", roleName))
                            {
                                identity.AddClaim(
                                    new Claim("role", roleName));
                            }
                        }
                    }
                }
                catch (JsonException)
                {
                    // Некорректный realm_access пропускаем.
                }
            }

            return Task.CompletedTask;
        };
    });

// --------------------------------------------------
// АВТОРИЗАЦИЯ
// --------------------------------------------------

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("admin", policy =>
        policy.RequireRole("POWER-USER"));
});

// --------------------------------------------------
// СОЗДАНИЕ ПРИЛОЖЕНИЯ
// --------------------------------------------------

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseSession();

// Сначала аутентификация.
app.UseAuthentication();

// Затем авторизация.
app.UseAuthorization();

// MVC.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Razor Pages.
app.MapRazorPages();

app.Run();
