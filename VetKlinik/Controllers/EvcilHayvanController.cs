using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Models;

namespace VetKlinik.Controllers
{
    // Evcil hayvan CRUD. [Authorize] -> giriş yapmış herkes girebilir,
    // ama her sorgu KullaniciyaGore() filtresinden geçer.
    [Authorize]
    public class EvcilHayvanController : Controller
    {
        private readonly AppDbContext _context;

        public EvcilHayvanController(AppDbContext context)
        {
            _context = context;
        }

        // Giriş yapan kullanıcının Id'si
        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: /EvcilHayvan
        public async Task<IActionResult> Index()
        {
            var hayvanlar = await _context.EvcilHayvanlar
                .KullaniciyaGore(User)
                .Include(h => h.Sahip)
                .Include(h => h.AsiKayitlari)
                .OrderBy(h => h.Ad)
                .ToListAsync();

            return View(hayvanlar);
        }

        // GET: /EvcilHayvan/Details/5  (hayvan bilgisi + aşı geçmişi)
        public async Task<IActionResult> Details(int id)
        {
            var hayvan = await _context.EvcilHayvanlar
                .KullaniciyaGore(User)
                .Include(h => h.Sahip)
                .Include(h => h.AsiKayitlari)
                .FirstOrDefaultAsync(h => h.Id == id);

            // Başkasının hayvanı ise filtre yüzünden null gelir -> 404
            if (hayvan == null)
                return NotFound();

            // Muayene / randevu geçmişi
            ViewBag.Randevular = await _context.Randevular
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .Where(r => r.EvcilHayvanId == id)
                .OrderByDescending(r => r.BaslangicZamani)
                .ToListAsync();

            return View(hayvan);
        }

        // GET: /EvcilHayvan/Create  (sadece üyeler hayvan ekler)
        [Authorize(Roles = SeedData.RolUye)]
        public IActionResult Create()
        {
            return View(new EvcilHayvan { DogumTarihi = DateTime.Today.AddYears(-1) });
        }

        // POST: /EvcilHayvan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SeedData.RolUye)]
        public async Task<IActionResult> Create(EvcilHayvan hayvan)
        {
            // Sahip formdan gelmez, giriş yapan kullanıcıdır (formdan gelseydi başkası adına kayıt açılabilirdi)
            hayvan.SahipId = KullaniciId;
            ModelState.Remove(nameof(EvcilHayvan.SahipId));

            if (hayvan.DogumTarihi > DateTime.Today)
                ModelState.AddModelError(nameof(EvcilHayvan.DogumTarihi), "Doğum tarihi gelecekte olamaz.");

            if (!ModelState.IsValid)
                return View(hayvan);

            _context.EvcilHayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{hayvan.Ad} kaydedildi.";
            return RedirectToAction(nameof(Details), new { id = hayvan.Id });
        }

        // GET: /EvcilHayvan/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var hayvan = await _context.EvcilHayvanlar.KullaniciyaGore(User).FirstOrDefaultAsync(h => h.Id == id);
            if (hayvan == null || !User.DuzenleyebilirMi(hayvan))
                return NotFound();

            return View(hayvan);
        }

        // POST: /EvcilHayvan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EvcilHayvan form)
        {
            var hayvan = await _context.EvcilHayvanlar.KullaniciyaGore(User).FirstOrDefaultAsync(h => h.Id == id);
            if (hayvan == null || !User.DuzenleyebilirMi(hayvan))
                return NotFound();

            ModelState.Remove(nameof(EvcilHayvan.SahipId));
            if (form.DogumTarihi > DateTime.Today)
                ModelState.AddModelError(nameof(EvcilHayvan.DogumTarihi), "Doğum tarihi gelecekte olamaz.");

            if (!ModelState.IsValid)
            {
                form.Id = id;
                return View(form);
            }

            // Sadece formdaki alanları kopyalıyoruz; SahipId gibi alanlar değiştirilemez
            hayvan.Ad = form.Ad;
            hayvan.Tur = form.Tur;
            hayvan.Irk = form.Irk;
            hayvan.DogumTarihi = form.DogumTarihi;
            hayvan.Kilo = form.Kilo;

            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{hayvan.Ad} güncellendi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /EvcilHayvan/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var hayvan = await _context.EvcilHayvanlar.KullaniciyaGore(User).FirstOrDefaultAsync(h => h.Id == id);
            if (hayvan == null || !User.DuzenleyebilirMi(hayvan))
                return NotFound();

            return View(hayvan);
        }

        // POST: /EvcilHayvan/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hayvan = await _context.EvcilHayvanlar.KullaniciyaGore(User).FirstOrDefaultAsync(h => h.Id == id);
            if (hayvan == null || !User.DuzenleyebilirMi(hayvan))
                return NotFound();

            // Aşı kayıtları ve randevular da otomatik silinir (cascade)
            _context.EvcilHayvanlar.Remove(hayvan);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{hayvan.Ad} silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
