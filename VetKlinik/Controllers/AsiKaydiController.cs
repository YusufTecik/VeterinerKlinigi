using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Models;

namespace VetKlinik.Controllers
{
    // Aşı kaydı CRUD. Aşı kaydı her zaman bir hayvana bağlı olduğu için
    // yetki kontrolü hayvan üzerinden yapılır (KullaniciyaGore filtresi).
    [Authorize]
    public class AsiKaydiController : Controller
    {
        private readonly AppDbContext _context;

        public AsiKaydiController(AppDbContext context)
        {
            _context = context;
        }

        // Kullanıcının erişebildiği bir hayvanı getirir, yoksa null
        private Task<EvcilHayvan?> HayvaniGetir(int hayvanId)
        {
            return _context.EvcilHayvanlar.KullaniciyaGore(User).FirstOrDefaultAsync(h => h.Id == hayvanId);
        }

        // Kullanıcının erişebildiği bir aşı kaydını (hayvanıyla birlikte) getirir, yoksa null
        private Task<AsiKaydi?> AsiyiGetir(int id)
        {
            var erisilebilirHayvanlar = _context.EvcilHayvanlar.KullaniciyaGore(User).Select(h => h.Id);
            return _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == id && erisilebilirHayvanlar.Contains(a.EvcilHayvanId));
        }

        // Tarih kuralları (sunucu tarafı)
        private void TarihleriKontrolEt(AsiKaydi asi)
        {
            if (asi.YapildigiTarih > DateTime.Today)
                ModelState.AddModelError(nameof(AsiKaydi.YapildigiTarih), "Aşı tarihi gelecekte olamaz.");
            if (asi.SonrakiDozTarihi != null && asi.SonrakiDozTarihi <= asi.YapildigiTarih)
                ModelState.AddModelError(nameof(AsiKaydi.SonrakiDozTarihi), "Sonraki doz, aşı tarihinden sonra olmalıdır.");
        }

        // GET: /AsiKaydi/Create?hayvanId=5
        public async Task<IActionResult> Create(int hayvanId)
        {
            var hayvan = await HayvaniGetir(hayvanId);
            if (hayvan == null)
                return NotFound();

            ViewBag.HayvanAdi = hayvan.Ad;
            return View(new AsiKaydi { EvcilHayvanId = hayvanId, YapildigiTarih = DateTime.Today });
        }

        // POST: /AsiKaydi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AsiKaydi asi)
        {
            var hayvan = await HayvaniGetir(asi.EvcilHayvanId);
            if (hayvan == null)
                return NotFound();

            TarihleriKontrolEt(asi);
            if (!ModelState.IsValid)
            {
                ViewBag.HayvanAdi = hayvan.Ad;
                return View(asi);
            }

            _context.AsiKayitlari.Add(asi);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{asi.AsiAdi} aşısı eklendi.";
            return RedirectToAction("Details", "EvcilHayvan", new { id = asi.EvcilHayvanId });
        }

        // GET: /AsiKaydi/Edit/3
        public async Task<IActionResult> Edit(int id)
        {
            var asi = await AsiyiGetir(id);
            if (asi == null)
                return NotFound();

            ViewBag.HayvanAdi = asi.EvcilHayvan!.Ad;
            return View(asi);
        }

        // POST: /AsiKaydi/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AsiKaydi form)
        {
            var asi = await AsiyiGetir(id);
            if (asi == null)
                return NotFound();

            TarihleriKontrolEt(form);
            if (!ModelState.IsValid)
            {
                ViewBag.HayvanAdi = asi.EvcilHayvan!.Ad;
                form.Id = id;
                form.EvcilHayvanId = asi.EvcilHayvanId;
                return View(form);
            }

            asi.AsiAdi = form.AsiAdi;
            asi.YapildigiTarih = form.YapildigiTarih;
            asi.SonrakiDozTarihi = form.SonrakiDozTarihi;
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{asi.AsiAdi} aşısı güncellendi.";
            return RedirectToAction("Details", "EvcilHayvan", new { id = asi.EvcilHayvanId });
        }

        // GET: /AsiKaydi/Delete/3
        public async Task<IActionResult> Delete(int id)
        {
            var asi = await AsiyiGetir(id);
            if (asi == null)
                return NotFound();

            return View(asi);
        }

        // POST: /AsiKaydi/Delete/3
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asi = await AsiyiGetir(id);
            if (asi == null)
                return NotFound();

            int hayvanId = asi.EvcilHayvanId;
            _context.AsiKayitlari.Remove(asi);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{asi.AsiAdi} aşı kaydı silindi.";
            return RedirectToAction("Details", "EvcilHayvan", new { id = hayvanId });
        }
    }
}
