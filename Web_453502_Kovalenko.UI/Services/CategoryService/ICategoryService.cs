using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;

namespace RentEquipment.UI.Services.CategoryService
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
        Task<ResponseData<Category>> GetCategoryByIdAsync(int id);
        Task<ResponseData<Category>> CreateCategoryAsync(Category category);
        Task<ResponseData<Category>> UpdateCategoryAsync(int id, Category category);
        Task<ResponseData<Category>> DeleteCategoryAsync(int id);
    }
}

/*
using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;

namespace RentEquipment.UI.Services.CategoryService
{
    /// <summary>
    /// Сервис работы с категориями оборудования
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Получение списка всех категорий
        /// </summary>
        /// <returns>ResponseData со списком категорий</returns>
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
*/