using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using RentEquipment.UI.HelperClasses;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Text.Json.Nodes;

namespace RentEquipment.UI.Services.Authentication
{
    public class KeycloakTokenAccessor : ITokenAccessor
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly KeycloakData _options;
        private readonly HttpClient _tokenHttpClient;

        public KeycloakTokenAccessor(
            IHttpContextAccessor contextAccessor,
            IOptions<KeycloakData> options,
            HttpClient httpClient)
        {
            _contextAccessor = contextAccessor;
            _options = options.Value;
            _tokenHttpClient = httpClient;
        }

        public async Task SetAuthorizationHeaderAsync(HttpClient httpClient, bool isClient)
        {
            string token = isClient
                ? await GetClientToken()
                : await GetUserToken();

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("bearer", token);
        }

        private async Task<string> GetUserToken()
        {
            var context = _contextAccessor.HttpContext;

            var authSession = await context!.AuthenticateAsync("keycloak");
            if (authSession?.Principal == null)
            {
                throw new AuthenticationException("Пользователь не авторизован");
            }

            return await context.GetTokenAsync("keycloak", "access_token")
                   ?? throw new AuthenticationException("Токен пользователя не найден");
        }

        private async Task<string> GetClientToken()
        {
            var requestUri =
                $"{_options.Host}/realms/{_options.Realm}/protocol/openid-connect/token";

            HttpContent content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", _options.ClientId),
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_secret", _options.ClientSecret)
            });

            var response = await _tokenHttpClient.PostAsync(requestUri, content);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(response.StatusCode.ToString());

            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonObject.Parse(jsonString)["access_token"]!.GetValue<string>();
        }
    }
}