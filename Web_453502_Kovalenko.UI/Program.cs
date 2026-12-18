using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using RentEquipment.UI.Extensions;
using RentEquipment.UI.HelperClasses;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.RegisterCustomServices();

//builder.Services.AddRazorPages();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder(
        "Admin",
        "/",
        "admin");
});
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

var keycloakData = builder.Configuration
    .GetSection("Keycloak")
    .Get<KeycloakData>()!;

var baseRealmUrl = $"{keycloakData.Host}/realms/{keycloakData.Realm}";

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "keycloak";
})
.AddCookie()
.AddOpenIdConnect("keycloak", options =>
{
    options.Authority = baseRealmUrl;

    options.ClientId = keycloakData.ClientId;
    options.ClientSecret = keycloakData.ClientSecret;

    options.ResponseType = OpenIdConnectResponseType.Code;

    options.Scope.Clear();
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");

    options.SaveTokens = true;
    options.RequireHttpsMetadata = false;
    options.GetClaimsFromUserInfoEndpoint = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        NameClaimType = "preferred_username",
        RoleClaimType = "role"
    };

    /*
    options.Events = new OpenIdConnectEvents
    {
        OnRedirectToIdentityProvider = context =>
        {
            Console.WriteLine(
                "KEYCLOAK AUTHORIZATION ENDPOINT: " +
                context.ProtocolMessage.IssuerAddress);

            return Task.CompletedTask;
        }
    };
    */
    options.Events = new OpenIdConnectEvents
    {
        OnRedirectToIdentityProvider = context =>
        {
            Console.WriteLine(
                "KEYCLOAK AUTHORIZATION ENDPOINT: " +
                context.ProtocolMessage.IssuerAddress);

            return Task.CompletedTask;
        },

        OnTokenValidated = context =>
        {
            Console.WriteLine("=== KEYCLOAK ROLE CLAIMS ===");

            var claims = context.Principal?.Claims;

            if (claims != null)
            {
                foreach (var claim in claims)
                {
                    if (claim.Type.Contains(
                            "role",
                            StringComparison.OrdinalIgnoreCase)
                        || claim.Type.Contains(
                            "realm_access",
                            StringComparison.OrdinalIgnoreCase)
                        || claim.Type.Contains(
                            "resource_access",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(
                            $"{claim.Type}: {claim.Value}");
                    }
                }
            }

            Console.WriteLine("=== END ROLE CLAIMS ===");

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("admin",
        policy => policy.RequireRole("POWER-USER"));
});

var app = builder.Build();

// ----
using var httpClient = new HttpClient();

var discoveryUrl =
    $"{baseRealmUrl}/.well-known/openid-configuration";

var discoveryResponse =
    await httpClient.GetStringAsync(discoveryUrl);

Console.WriteLine("=== RAW KEYCLOAK DISCOVERY ===");
Console.WriteLine(discoveryResponse);
Console.WriteLine("=== END RAW DISCOVERY ===");

// -
var parsedConfiguration =
    OpenIdConnectConfiguration.Create(discoveryResponse);

Console.WriteLine("=== PARSER TEST ===");
Console.WriteLine($"Issuer: {parsedConfiguration.Issuer}");
Console.WriteLine($"AuthorizationEndpoint: {parsedConfiguration.AuthorizationEndpoint}");
Console.WriteLine($"TokenEndpoint: {parsedConfiguration.TokenEndpoint}");
Console.WriteLine("=== END PARSER TEST ===");

// -

var oidcOptions = app.Services
    .GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>()
    .Get("keycloak");

Console.WriteLine("=== KEYCLOAK DIAGNOSTICS ===");
Console.WriteLine($"Authority: {oidcOptions.Authority}");
Console.WriteLine($"MetadataAddress: {oidcOptions.MetadataAddress}");
Console.WriteLine($"ConfigurationManager is null: {oidcOptions.ConfigurationManager == null}");

try
{
    var configuration = await oidcOptions.ConfigurationManager!
        .GetConfigurationAsync(CancellationToken.None);

    Console.WriteLine($"Issuer: {configuration.Issuer}");
    Console.WriteLine($"AuthorizationEndpoint: {configuration.AuthorizationEndpoint}");
    Console.WriteLine($"TokenEndpoint: {configuration.TokenEndpoint}");
}
catch (Exception ex)
{
    Console.WriteLine("KEYCLOAK DISCOVERY ERROR:");
    Console.WriteLine(ex.ToString());
}

Console.WriteLine("=== END DIAGNOSTICS ===");

// ----

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.MapRazorPages().RequireAuthorization("admin");
app.MapRazorPages();

app.Run();