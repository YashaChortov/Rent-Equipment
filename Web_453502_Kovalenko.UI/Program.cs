using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using RentEquipment.UI.Extensions;
using RentEquipment.UI.HelperClasses;

var builder = WebApplication.CreateBuilder(args);

builder.RegisterCustomServices();

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// ---- Аутентификация Keycloak (4.7) ----
var keycloakData = builder.Configuration.GetSection("Keycloak").Get<KeycloakData>();
var host = keycloakData!.Host;
var realm = keycloakData.Realm;
var baseRealmUrl = $"{host}/realms/{realm}";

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
    options.MetadataAddress = $"{baseRealmUrl}/.well-known/openid-configuration";
    options.ProtocolValidator.RequireNonce = false;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience = false,
        ValidateIssuerSigningKey = false,
        NameClaimType = "preferred_username",
        RoleClaimType = "role"
    };

    options.Events = new OpenIdConnectEvents
    {
        OnTokenResponseReceived = context =>
        {
            if (string.IsNullOrEmpty(context.TokenEndpointResponse.IdToken) &&
                !string.IsNullOrEmpty(context.TokenEndpointResponse.AccessToken))
            {
                var accessJwt = new JwtSecurityTokenHandler()
                    .ReadJwtToken(context.TokenEndpointResponse.AccessToken);

                var iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                var claims = new List<Claim>(accessJwt.Claims)
                {
                    new Claim("aud", keycloakData.ClientId),
                    new Claim("iat", iat, ClaimValueTypes.Integer64)
                };

                var idJwt = new JwtSecurityToken(
                    issuer: baseRealmUrl,
                    audience: keycloakData.ClientId,
                    claims: claims,
                    notBefore: accessJwt.ValidFrom,
                    expires: accessJwt.ValidTo
                );

                context.TokenEndpointResponse.IdToken = new JwtSecurityTokenHandler().WriteToken(idJwt);
            }
            return Task.CompletedTask;
        }
    };

    options.Configuration = new OpenIdConnectConfiguration
    {
        Issuer = baseRealmUrl,
        AuthorizationEndpoint = $"{baseRealmUrl}/protocol/openid-connect/auth",
        TokenEndpoint = $"{baseRealmUrl}/protocol/openid-connect/token",
        UserInfoEndpoint = $"{baseRealmUrl}/protocol/openid-connect/userinfo",
        EndSessionEndpoint = $"{baseRealmUrl}/protocol/openid-connect/logout",
        JwksUri = $"{baseRealmUrl}/protocol/openid-connect/certs"
    };
});

builder.Services.AddAuthorization(opt =>
    opt.AddPolicy("admin", p => p.RequireRole("POWER-USER")));

var app = builder.Build();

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

app.MapRazorPages().RequireAuthorization("admin");

app.Run();
