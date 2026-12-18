
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

using RentEquipment.UI.HelperClasses;

using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Text.Json;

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

        // Добавляем Bearer-токен к HttpClient.
        public async Task SetAuthorizationHeaderAsync(
            HttpClient httpClient,
            bool isClient)
        {
            string token = isClient
                ? await GetClientToken()
                : await GetUserToken();

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // Получение токена пользователя.
        private async Task<string> GetUserToken()
        {
            var context = _contextAccessor.HttpContext;

            if (context == null)
            {
                throw new AuthenticationException(
                    "HttpContext отсутствует");
            }

            // Проверяем Cookie-сессию.
            var authSession = await context.AuthenticateAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            if (!authSession.Succeeded ||
                authSession.Principal?.Identity?.IsAuthenticated != true)
            {
                throw new AuthenticationException(
                    "Пользователь не авторизован");
            }

            // Получаем access_token из Cookie.
            var token = await context.GetTokenAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                "access_token");

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new AuthenticationException(
                    "Токен пользователя не найден");
            }

            return token;
        }

        // Получение токена приложения.
        private async Task<string> GetClientToken()
        {
            var requestUri =
                $"{_options.Host.TrimEnd('/')}/realms/{_options.Realm}/protocol/openid-connect/token";

            using var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>(
                    "client_id", _options.ClientId),

                new KeyValuePair<string, string>(
                    "grant_type", "client_credentials"),

                new KeyValuePair<string, string>(
                    "client_secret", _options.ClientSecret)
            });

            using var response =
                await _tokenHttpClient.PostAsync(requestUri, content);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Ошибка получения токена Keycloak: " +
                    $"{response.StatusCode}. {responseBody}");
            }

            using var json = JsonDocument.Parse(responseBody);

            if (!json.RootElement.TryGetProperty(
                    "access_token", out var tokenElement))
            {
                throw new AuthenticationException(
                    "Keycloak не вернул access_token");
            }

            return tokenElement.GetString()
                ?? throw new AuthenticationException(
                    "Получен пустой access_token");
        }
    }
}
