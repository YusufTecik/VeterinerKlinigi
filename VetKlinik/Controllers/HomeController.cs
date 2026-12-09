using Microsoft.AspNetCore.Mvc;

namespace VetKlinik.Controllers
{
    public class HomeController : Controller
    {
        // GET: /  veya  /Home/Index
        public IActionResult Index()
        {
            return View();
        }

        // Hata olduğunda gösterilecek sayfa
        public IActionResult Error()
        {
            return View();
        }
    }
}
