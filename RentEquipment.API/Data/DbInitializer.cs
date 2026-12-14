using RentEquipment.Domain.Entities;

namespace RentEquipment.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (context.Categories.Any()) return;

            var categories = new List<Category>
            {
                new() { Name = "Дрели",        NormalizedName = "drills" },
                new() { Name = "Перфораторы",  NormalizedName = "hammers" },
                new() { Name = "Шлифмашины",   NormalizedName = "grinders" },
                new() { Name = "Генераторы",   NormalizedName = "generators" },
                new() { Name = "Компрессоры",  NormalizedName = "compressors" },
                new() { Name = "Сварочное",    NormalizedName = "welding" },
                new() { Name = "Для сертификации", NormalizedName = "certification" }
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            var equipment = new List<Equipment>
            {
                new() {
                    Name = "Дрель ударная Makita HP1630",
                    Description = "Мощность 710 Вт, патрон 13 мм",
                    Price = 15.50m,
                    CategoryId = categories.First(c => c.NormalizedName == "drills").Id,
                    Image = "https://localhost:7002/Images/drill-makita.jpg",
                    MimeType = "image/jpeg"
                },
                new() {
                    Name = "Перфоратор Bosch GBH 2-26",
                    Description = "Мощность 800 Вт, SDS-plus",
                    Price = 22.00m,
                    CategoryId = categories.First(c => c.NormalizedName == "hammers").Id,
                    Image = "https://localhost:7002/Images/perforator-bosch.jpg",
                    MimeType = "image/jpeg"
                },
                new() {
                    Name = "Шлифмашина DeWalt",
                    Description = "Диск 125 мм, 900 Вт",
                    Price = 18.75m,
                    CategoryId = categories.First(c => c.NormalizedName == "grinders").Id,
                    Image = "https://localhost:7002/Images/grinder-dewalt.jpg",
                    MimeType = "image/jpeg"
                },
                new() {
                    Name = "Генератор бензиновый 2 кВт",
                    Description = "220 В, бак 15 л",
                    Price = 45.00m,
                    CategoryId = categories.First(c => c.NormalizedName == "generators").Id,
                    Image = "https://localhost:7002/Images/generator.jpg",
                    MimeType = "image/jpeg"
                },
                new() {
                    Name = "Компрессор поршневой 50 л",
                    Description = "8 бар, 2 цилиндра",
                    Price = 30.00m,
                    CategoryId = categories.First(c => c.NormalizedName == "compressors").Id,
                    Image = "https://localhost:7002/Images/compressor.jpg",
                    MimeType = "image/jpeg"
                },
                new() {
                    Name = "Сварочный инвертор Ресанта",
                    Description = "200 А, MMA",
                    Price = 25.00m,
                    CategoryId = categories.First(c => c.NormalizedName == "welding").Id,
                    Image = "https://localhost:7002/Images/welding.jpg",
                    MimeType = "image/jpeg"
                }
            };
            context.Equipments.AddRange(equipment);
            await context.SaveChangesAsync();
        }
    }
}