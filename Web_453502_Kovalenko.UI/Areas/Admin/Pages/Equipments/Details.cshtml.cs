using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentEquipment.Domain.Entities;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Areas.Admin.Pages.Equipments
{
    public class DetailsModel : PageModel
    {
        private readonly IProductService _productService;

        public DetailsModel(IProductService productService) => _productService = productService;

        public Equipment Equipment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var result = await _productService.GetProductByIdAsync(id.Value);
            if (!result.Successfull || result.Data == null) return NotFound();
            Equipment = result.Data;
            return Page();
        }
    }
}