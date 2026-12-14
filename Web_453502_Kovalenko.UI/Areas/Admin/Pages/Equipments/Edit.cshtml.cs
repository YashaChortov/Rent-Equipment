using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.CategoryService;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Areas.Admin.Pages.Equipments
{
    public class EditModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public EditModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public Equipment Equipment { get; set; } = new();

        [BindProperty]
        public IFormFile? Image { get; set; }

        public SelectList Categories { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var result = await _productService.GetProductByIdAsync(id.Value);
            if (!result.Successfull || result.Data == null) return NotFound();

            Equipment = result.Data;

            var cats = await _categoryService.GetCategoryListAsync();
            Categories = new SelectList(cats.Data, "Id", "Name", Equipment.CategoryId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var cats = await _categoryService.GetCategoryListAsync();
                Categories = new SelectList(cats.Data, "Id", "Name", Equipment.CategoryId);
                return Page();
            }

            await _productService.UpdateProductAsync(Equipment.Id, Equipment, Image);
            return RedirectToPage("./Index");
        }
    }
}