using Microsoft.AspNetCore.Mvc;
using RentEquipment.Domain.Models;

namespace RentEquipment.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        private readonly Cart _cart;

        public CartViewComponent(Cart cart)
        {
            _cart = cart;
        }

        public IViewComponentResult Invoke()
        {
            ViewData["Total"] = _cart.Total;
            ViewData["Count"] = _cart.Count;

            return View();
        }
    }
}