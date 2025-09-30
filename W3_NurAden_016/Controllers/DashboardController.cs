using Microsoft.AspNetCore.Mvc;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Calendar()
    {
        return View();
    }
}
