using Microsoft.AspNetCore.Mvc.RazorPages;
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Areas.Admin.Pages.Equipments
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService) => _productService = productService;

        public ListModel<Equipment> EquipmentList { get; set; } = new();

        public async Task OnGetAsync(int pageNo = 1)
        {
            // Передаем null в качестве категории, так как в админке мы хотим видеть всё
            var result = await _productService.GetProductListAsync(null, pageNo);
            EquipmentList = result.Data ?? new ListModel<Equipment>();
        }
    }
}