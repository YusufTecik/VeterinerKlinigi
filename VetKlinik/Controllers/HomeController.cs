using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;

namespace VetKlinik.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        // AppDbContext'i ASP.NET Core bize otomatik verir (Dependency Injection)
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /  veya  /Home/Index
        public async Task<IActionResult> Index()
        {
            // Ana sayfada hizmetleri listeliyoruz (veritabanı bağlantısını da test etmiş oluyoruz)
            var hizmetler = await _context.Hizmetler
                .OrderBy(h => h.Ad)
                .ToListAsync();

            return View(hizmetler);
        }

        // 404, 400 gibi durum kodları için gösterilecek sayfa
        [Route("Home/Durum/{kod:int}")]
        public IActionResult Durum(int kod)
        {
            ViewBag.Kod = kod;
            return View();
        }

        // Hata olduğunda gösterilecek sayfa
        public IActionResult Error()
        {
            return View();
        }
    }
}
