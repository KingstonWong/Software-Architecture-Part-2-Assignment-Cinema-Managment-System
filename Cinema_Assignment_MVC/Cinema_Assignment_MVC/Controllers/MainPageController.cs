using Microsoft.AspNetCore.Mvc;

namespace Cinema_Assignment_MVC.Controllers
{
    public class MainPageController : Controller
    {
        public IActionResult MainPage()
        {
            return View();
        }

        public IActionResult MovieDetailPage()
        {
            return View();
        }
    }
}
