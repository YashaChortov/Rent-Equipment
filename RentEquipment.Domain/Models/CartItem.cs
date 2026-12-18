using RentEquipment.Domain.Entities;

namespace RentEquipment.Domain.Models
{
    public class CartItem
    {
        public Equipment Item { get; set; } = new();

        public int Count { get; set; } = 1;
    }
}