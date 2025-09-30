using Microsoft.AspNetCore.Mvc;

namespace QuickNote.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Cek apakah sudah login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("User")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
