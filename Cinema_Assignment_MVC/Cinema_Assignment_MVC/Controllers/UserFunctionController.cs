using Microsoft.AspNetCore.Mvc;

namespace Cinema_Assignment_MVC.Controllers
{
    public class UserFunctionController : Controller
    {
        public IActionResult UserDashboardPage()
        {
            return View();
        }
        public IActionResult UserMovieDetailPage()
        {
            return View();
        }
        public IActionResult MovieBookingPage()
        {
            return View();
        }
        public IActionResult SeatBookingPage()
        {
            return View();
        }

        public IActionResult AddToCartPage()
        {
            return View();
        }

        public IActionResult CartPage()
        {
            return View();
        }

        public IActionResult HistoryPage()
        {
            return View();
        }

        public IActionResult CustomerSupportChatHubPage()
        {
            return View();
        }

        public IActionResult UserProfilePage()
        {
            return View();
        }
    }
}
