
using System.Text.Json.Serialization;

namespace RentEquipment.Domain.Entities
{
    /// <summary>
    /// Категория оборудования (например: «Дрели», «Перфораторы», «Генераторы»)
    /// </summary>
    public class Category
    {
        /// <summary>Уникальный идентификатор категории</summary>
        public int Id { get; set; }

        /// <summary>Название категории (отображается пользователю)</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Нормализованное имя (латиница, kebab-case) — используется
        /// </summary>
        public string NormalizedName { get; set; } = string.Empty;

        /// <summary>
        /// Навигационное свойство: одна категория содержит много единиц оборудования
        /// </summary>
        [JsonIgnore]
        public List<Equipment> Equipments { get; set; } = new();
    }
}
