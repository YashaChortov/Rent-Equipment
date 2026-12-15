namespace RentEquipment.UI.Services.FileService
{
    public class LocalFileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public LocalFileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveFileAsync(IFormFile file)
        {
            // Сгенерировать имя файла
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            // Путь к папке wwwroot/Images
            var imagesPath = Path.Combine(_environment.WebRootPath, "Images");
            if (!Directory.Exists(imagesPath))
                Directory.CreateDirectory(imagesPath);

            // Полный путь к сохраняемому файлу
            var filePath = Path.Combine(imagesPath, fileName);

            // Скопировать файл в поток
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/Images/{fileName}";
        }
    }
}