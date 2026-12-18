
using System.Net;
using System.Text;
using System.Text.Json;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using RentEquipment.UI.HelperClasses;
using RentEquipment.UI.Models;
using RentEquipment.UI.Services.Authentication;
using RentEquipment.UI.Services.FileService;

namespace RentEquipment.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenAccessor _tokenAccessor;
        private readonly IOptions<KeycloakData> _options;
        private readonly IFileService _fileService;

        private static readonly HashSet<string> AllowedImageTypes =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "image/jpeg",
                "image/png",
                "image/webp",
                "image/gif"
            };

        public AccountController(
            HttpClient httpClient,
            ITokenAccessor tokenAccessor,
            IOptions<KeycloakData> options,
            IFileService fileService)
        {
            _httpClient = httpClient;
            _tokenAccessor = tokenAccessor;
            _options = options;
            _fileService = fileService;
        }

        // --------------------------------------------------
        // РЕГИСТРАЦИЯ
        // --------------------------------------------------

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterUserViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6_000_000)]
        public async Task<IActionResult> Register(
            RegisterUserViewModel user)
        {
            if (user == null)
                return BadRequest();

            // Проверка изображения.
            if (user.Avatar is { Length: > 0 } avatar)
            {
                if (!AllowedImageTypes.Contains(avatar.ContentType))
                {
                    ModelState.AddModelError(
                        nameof(user.Avatar),
                        "Разрешены JPG, PNG, WEBP и GIF.");
                }

                if (avatar.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        nameof(user.Avatar),
                        "Размер изображения не должен превышать 5 МБ.");
                }
            }

            if (!ModelState.IsValid)
                return View(user);

            try
            {
                // Получаем токен приложения.
                await _tokenAccessor.SetAuthorizationHeaderAsync(
                    _httpClient, true);

                // Стандартный аватар.
                var avatarUrl =
                    "/Images/default-profile-picture.png";

                // Сохраняем загруженный аватар.
                if (user.Avatar is { Length: > 0 })
                {
                    avatarUrl =
                        await _fileService.SaveFileAsync(user.Avatar);
                }

                // Формируем данные нового пользователя.
                var newUser = new CreateUserModel
                {
                    Username = user.Email,
                    Email = user.Email,
                    Enabled = true,
                    EmailVerified = true
                };

                newUser.Attributes.Add("avatar", avatarUrl);

                newUser.Credentials.Add(
                    new UserCredentials
                    {
                        Value = user.Password
                    });

                // Keycloak Admin API.
                var requestUri =
                    $"{_options.Value.Host.TrimEnd('/')}" +
                    $"/admin/realms/{_options.Value.Realm}/users";

                var serializerOptions =
                    new JsonSerializerOptions
                    {
                        PropertyNamingPolicy =
                            JsonNamingPolicy.CamelCase
                    };

                var userData =
                    JsonSerializer.Serialize(
                        newUser, serializerOptions);

                using var content = new StringContent(
                    userData,
                    Encoding.UTF8,
                    "application/json");

                using var response =
                    await _httpClient.PostAsync(requestUri, content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", "Home");
                }

                var errorBody =
                    await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    ModelState.AddModelError(
                        "",
                        "Пользователь с таким Email уже существует.");
                }
                else
                {
                    ModelState.AddModelError(
                        "",
                        $"Ошибка регистрации: {response.StatusCode}. " +
                        errorBody);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    $"Не удалось выполнить регистрацию: {ex.Message}");
            }

            return View(user);
        }

        // --------------------------------------------------
        // ВХОД
        // --------------------------------------------------

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var redirectUri = Url.IsLocalUrl(returnUrl)
                ? returnUrl!
                : Url.Action("Index", "Home")!;

            return Challenge(
                new AuthenticationProperties
                {
                    RedirectUri = redirectUri
                },
                "keycloak");
        }

        // --------------------------------------------------
        // ВЫХОД
        // --------------------------------------------------

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Удаляем Cookie-сессию приложения.
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Выходим из Keycloak.
            await HttpContext.SignOutAsync(
                "keycloak",
                new AuthenticationProperties
                {
                    RedirectUri = Url.Action("Index", "Home")
                });

            return new EmptyResult();
        }

        // --------------------------------------------------
        // ОТКАЗ В ДОСТУПЕ
        // --------------------------------------------------

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            Response.StatusCode =
                StatusCodes.Status403Forbidden;

            return View();
        }
    }

    // Данные регистрации пользователя.
    public class CreateUserModel
    {
        public Dictionary<string, string> Attributes { get; set; }
            = new();

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Enabled { get; set; } = true;

        public bool EmailVerified { get; set; } = true;

        public List<UserCredentials> Credentials { get; set; }
            = new();
    }

    // Данные пароля.
    public class UserCredentials
    {
        public string Type { get; set; } = "password";

        public bool Temporary { get; set; } = false;

        public string Value { get; set; } = string.Empty;
    }
}
