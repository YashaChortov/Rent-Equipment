using RentEquipment.Domain.Models;
using RentEquipment.UI.Extensions;

namespace RentEquipment.UI.Models
{
    public class SessionCart : Cart
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string CartSessionKey = "cart";

        public SessionCart(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            var session = _httpContextAccessor.HttpContext?.Session;

            if (session != null)
            {
                var savedCart = session.Get<Cart>(CartSessionKey);

                if (savedCart != null)
                {
                    CartItems = savedCart.CartItems;
                }
            }
        }

        private void SaveCart()
        {
            var session = _httpContextAccessor.HttpContext?.Session;

            session?.Set(CartSessionKey, (Cart)this);
        }

        public override void AddToCart(
            RentEquipment.Domain.Entities.Equipment equipment)
        {
            base.AddToCart(equipment);
            SaveCart();
        }

        public override void RemoveItems(int id)
        {
            base.RemoveItems(id);
            SaveCart();
        }

        public override void ClearAll()
        {
            base.ClearAll();
            SaveCart();
        }
    }
}