using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;

namespace RentEquipment.UI.Services.ProductService
{
    /// <summary>
    /// Сервис работы с оборудованием
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Получение списка оборудования с фильтром по категории и разбиением на страницы
        /// </summary>
        /// <param name="categoryNormalizedName">NormalizedName категории для фильтра (null — все категории)</param>
        /// <param name="pageNo">Номер страницы (с 1)</param>
        Task<ResponseData<ListModel<Equipment>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1);

        /// <summary>Поиск объекта по Id</summary>
        Task<ResponseData<Equipment>> GetProductByIdAsync(int id);

        /// <summary>Обновление объекта</summary>
        Task UpdateProductAsync(int id, Equipment product, IFormFile? formFile);

        /// <summary>Удаление объекта</summary>
        Task DeleteProductAsync(int id);

        /// <summary>Создание объекта</summary>
        Task<ResponseData<Equipment>> CreateProductAsync(Equipment product, IFormFile? formFile);
    }
}