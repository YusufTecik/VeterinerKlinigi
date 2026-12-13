using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    // Veteriner hekim yönetimi (CRUD) + haftalık müsaitlik saatleri - sadece Admin
    [Authorize(Roles = SeedData.RolAdmin)]
    public class VeterinerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VeterinerController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ---------------- LİSTELEME ----------------

        // GET: /Veteriner
        public async Task<IActionResult> Index()
        {
            // Include: ilişkili tabloları da birlikte getir (hizmetler ve müsaitlikler)
            var veterinerler = await _context.Veterinerler
                .Include(v => v.Hizmetler)
                .Include(v => v.Musaitlikler)
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            return View(veterinerler);
        }

        // ---------------- EKLEME ----------------

        // GET: /Veteriner/Create
        public async Task<IActionResult> Create()
        {
            var model = new VeterinerFormViewModel
            {
                TumHizmetler = await HizmetleriGetir()
            };
            return View(model);
        }

        // POST: /Veteriner/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VeterinerFormViewModel model)
        {
            // Eklerken giriş hesabı bilgileri zorunlu
            if (string.IsNullOrWhiteSpace(model.Email))
                ModelState.AddModelError(nameof(model.Email), "Giriş e-postası zorunludur.");
            if (string.IsNullOrWhiteSpace(model.Sifre))
                ModelState.AddModelError(nameof(model.Sifre), "Giriş şifresi zorunludur.");

            if (!ModelState.IsValid)
            {
                model.TumHizmetler = await HizmetleriGetir();
                return View(model);
            }

            // 1) Veterinerin giriş yapacağı kullanıcı hesabını oluştur ve "Veteriner" rolünü ver
            var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, model.Sifre!);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                model.TumHizmetler = await HizmetleriGetir();
                return View(model);
            }
            await _userManager.AddToRoleAsync(user, SeedData.RolVeteriner);

            // 2) Veteriner kaydını oluştur ve hesaba bağla
            var veteriner = new Veteriner
            {
                AdSoyad = model.AdSoyad,
                Uzmanlik = model.Uzmanlik,
                Telefon = model.Telefon,
                KullaniciId = user.Id,
                // Seçilen hizmetleri veritabanından bulup ekle (çoka-çok ilişki)
                Hizmetler = await _context.Hizmetler
                    .Where(h => model.SecilenHizmetIdler.Contains(h.Id))
                    .ToListAsync()
            };

            _context.Veterinerler.Add(veteriner);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{veteriner.AdSoyad} eklendi. Şimdi çalışma saatlerini girin.";
            return RedirectToAction(nameof(Musaitlik), new { id = veteriner.Id });
        }

        // ---------------- DÜZENLEME ----------------

        // GET: /Veteriner/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var veteriner = await _context.Veterinerler
                .Include(v => v.Hizmetler)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (veteriner == null)
                return NotFound();

            var hesap = veteriner.KullaniciId == null ? null : await _userManager.FindByIdAsync(veteriner.KullaniciId);

            var model = new VeterinerFormViewModel
            {
                Id = veteriner.Id,
                AdSoyad = veteriner.AdSoyad,
                Uzmanlik = veteriner.Uzmanlik,
                Telefon = veteriner.Telefon,
                Email = hesap?.Email,
                SecilenHizmetIdler = veteriner.Hizmetler.Select(h => h.Id).ToList(),
                TumHizmetler = await HizmetleriGetir()
            };
            return View(model);
        }

        // POST: /Veteriner/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VeterinerFormViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                model.TumHizmetler = await HizmetleriGetir();
                return View(model);
            }

            var veteriner = await _context.Veterinerler
                .Include(v => v.Hizmetler)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (veteriner == null)
                return NotFound();

            veteriner.AdSoyad = model.AdSoyad;
            veteriner.Uzmanlik = model.Uzmanlik;
            veteriner.Telefon = model.Telefon;

            // Hizmet listesini yeniden kur: eskileri temizle, seçilenleri ekle
            veteriner.Hizmetler.Clear();
            var secilenler = await _context.Hizmetler
                .Where(h => model.SecilenHizmetIdler.Contains(h.Id))
                .ToListAsync();
            veteriner.Hizmetler.AddRange(secilenler);

            // Şifre alanı doluysa veterinerin şifresini sıfırla
            if (!string.IsNullOrWhiteSpace(model.Sifre) && veteriner.KullaniciId != null)
            {
                var hesap = await _userManager.FindByIdAsync(veteriner.KullaniciId);
                if (hesap != null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(hesap);
                    await _userManager.ResetPasswordAsync(hesap, token, model.Sifre);
                }
            }

            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{veteriner.AdSoyad} güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------- SİLME ----------------

        // GET: /Veteriner/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var veteriner = await _context.Veterinerler.FindAsync(id);
            if (veteriner == null)
                return NotFound();
            return View(veteriner);
        }

        // POST: /Veteriner/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var veteriner = await _context.Veterinerler.FindAsync(id);
            if (veteriner == null)
                return NotFound();

            if (await _context.Randevular.AnyAsync(r => r.VeterinerId == id))
            {
                TempData["Hata"] = $"{veteriner.AdSoyad} adına randevular olduğu için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _context.Veterinerler.Remove(veteriner);   // müsaitlik kayıtları da otomatik silinir (cascade)
            await _context.SaveChangesAsync();

            // Veterinerin giriş hesabını da sil
            if (veteriner.KullaniciId != null)
            {
                var hesap = await _userManager.FindByIdAsync(veteriner.KullaniciId);
                if (hesap != null)
                    await _userManager.DeleteAsync(hesap);
            }

            TempData["Basari"] = $"{veteriner.AdSoyad} silindi.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------- MÜSAİTLİK SAATLERİ ----------------

        // GET: /Veteriner/Musaitlik/5
        public async Task<IActionResult> Musaitlik(int id)
        {
            var veteriner = await _context.Veterinerler
                .Include(v => v.Musaitlikler)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (veteriner == null)
                return NotFound();

            ViewBag.Klinik = await _context.Klinikler.FindAsync(1);
            return View(veteriner);
        }

        // POST: /Veteriner/MusaitlikEkle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikEkle(int veterinerId, DayOfWeek gun, TimeSpan baslangic, TimeSpan bitis)
        {
            var klinik = await _context.Klinikler.FindAsync(1);

            // Veterinerin o günkü mevcut saatleri (çakışma kontrolü için)
            var oGunkuSaatler = await _context.VeterinerMusaitlikleri
                .Where(m => m.VeterinerId == veterinerId && m.Gun == gun)
                .ToListAsync();

            // Kural 1: bitiş başlangıçtan sonra olmalı
            if (bitis <= baslangic)
            {
                TempData["Hata"] = "Bitiş saati başlangıç saatinden sonra olmalıdır.";
            }
            // Kural 2: kliniğin çalışma saatleri dışında olamaz
            else if (klinik != null && (baslangic < klinik.AcilisSaati || bitis > klinik.KapanisSaati))
            {
                TempData["Hata"] = $"Saatler kliniğin çalışma saatleri ({klinik.AcilisSaati:hh\\:mm} - {klinik.KapanisSaati:hh\\:mm}) içinde olmalıdır.";
            }
            // Kural 3: aynı gün içinde başka bir aralıkla çakışmamalı
            // (İki aralık çakışır: yeni başlangıç < eski bitiş VE eski başlangıç < yeni bitiş)
            else if (oGunkuSaatler.Any(m => baslangic < m.BitisSaati && m.BaslangicSaati < bitis))
            {
                TempData["Hata"] = $"{Gunler.Ad(gun)} günü için girilen saatler mevcut bir aralıkla çakışıyor.";
            }
            else
            {
                _context.VeterinerMusaitlikleri.Add(new VeterinerMusaitlik
                {
                    VeterinerId = veterinerId,
                    Gun = gun,
                    BaslangicSaati = baslangic,
                    BitisSaati = bitis
                });
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{Gunler.Ad(gun)} {baslangic:hh\\:mm} - {bitis:hh\\:mm} eklendi.";
            }

            return RedirectToAction(nameof(Musaitlik), new { id = veterinerId });
        }

        // POST: /Veteriner/MusaitlikSil/7
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikSil(int id)
        {
            var musaitlik = await _context.VeterinerMusaitlikleri.FindAsync(id);
            if (musaitlik == null)
                return NotFound();

            _context.VeterinerMusaitlikleri.Remove(musaitlik);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Çalışma saati silindi.";
            return RedirectToAction(nameof(Musaitlik), new { id = musaitlik.VeterinerId });
        }

        // Yardımcı metot: formdaki checkbox listesi için tüm hizmetler
        private async Task<List<Hizmet>> HizmetleriGetir()
        {
            return await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        }
    }
}
