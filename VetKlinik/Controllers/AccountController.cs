using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    // Üye olma, giriş ve çıkış işlemleri
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;      // kullanıcı oluşturma, rol atama
        private readonly SignInManager<IdentityUser> _signInManager;  // giriş / çıkış

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Sunucu tarafı doğrulama: formdaki kurallar sağlanmadıysa formu geri göster
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Sifre);

            if (result.Succeeded)
            {
                // Kayıt olan herkes "Uye" (hayvan sahibi) rolünü alır
                await _userManager.AddToRoleAsync(user, SeedData.RolUye);
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            // Hata varsa (ör. e-posta zaten kayıtlı) forma ekle
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // Sadece kendi sitemizin adresine yönlendir (güvenlik)
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // Yetkisi olmayan bir sayfaya girilmeye çalışılınca buraya gelinir
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
