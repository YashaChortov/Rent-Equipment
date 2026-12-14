using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RentEquipment.UI.Controllers
{
    // Класс элемента списка
    public class ListDemo
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // c. Передача текста через ViewData
            ViewData["Title"] = "Лабораторная работа №2";

            // d. Формируем данные для выпадающего списка
            var items = new List<ListDemo>
            {
                new ListDemo { Id = 1, Name = "Выбор 1" },
                new ListDemo { Id = 2, Name = "Выбор 2" },
                new ListDemo { Id = 3, Name = "Выбор 3" }
            };

            // Передаём список представлению как модель.
            // SelectList(dataSource, valueField, textField)
            //   Id   -> попадёт в value элемента <option>
            //   Name -> отобразится как текст
            return View(items);
        }
    }
}
