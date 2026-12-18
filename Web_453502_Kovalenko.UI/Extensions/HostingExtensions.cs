using RentEquipment.Domain.Models;
using RentEquipment.UI.Models;
using RentEquipment.UI.HelperClasses;
using RentEquipment.UI.Services.Authentication;
using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.FileService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(
            this WebApplicationBuilder builder)
        {
            // Настройки API.
            builder.Services.Configure<UriData>(
                builder.Configuration.GetSection("UriData"));

            // Настройки Keycloak.
            builder.Services.Configure<KeycloakData>(
                builder.Configuration.GetSection("Keycloak"));

            // Контекст пользователя.
            builder.Services.AddHttpContextAccessor();

            // Корзина на основе пользовательской сессии.
            builder.Services.AddScoped<Cart, SessionCart>();

            // HttpClient для API.
            builder.Services.AddHttpClient<
                ICategoryService, ApiCategoryService>();

            builder.Services.AddHttpClient<
                IProductService, ApiProductService>();

            // Получение токенов Keycloak.
            builder.Services.AddHttpClient<
                ITokenAccessor, KeycloakTokenAccessor>();

            // Сервис сохранения файлов.
            builder.Services.AddScoped<
                IFileService, LocalFileService>();

            // Обычный HttpClient для AccountController.
            builder.Services.AddHttpClient();
        }
    }
}
