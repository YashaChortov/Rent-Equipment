using RentEquipment.Domain.Entities;
using RentEquipment.Domain.Models;
using RentEquipment.UI.Services.CategoryService;

namespace RentEquipment.UI.Services.ProductService
{
    public class MemoryProductService : IProductService
    {
        private List<Equipment> _equipments;
        private List<Category> _categories;
        private readonly int _itemsPerPage;

        public MemoryProductService(IConfiguration config, ICategoryService categoryService)
        {
            _itemsPerPage = config.GetValue<int>("ItemsPerPage", 3);

            _categories = categoryService.GetCategoryListAsync().Result.Data
                          ?? new List<Category>();

            SetupData();
        }

        /// <summary>
        /// Инициализация списка оборудования (в памяти).
        /// Изображения лежат в wwwroot/Images.
        /// </summary>
        private void SetupData()
        {
            _equipments = new List<Equipment>
            {
                new Equipment
                {
                    Id = 1,
                    Name = "Дрель ударная Makita HP1630",
                    Description = "Мощность 710 Вт, патрон 13 мм",
                    Price = 15.50m,
                    CategoryId = _categories.Find(c => c.NormalizedName == "drills")!.Id,
                    Category   = _categories.Find(c => c.NormalizedName == "drills"),
                    Image = "Images/drill-makita.jpg",
                    MimeType = "image/jpeg"
                },
                new Equipment
                {
                    Id = 2,
                    Name = "Перфоратор Bosch GBH 2-26",
                    Description = "Мощность 800 Вт, SDS-plus",
                    Price = 22.00m,
                    CategoryId = _categories.Find(c => c.NormalizedName == "hammers")!.Id,
                    Category   = _categories.Find(c => c.NormalizedName == "hammers"),
                    Image = "Images/perforator-bosch.jpg",
                    MimeType = "image/jpeg"
                },
                new Equipment
                {
                    Id = 3,
                    Name = "Шлифмашина угловая DeWalt",
                    Description = "Диск 125 мм, 900 Вт",
                    Price = 18.75m,
                    CategoryId = _categories.Find(c => c.NormalizedName == "grinders")!.Id,
                    Category   = _categories.Find(c => c.NormalizedName == "grinders"),
                    Image = "Images/grinder-dewalt.jpg",
                    MimeType = "image/jpeg"
                },
                new Equipment
                {
                    Id = 4,
                    Name = "Генератор бензиновый 2 кВт",
                    Description = "220 В, бак 15 л",
                    Price = 45.00m,
                    CategoryId = _categories.Find(c => c.NormalizedName == "generators")!.Id,
                    Category   = _categories.Find(c => c.NormalizedName == "generators"),
                    Image = "Images/generator.jpg",
                    MimeType = "image/jpeg"
                },
                new Equipment
                {
                    Id = 5,
                    Name = "Компрессор поршневой 50 л",
                    Description = "8 бар, 2 цилиндра",
                    Price = 30.00m,
                    CategoryId = _categories.Find(c => c.NormalizedName == "compressors")!.Id,
                    Category   = _categories.Find(c => c.NormalizedName == "compressors"),
                    Image = "Images/compressor.jpg",
                    MimeType = "image/jpeg"
                },
                new Equipment
                {
                    Id = 6,
                    Name = "Сварочный инвертор Ресанта",
                    Description = "200 А, MMA, ручная дуговая сварка",
                    Price = 25.00m,
                    CategoryId = _categories.Find(c => c.NormalizedName == "welding")!.Id,
                    Category   = _categories.Find(c => c.NormalizedName == "welding"),
                    Image = "Images/welding.jpg",
                    MimeType = "image/jpeg"
                }
            };
        }

        public Task<ResponseData<ListModel<Equipment>>> GetProductListAsync(
        string? categoryNormalizedName, int pageNo = 1)
        {
            // 1. Фильтр по категории
            var query = _equipments
                .Where(d => categoryNormalizedName == null ||
                            d.Category!.NormalizedName.Equals(categoryNormalizedName))
                .ToList();

            // 2. Общее количество страниц
            var totalPages = (int)Math.Ceiling(query.Count / (double)_itemsPerPage);
            if (totalPages == 0) totalPages = 1;

            // 3. Коррекция номера страницы (на случай выхода за границы)
            if (pageNo < 1) pageNo = 1;
            if (pageNo > totalPages) pageNo = totalPages;

            // 4. Выборка нужной страницы
            var items = query
                .Skip((pageNo - 1) * _itemsPerPage)
                .Take(_itemsPerPage)
                .ToList();

            var listModel = new ListModel<Equipment>
            {
                Items = items,
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            return Task.FromResult(ResponseData<ListModel<Equipment>>.Success(listModel));
        }

        public Task<ResponseData<Equipment>> GetProductByIdAsync(int id)
            => throw new NotImplementedException();

        public Task UpdateProductAsync(int id, Equipment product, IFormFile? formFile)
            => throw new NotImplementedException();

        public Task DeleteProductAsync(int id)
            => throw new NotImplementedException();

        public Task<ResponseData<Equipment>> CreateProductAsync(Equipment product, IFormFile? formFile)
            => throw new NotImplementedException();
    }
}