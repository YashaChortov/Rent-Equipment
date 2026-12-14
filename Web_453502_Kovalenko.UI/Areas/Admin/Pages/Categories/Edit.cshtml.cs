using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.CategoryService;

namespace RentEquipment.UI.Areas.Admin.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        public EditModel(ICategoryService categoryService) => _categoryService = categoryService;

        [BindProperty]
        public Category Category { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var result = await _categoryService.GetCategoryByIdAsync(id.Value);
            if (!result.Successfull || result.Data == null) return NotFound();

            Category = result.Data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var result = await _categoryService.UpdateCategoryAsync(Category.Id, Category);
            if (!result.Successfull)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Ошибка");
                return Page();
            }
            return RedirectToPage("./Index");
        }
    }
}