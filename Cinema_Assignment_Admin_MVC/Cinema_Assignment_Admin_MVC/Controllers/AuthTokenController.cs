using Microsoft.AspNetCore.Mvc;

namespace Cinema_Assignment_Admin_MVC.Controllers
{
    public class AuthTokenController : Controller
    {
        public IActionResult LoginPage()
        {
            return View();
        }
    }
}
