using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;

namespace RentEquipment.UI.Services.CategoryService
{
    /// <summary>
    /// Имитация работы с реальными данными (в памяти).
    /// Позже заменим на EF Core.
    /// </summary>
    public class MemoryCategoryService : ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Дрели",        NormalizedName = "drills" },
                new Category { Id = 2, Name = "Перфораторы",  NormalizedName = "hammers" },
                new Category { Id = 3, Name = "Шлифмашины",   NormalizedName = "grinders" },
                new Category { Id = 4, Name = "Генераторы",   NormalizedName = "generators" },
                new Category { Id = 5, Name = "Компрессоры",  NormalizedName = "compressors" },
                new Category { Id = 6, Name = "Сварочное",    NormalizedName = "welding" },
                new Category { Id = 7, Name = "Для сертификации",    NormalizedName = "sertification" }
            };

            var result = ResponseData<List<Category>>.Success(categories);
            return Task.FromResult(result);
        }
        // Заглушка: получить категорию по Id
        public Task<ResponseData<Category>> GetCategoryByIdAsync(int id)
        {
            throw new NotImplementedException("Не реализовано для Memory-сервиса");
        }

        // Заглушка: создать категорию
        public Task<ResponseData<Category>> CreateCategoryAsync(Category category)
        {
            throw new NotImplementedException("Не реализовано для Memory-сервиса");
        }

        // Заглушка: обновить категорию
        public Task<ResponseData<Category>> UpdateCategoryAsync(int id, Category category)
        {
            throw new NotImplementedException("Не реализовано для Memory-сервиса");
        }

        // Заглушка: удалить категорию
        public Task<ResponseData<Category>> DeleteCategoryAsync(int id)
        {
            throw new NotImplementedException("Не реализовано для Memory-сервиса");
        }
    }
}