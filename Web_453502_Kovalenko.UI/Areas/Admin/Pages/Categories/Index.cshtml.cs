using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.CategoryService;

namespace RentEquipment.UI.Areas.Admin.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        public IndexModel(ICategoryService categoryService) => _categoryService = categoryService;

        public List<Category> Categories { get; set; } = new();
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            var result = await _categoryService.GetCategoryListAsync();
            if (result.Successfull && result.Data != null)
                Categories = result.Data;
            else
                ErrorMessage = result.ErrorMessage;
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);
            if (!result.Successfull)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            return RedirectToPage();
        }
    }
}