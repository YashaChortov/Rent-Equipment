using Microsoft.AspNetCore.Mvc;
using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        // Внедряем оба сервиса через конструктор
        public ProductController(IProductService productService,
                                 ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        // GET: /Product  или  /Product/Index
        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            // Список всех категорий — для выпадающего меню
            var categoriesResponse = await _categoryService.GetCategoryListAsync();
            if (!categoriesResponse.Successfull)
                return NotFound(categoriesResponse.ErrorMessage);
            ViewData["categories"] = categoriesResponse.Data;

            // Имя текущей категории (для отображения в кнопке dropdown)
            var currentCategory = category == null
                ? "Все"
                : categoriesResponse.Data!
                    .FirstOrDefault(c => c.NormalizedName.Equals(category))?.Name ?? "Все";
            ViewData["currentCategory"] = currentCategory;

            // Список оборудования (с фильтром)
            var productResponse = await _productService.GetProductListAsync(category, pageNo);
            if (!productResponse.Successfull)
                return NotFound(productResponse.ErrorMessage);

            return View(productResponse.Data);
        }
    }
}