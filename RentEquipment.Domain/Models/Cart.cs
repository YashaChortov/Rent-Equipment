using RentEquipment.Domain.Entities;

namespace RentEquipment.Domain.Models
{
    public class Cart
    {
        /// <summary>
        /// Элементы корзины.
        /// Ключ — идентификатор оборудования.
        /// </summary>
        public Dictionary<int, CartItem> CartItems { get; set; } = new();

        /// <summary>
        /// Добавление оборудования в корзину.
        /// Если оно уже есть, увеличивается количество.
        /// </summary>
        public virtual void AddToCart(Equipment equipment)
        {
            if (CartItems.TryGetValue(equipment.Id, out var item))
            {
                item.Count++;
            }
            else
            {
                CartItems[equipment.Id] = new CartItem
                {
                    Item = equipment,
                    Count = 1
                };
            }
        }

        /// <summary>
        /// Удаление оборудования из корзины.
        /// </summary>
        public virtual void RemoveItems(int id)
        {
            CartItems.Remove(id);
        }

        /// <summary>
        /// Очистка корзины.
        /// </summary>
        public virtual void ClearAll()
        {
            CartItems.Clear();
        }

        /// <summary>
        /// Общее количество единиц оборудования.
        /// </summary>
        public int Count =>
            CartItems.Values.Sum(item => item.Count);

        /// <summary>
        /// Общая стоимость аренды за одни сутки.
        /// </summary>
        public decimal Total =>
            CartItems.Values.Sum(
                item => item.Item.Price * item.Count);
    }
}