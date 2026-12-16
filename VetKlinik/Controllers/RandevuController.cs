using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly AppDbContext _context;
        private readonly RandevuService _randevuService;   // iş kuralları burada

        public RandevuController(AppDbContext context, RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: /Randevu?durum=Bekliyor  (rolüne göre: Üye kendi, Veteriner kendisine alınan, Admin hepsi)
        public async Task<IActionResult> Index(RandevuDurumu? durum)
        {
            var sorgu = _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .AsQueryable();

            // LINQ: duruma göre filtreleme (seçildiyse)
            if (durum != null)
                sorgu = sorgu.Where(r => r.Durum == durum);

            ViewBag.Durum = durum;
            var randevular = await sorgu.OrderByDescending(r => r.BaslangicZamani).ToListAsync();
            return View(randevular);
        }

        // GET: /Randevu/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var randevu = await _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
                return NotFound();

            return View(randevu);
        }

        // GET: /Randevu/Create?hayvanId=1&hizmetId=2&tarih=2026-12-15
        // Parametreler doluysa o günün uygun saatleri de listelenir
        [Authorize(Roles = SeedData.RolUye)]
        public async Task<IActionResult> Create(int? hayvanId, int? hizmetId, DateTime? tarih)
        {
            var model = new RandevuOlusturViewModel
            {
                HayvanId = hayvanId,
                HizmetId = hizmetId,
                Tarih = tarih ?? DateTime.Today
            };
            await FormuDoldur(model);

            if (model.Hayvanlar.Count == 0)
            {
                TempData["Hata"] = "Randevu almak için önce bir evcil hayvan eklemelisiniz.";
                return RedirectToAction("Create", "EvcilHayvan");
            }

            return View(model);
        }

        // POST: /Randevu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SeedData.RolUye)]
        public async Task<IActionResult> Create(RandevuOlusturViewModel model)
        {
            if (model.HayvanId == null) ModelState.AddModelError(nameof(model.HayvanId), "Evcil hayvan seçin.");
            if (model.HizmetId == null) ModelState.AddModelError(nameof(model.HizmetId), "Hizmet seçin.");
            if (model.Tarih == null) ModelState.AddModelError(nameof(model.Tarih), "Tarih seçin.");
            if (model.VeterinerId == null) ModelState.AddModelError(nameof(model.VeterinerId), "Veteriner seçin.");
            if (model.Saat == null) ModelState.AddModelError(nameof(model.Saat), "Saat seçin.");

            if (ModelState.IsValid)
            {
                var baslangic = model.Tarih!.Value.Date + model.Saat!.Value;

                // Tüm kontroller (müsaitlik, çakışma, hizmet süresi...) serviste yapılır
                var sonuc = await _randevuService.RandevuOlustur(
                    KullaniciId, model.HayvanId!.Value, model.HizmetId!.Value, model.VeterinerId!.Value, baslangic);

                if (sonuc.Basarili)
                {
                    TempData["Basari"] = sonuc.Mesaj;
                    return RedirectToAction(nameof(Details), new { id = sonuc.Randevu!.Id });
                }

                // Uygun değilse kullanıcıyı nedeniyle birlikte uyar
                ModelState.AddModelError("", sonuc.Mesaj);
            }

            await FormuDoldur(model);
            return View(model);
        }

        // ---------------- ONAY / RED (Admin veya randevunun veterineri) ----------------

        // POST: /Randevu/Onayla/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SeedData.RolAdmin + "," + SeedData.RolVeteriner)]
        public Task<IActionResult> Onayla(int id) => DurumuDegistir(id, RandevuDurumu.Onaylandi);

        // POST: /Randevu/Reddet/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SeedData.RolAdmin + "," + SeedData.RolVeteriner)]
        public Task<IActionResult> Reddet(int id) => DurumuDegistir(id, RandevuDurumu.Reddedildi);

        private async Task<IActionResult> DurumuDegistir(int id, RandevuDurumu yeniDurum)
        {
            // KullaniciyaGore: veteriner sadece kendisine alınan randevuyu bulabilir
            var randevu = await _context.Randevular.KullaniciyaGore(User).FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null)
                return NotFound();

            var sonuc = await _randevuService.DurumDegistir(randevu, yeniDurum);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Details), new { id });
        }

        // ---------------- MUAYENE NOTU (Admin veya randevunun veterineri) ----------------

        // GET: /Randevu/MuayeneNotu/5
        [Authorize(Roles = SeedData.RolAdmin + "," + SeedData.RolVeteriner)]
        public async Task<IActionResult> MuayeneNotu(int id)
        {
            var randevu = await _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null)
                return NotFound();

            return View(randevu);
        }

        // POST: /Randevu/MuayeneNotu/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SeedData.RolAdmin + "," + SeedData.RolVeteriner)]
        public async Task<IActionResult> MuayeneNotu(int id, string muayeneNotu)
        {
            var randevu = await _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null)
                return NotFound();

            var sonuc = await _randevuService.MuayeneyiTamamla(randevu, muayeneNotu);
            if (!sonuc.Basarili)
            {
                ModelState.AddModelError("", sonuc.Mesaj);
                randevu.MuayeneNotu = muayeneNotu;
                return View(randevu);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Details), new { id });
        }

        // ---------------- YENİDEN PLANLAMA (UPDATE) ----------------

        // GET: /Randevu/Edit/5?tarih=2026-12-16
        public async Task<IActionResult> Edit(int id, DateTime? tarih)
        {
            var randevu = await DegistirilebilirRandevu(id);
            if (randevu == null)
                return NotFound();

            var model = new RandevuDuzenleViewModel
            {
                RandevuId = id,
                Tarih = tarih ?? randevu.BaslangicZamani.Date,
                VeterinerId = randevu.VeterinerId,
                Saat = randevu.BaslangicZamani.TimeOfDay
            };
            await DuzenleFormunuDoldur(model, randevu);
            return View(model);
        }

        // POST: /Randevu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RandevuDuzenleViewModel model)
        {
            var randevu = await DegistirilebilirRandevu(id);
            if (randevu == null)
                return NotFound();

            if (model.Tarih == null) ModelState.AddModelError(nameof(model.Tarih), "Tarih seçin.");
            if (model.VeterinerId == null) ModelState.AddModelError(nameof(model.VeterinerId), "Veteriner seçin.");
            if (model.Saat == null) ModelState.AddModelError(nameof(model.Saat), "Saat seçin.");

            if (ModelState.IsValid)
            {
                var baslangic = model.Tarih!.Value.Date + model.Saat!.Value;
                var sonuc = await _randevuService.RandevuGuncelle(randevu, model.VeterinerId!.Value, baslangic);
                if (sonuc.Basarili)
                {
                    TempData["Basari"] = sonuc.Mesaj;
                    return RedirectToAction(nameof(Details), new { id });
                }
                ModelState.AddModelError("", sonuc.Mesaj);
            }

            model.RandevuId = id;
            await DuzenleFormunuDoldur(model, randevu);
            return View(model);
        }

        // Üye: kendi hayvanının, gelecekteki ve bekleyen/onaylı randevusu. Admin: tamamlanmamış her randevu.
        private async Task<Randevu?> DegistirilebilirRandevu(int id)
        {
            var randevu = await _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null || User.IsInRole(SeedData.RolVeteriner))
                return null;
            if (randevu.Durum == RandevuDurumu.Tamamlandi || randevu.Durum == RandevuDurumu.Reddedildi)
                return null;
            if (!User.IsInRole(SeedData.RolAdmin) && randevu.BaslangicZamani <= DateTime.Now)
                return null;

            return randevu;
        }

        private async Task DuzenleFormunuDoldur(RandevuDuzenleViewModel model, Randevu randevu)
        {
            model.Randevu = randevu;
            model.Veterinerler = await _context.Veterinerler
                .Where(v => v.Hizmetler.Any(h => h.Id == randevu.HizmetId))
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();
            if (model.Tarih != null)
                model.UygunSaatler = await _randevuService.UygunSaatleriGetir(
                    randevu.HizmetId, model.Tarih.Value, haricRandevuId: randevu.Id);
        }

        // ---------------- İPTAL (DELETE) ----------------

        // GET: /Randevu/Delete/5  (randevu iptali)
        public async Task<IActionResult> Delete(int id)
        {
            var randevu = await IptalEdilebilirRandevu(id);
            if (randevu == null)
                return NotFound();

            return View(randevu);
        }

        // POST: /Randevu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var randevu = await IptalEdilebilirRandevu(id);
            if (randevu == null)
                return NotFound();

            _context.Randevular.Remove(randevu);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Randevu iptal edildi.";
            return RedirectToAction(nameof(Index));
        }

        // Üye: kendi hayvanının, henüz tamamlanmamış gelecekteki randevusunu iptal edebilir. Admin: hepsini.
        private async Task<Randevu?> IptalEdilebilirRandevu(int id)
        {
            var randevu = await _context.Randevular
                .KullaniciyaGore(User)
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
                return null;
            if (User.IsInRole(SeedData.RolAdmin))
                return randevu;
            if (User.IsInRole(SeedData.RolUye) &&
                randevu.Durum != RandevuDurumu.Tamamlandi &&
                randevu.BaslangicZamani > DateTime.Now)
                return randevu;

            return null;
        }

        // Formdaki açılır menüleri ve (seçim yapıldıysa) uygun saatleri doldurur
        private async Task FormuDoldur(RandevuOlusturViewModel model)
        {
            model.Hayvanlar = await _context.EvcilHayvanlar
                .Where(h => h.SahipId == KullaniciId)
                .OrderBy(h => h.Ad)
                .ToListAsync();

            model.Hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();

            if (model.HizmetId != null)
            {
                // LINQ: sadece seçilen hizmeti verebilen veterinerler
                model.Veterinerler = await _context.Veterinerler
                    .Where(v => v.Hizmetler.Any(h => h.Id == model.HizmetId))
                    .OrderBy(v => v.AdSoyad)
                    .ToListAsync();

                if (model.Tarih != null)
                    model.UygunSaatler = await _randevuService.UygunSaatleriGetir(model.HizmetId.Value, model.Tarih.Value);
            }
        }
    }
}
