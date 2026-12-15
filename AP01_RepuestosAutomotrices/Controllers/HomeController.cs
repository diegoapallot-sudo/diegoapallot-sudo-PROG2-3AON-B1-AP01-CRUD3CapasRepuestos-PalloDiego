
using Microsoft.AspNetCore.Mvc;

namespace AP01_RepuestosAutomotrices.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Repuesto");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
