using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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

        public IActionResult Register()
        {
            return View(new RegisterUserViewModel());
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Register(RegisterUserViewModel user)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient, true);
                }
                catch (Exception)
                {
                    return Unauthorized();
                }

                var avatarUrl = "/Images/default-profile-picture.png";
                if (user.Avatar != null)
                    avatarUrl = await _fileService.SaveFileAsync(user.Avatar);

                var newUser = new CreateUserModel();
                newUser.Attributes.Add("avatar", avatarUrl);
                newUser.Email = user.Email;
                newUser.Username = user.Email;
                newUser.Credentials.Add(new UserCredentials { Value = user.Password });

                var requestUri =
                    $"{_options.Value.Host}/admin/realms/{_options.Value.Realm}/users";

                var serializerOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                var userData = JsonSerializer.Serialize(newUser, serializerOptions);
                HttpContent content =
                    new StringContent(userData, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(requestUri, content);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index", "Home");

                var errorBody = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("",
                    $"Ошибка регистрации: {response.StatusCode} — {errorBody}");
                return View(user);
            }
            return View(user);
        }

        public async Task<IActionResult> Login()
        {
            await HttpContext.ChallengeAsync(
                "keycloak",
                new AuthenticationProperties
                {
                    RedirectUri = Url.Action("Index", "Home")
                });
            return new EmptyResult();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignOutAsync(
                "keycloak",
                new AuthenticationProperties
                {
                    RedirectUri = Url.Action("Index", "Home")
                });
            return new EmptyResult();
        }
    }

    class UserCredentials
    {
        public string Type { get; set; } = "password";
        public bool Temporary { get; set; } = false;
        public string Value { get; set; } = string.Empty;
    }

    class CreateUserModel
    {
        public Dictionary<string, string> Attributes { get; set; } = new();
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Enabled { get; set; } = true;
        public bool EmailVerified { get; set; } = true;
        public List<UserCredentials> Credentials { get; set; } = new();
    }
}