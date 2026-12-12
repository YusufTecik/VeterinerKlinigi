using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers
{
    // Klinik bilgileri ve çalışma saatleri (projede tek klinik var, Id = 1)
    [Authorize(Roles = SeedData.RolAdmin)]
    public class KlinikController : Controller
    {
        private readonly AppDbContext _context;

        public KlinikController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Klinik/Edit
        public async Task<IActionResult> Edit()
        {
            var klinik = await _context.Klinikler.FindAsync(1);
            if (klinik == null)
            {
                return NotFound();
            }
            return View(klinik);
        }

        // POST: /Klinik/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Klinik klinik)
        {
            // Modeldeki etiketlerle yapılamayan özel kontrol
            if (klinik.KapanisSaati <= klinik.AcilisSaati)
            {
                ModelState.AddModelError(nameof(Klinik.KapanisSaati), "Kapanış saati açılış saatinden sonra olmalıdır.");
            }
            if (!ModelState.IsValid)
            {
                return View(klinik);
            }

            klinik.Id = 1;
            _context.Klinikler.Update(klinik);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Klinik bilgileri güncellendi.";
            return RedirectToAction("Index", "Admin");
        }
    }
}
