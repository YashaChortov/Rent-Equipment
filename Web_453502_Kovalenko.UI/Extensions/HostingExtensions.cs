using RentEquipment.UI.HelperClasses;
using RentEquipment.UI.Services.Authentication;
using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.FileService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            builder.Services.Configure<UriData>(
                builder.Configuration.GetSection("UriData"));

            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>();
            builder.Services.AddHttpClient<IProductService, ApiProductService>();

            // Keycloak 
            builder.Services.Configure<KeycloakData>(
                builder.Configuration.GetSection("Keycloak"));

            builder.Services.AddHttpClient<ITokenAccessor, KeycloakTokenAccessor>();

            // Файловый сервис
            builder.Services.AddScoped<IFileService, LocalFileService>();

            // HttpClient для AccountController
            builder.Services.AddHttpClient<Controllers.AccountController>();

            builder.Services.AddHttpClient(); // для AccountController
            builder.Services.AddScoped<IFileService, LocalFileService>();
        }
    }
}