using Microsoft.AspNetCore.Mvc;

namespace DestinationVerse.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
