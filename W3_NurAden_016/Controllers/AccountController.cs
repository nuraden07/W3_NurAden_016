using Microsoft.AspNetCore.Mvc;
using QuickNote.Models;

namespace QuickNote.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            // Kalau sudah login langsung ke Home
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("User")))
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Email == "admin@example.com" && model.Password == "12345")
                {
                    HttpContext.Session.SetString("User", model.Email);
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "Email atau Password salah!";
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult RecoverPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RecoverPassword(string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Password dan Confirm Password tidak sama!";
                return View();
            }

            // Simulasi update password (belum pakai database)
            TempData["Message"] = "Password berhasil diubah. Silakan login dengan password baru.";
            return RedirectToAction("Login");
        }

    }
}
