using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            // Memory-вариант (старое)
            //builder.Services.AddScoped<ICategoryService, MemoryCategoryService>();
            //builder.Services.AddScoped<IProductService, MemoryProductService>();


            // регистрация HttpClient
            // Конфигурация UriData — привязка секции из appsettings.json
            builder.Services.Configure<UriData>(
                builder.Configuration.GetSection("UriData"));

            // API-версии сервисов (данные идут из RentEquipment.API)
            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>();
            builder.Services.AddHttpClient<IProductService, ApiProductService>();
        }
    }
}