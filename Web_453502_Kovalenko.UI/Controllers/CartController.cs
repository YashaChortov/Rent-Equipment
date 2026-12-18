using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentEquipment.Domain.Models;
using RentEquipment.UI.Services.ProductService;

namespace RentEquipment.UI.Controllers
{
    [Authorize]
    [Route("Cart")]
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly Cart _cart;

        public CartController(
            IProductService productService,
            Cart cart)
        {
            _productService = productService;
            _cart = cart;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View(_cart);
        }

        [HttpGet("Add/{id:int}")]
        public async Task<IActionResult> Add(
            int id,
            string? returnUrl)
        {
            var response =
                await _productService.GetProductByIdAsync(id);

            if (response.Successfull && response.Data != null)
            {
                _cart.AddToCart(response.Data);
            }

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Remove/{id:int}")]
        public IActionResult Remove(int id)
        {
            _cart.RemoveItems(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Clear")]
        public IActionResult Clear()
        {
            _cart.ClearAll();

            return RedirectToAction(nameof(Index));
        }
    }
}