namespace RentEquipment.Domain.Entities
{
    /// <summary>
    /// Единица оборудования, сдаваемая в аренду
    /// </summary>
    public class Equipment
    {
        /// <summary>Уникальный идентификатор</summary>
        public int Id { get; set; }

        /// <summary>Короткое название</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Дополнительное описание</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Цена аренды за сутки — можно суммировать в корзине</summary>
        public decimal Price { get; set; }

        /// <summary>Идентификатор категории (внешний ключ)</summary>
        public int CategoryId { get; set; }

        /// <summary>Навигационное свойство на категорию</summary>
        public Category? Category { get; set; }

        /// <summary>Путь к файлу изображения (например: images/drill.jpg)</summary>
        public string? Image { get; set; }

        /// <summary>MIME-тип изображения (image/jpeg, image/png и т.п.)</summary>
        public string? MimeType { get; set; }
    }
}