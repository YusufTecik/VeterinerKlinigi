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

        // Randevular: Admin hepsini, Veteriner kendisine alınanları, Üye kendi hayvanlarınınkini görür
        public static IQueryable<Randevu> KullaniciyaGore(this IQueryable<Randevu> sorgu, ClaimsPrincipal user)
        {
            if (user.IsInRole(SeedData.RolAdmin))
            {
                return sorgu;
            }

            string? kullaniciId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user.IsInRole(SeedData.RolVeteriner))
            {
                return sorgu.Where(r => r.Veteriner!.KullaniciId == kullaniciId);
            }
            return sorgu.Where(r => r.EvcilHayvan!.SahipId == kullaniciId);
        }

        // Hayvanı düzenleyip silebilecek kişi: sahibi veya Admin
        public static bool DuzenleyebilirMi(this ClaimsPrincipal user, EvcilHayvan hayvan)
        {
            return user.IsInRole(SeedData.RolAdmin)
                || hayvan.SahipId == user.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
