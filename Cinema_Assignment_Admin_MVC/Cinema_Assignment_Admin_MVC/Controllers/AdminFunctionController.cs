using Microsoft.AspNetCore.Mvc;

namespace Cinema_Assignment_Admin_MVC.Controllers
{
    public class AdminFunctionController : Controller
    {
        public IActionResult AdminDashboardPage()
        {
            return View();
        }

        public IActionResult ManageMoviePage()
        {
            return View();
        }

        public IActionResult ManageSchedulePage()
        {
            return View();
        }

        public IActionResult ManageRoomTypePage()
        {
            return View();
        }

        public IActionResult ManageUserPage()
        {
            return View();
        }

        public IActionResult AdminSupportChatHubPage()
        {
            return View();
        }
    }
}
