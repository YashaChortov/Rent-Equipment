using Microsoft.AspNetCore.Mvc;

namespace RentEquipment.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        // Метод Invoke вызывается автоматически при обращении к компоненту
        public IViewComponentResult Invoke()
        {
            // Пока просто заглушка: 0 товаров, сумма 0
            // Позже здесь можно брать данные из сервиса/сессии
            ViewData["Total"] = 0.0m;
            ViewData["Count"] = 0;

            // По умолчанию ищется представление Default.cshtml
            return View();
        }
    }
}
