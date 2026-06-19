using Microsoft.AspNetCore.Mvc;

namespace Cinema_Assignment_MVC.Controllers
{
    public class AuthTokenController : Controller
    {
        public IActionResult SignUpPage()
        {
            return View();
        }

        public IActionResult LoginPage()
        {
            return View();
        }
    }
}
