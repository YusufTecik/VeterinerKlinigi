using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers
{
    // Hizmet CRUD işlemleri (Create, Read, Update, Delete) - sadece Admin
    [Authorize(Roles = SeedData.RolAdmin)]
    public class HizmetController : Controller
    {
        private readonly AppDbContext _context;

        public HizmetController(AppDbContext context)
        {
            _context = context;
        }

        // READ - GET: /Hizmet
        public async Task<IActionResult> Index()
        {
            var hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
            return View(hizmetler);
        }

        // CREATE - GET: /Hizmet/Create  (boş formu göster)
        public IActionResult Create()
        {
            return View(new Hizmet { SureDakika = 30 });
        }

        // CREATE - POST: /Hizmet/Create  (formdan gelen veriyi kaydet)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hizmet hizmet)
        {
            if (!ModelState.IsValid)
            {
                return View(hizmet);   // Hatalı alan varsa formu hatalarla geri göster
            }

            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"\"{hizmet.Ad}\" hizmeti eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE - GET: /Hizmet/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }
            return View(hizmet);
        }

        // UPDATE - POST: /Hizmet/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Hizmet hizmet)
        {
            if (id != hizmet.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(hizmet);
            }

            _context.Hizmetler.Update(hizmet);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"\"{hizmet.Ad}\" hizmeti güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE - GET: /Hizmet/Delete/5  (silme onay sayfası)
        public async Task<IActionResult> Delete(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }
            return View(hizmet);
        }

        // DELETE - POST: /Hizmet/Delete/5  (gerçekten sil)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }

            // Bu hizmete ait randevu varsa silmeye izin verme (geçmiş kayıtlar bozulmasın)
            bool randevusuVar = await _context.Randevular.AnyAsync(r => r.HizmetId == id);
            if (randevusuVar)
            {
                TempData["Hata"] = $"\"{hizmet.Ad}\" hizmetine ait randevular olduğu için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _context.Hizmetler.Remove(hizmet);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"\"{hizmet.Ad}\" hizmeti silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
