using System.Security.Claims;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Helpers
{
    // Yetki kontrolünü TEK YERDE yapan yardımcı metotlar.
    // Üye sadece kendi hayvanlarını görür; Admin ve Veteriner tüm hayvanları görür.
    // Tüm sorgular bu filtreden geçtiği için, adres çubuğunda id değiştirilse bile
    // başka birinin hayvanı bulunamaz (404 döner).
    public static class YetkiFiltreleri
    {
        public static IQueryable<EvcilHayvan> KullaniciyaGore(this IQueryable<EvcilHayvan> sorgu, ClaimsPrincipal user)
        {
            if (user.IsInRole(SeedData.RolAdmin) || user.IsInRole(SeedData.RolVeteriner))
            {
                return sorgu;
            }

            string? kullaniciId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return sorgu.Where(h => h.SahipId == kullaniciId);
        }

        // Hayvanı düzenleyip silebilecek kişi: sahibi veya Admin
        public static bool DuzenleyebilirMi(this ClaimsPrincipal user, EvcilHayvan hayvan)
        {
            return user.IsInRole(SeedData.RolAdmin)
                || hayvan.SahipId == user.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
