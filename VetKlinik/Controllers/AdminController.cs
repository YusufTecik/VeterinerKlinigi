using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers
{
    // Admin paneli: sistemdeki kayıtların özetini gösterir.
    // [Authorize(Roles = "Admin")] -> bu controller'a sadece Admin rolündekiler girebilir
    [Authorize(Roles = SeedData.RolAdmin)]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            // Kartlarda gösterilecek sayılar (ViewBag ile view'a gönderiyoruz)
            ViewBag.HizmetSayisi = await _context.Hizmetler.CountAsync();
            ViewBag.VeterinerSayisi = await _context.Veterinerler.CountAsync();
            ViewBag.HayvanSayisi = await _context.EvcilHayvanlar.CountAsync();
            ViewBag.BekleyenRandevu = await _context.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Bekliyor);
            ViewBag.UyeSayisi = (await _userManager.GetUsersInRoleAsync(SeedData.RolUye)).Count;

            return View();
        }
    }
}
