using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Areas.Admin.Pages.Equipments
{
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CreateModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public Equipment Equipment { get; set; } = new();

        [BindProperty]
        public IFormFile? Image { get; set; }

        public SelectList Categories { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var cats = await _categoryService.GetCategoryListAsync();
            Categories = new SelectList(cats.Data, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            var result = await _productService.CreateProductAsync(Equipment, Image);

            if (!result.Successfull)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Ошибка создания");
                await OnGetAsync();
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}