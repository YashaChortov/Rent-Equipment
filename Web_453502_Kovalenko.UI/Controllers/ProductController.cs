using Microsoft.AspNetCore.Mvc;
using RentEquipment.UI.Extensions;
using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet("/Catalog")]
        [HttpGet("/Catalog/{category?}")]
        public async Task<IActionResult> Index(
            string? category,
            int pageNo = 1)
        {
            var categoriesResponse =
                await _categoryService.GetCategoryListAsync();

            if (!categoriesResponse.Successfull ||
                categoriesResponse.Data == null)
            {
                return NotFound(categoriesResponse.ErrorMessage);
            }

            ViewData["categories"] = categoriesResponse.Data;

            var currentCategory = category == null
                ? "Все"
                : categoriesResponse.Data
                    .FirstOrDefault(c =>
                        c.NormalizedName.Equals(
                            category,
                            StringComparison.OrdinalIgnoreCase))
                    ?.Name ?? "Все";

            ViewData["currentCategory"] = currentCategory;

            var productResponse =
                await _productService.GetProductListAsync(
                    category, pageNo);

            if (!productResponse.Successfull ||
                productResponse.Data == null)
            {
                return NotFound(productResponse.ErrorMessage);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView(
                    "_ListPartial",
                    productResponse.Data);
            }

            return View(productResponse.Data);
        }
    }
}