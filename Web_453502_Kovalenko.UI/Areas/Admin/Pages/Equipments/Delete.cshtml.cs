using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Areas.Admin.Pages.Equipments
{
    public class DeleteModel : PageModel
    {
        private readonly IProductService _productService;

        public DeleteModel(IProductService productService) => _productService = productService;

        [BindProperty]
        public Equipment Equipment { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var result = await _productService.GetProductByIdAsync(id.Value);
            if (!result.Successfull || result.Data == null) return NotFound();
            Equipment = result.Data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();
            await _productService.DeleteProductAsync(id.Value);
            return RedirectToPage("./Index");
        }
    }
}