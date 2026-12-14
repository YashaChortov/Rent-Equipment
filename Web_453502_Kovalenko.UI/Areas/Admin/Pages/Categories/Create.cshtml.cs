using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.CategoryService;

namespace RentEquipment.UI.Areas.Admin.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        public CreateModel(ICategoryService categoryService) => _categoryService = categoryService;

        [BindProperty]
        public Category Category { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var result = await _categoryService.CreateCategoryAsync(Category);
            if (!result.Successfull)
            {
                ModelState.AddModelError("", result.ErrorMessage ?? "Ошибка");
                return Page();
            }
            return RedirectToPage("./Index");
        }
    }
}