using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Services;

namespace VetKlinik.Mcp
{
    // MCP SUNUCUSUNUN ARAÇLARI
    // Yapay zekâ asistanı (Claude Desktop, VS Code, MCP Inspector...) bu metotları "araç" olarak çağırır.
    // [Description] metinleri asistana aracın ne işe yaradığını anlatır.
    // Tüm iş kuralları MVC ve REST API ile aynı yerden gelir: RandevuService ve KullaniciyaGore filtresi.
    // Metot parametrelerindeki AppDbContext, RandevuService gibi servisler otomatik (DI ile) verilir;
    // asistan sadece [Description] yazan parametreleri doldurur.
    [McpServerToolType]
    public static class VetKlinikAraclari
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        // MCP isteğini gönderen kullanıcı (Basic kimlik doğrulamasından gelir)
        private static ClaimsPrincipal Kullanici(IHttpContextAccessor http) => http.HttpContext!.User;

        // ---------------- 1) HİZMET LİSTESİ (okuma) ----------------
        [McpServerTool(Name = "hizmetler"), Description("Klinikte verilen hizmetleri id, süre ve ücretleriyle listeler. Diğer araçlarda hizmetId gerektiğinde önce bunu çağır.")]
        public static async Task<string> Hizmetler(AppDbContext context)
        {
            var hizmetler = await context.Hizmetler
                .Include(h => h.Veterinerler)
                .OrderBy(h => h.Ad)
                .ToListAsync();

            var sb = new StringBuilder("Hizmetler:\n");
            foreach (var h in hizmetler)
            {
                string hekimler = h.Veterinerler.Any() ? string.Join(", ", h.Veterinerler.Select(v => v.AdSoyad)) : "hekim yok";
                sb.AppendLine($"- [hizmetId={h.Id}] {h.Ad}: {h.SureDakika} dk, {h.Ucret.ToString("N0", Tr)} TL ({hekimler})");
            }
            return sb.ToString();
        }

        // ---------------- 2) UYGUN SAATLER (okuma) ----------------
        [McpServerTool(Name = "uygun_saatler"), Description("Verilen tarihte, verilen hizmet için boş olan veteriner hekimleri ve saatleri listeler.")]
        public static async Task<string> UygunSaatler(
            RandevuService randevuService,
            AppDbContext context,
            [Description("Hizmetin id'si (hizmetler aracından öğrenilebilir)")] int hizmetId,
            [Description("Tarih, yyyy-MM-dd biçiminde. Örnek: 2026-12-21")] string tarih)
        {
            if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
                return "Tarih yyyy-MM-dd biçiminde olmalı (örnek: 2026-12-21).";

            var hizmet = await context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
                return $"{hizmetId} numaralı hizmet bulunamadı. Önce 'hizmetler' aracıyla id'leri öğren.";

            var saatler = await randevuService.UygunSaatleriGetir(hizmetId, gun);
            if (!saatler.Any())
                return $"{gun.ToString("dd MMMM yyyy dddd", Tr)} günü {hizmet.Ad} için boş saat yok.";

            var sb = new StringBuilder($"{gun.ToString("dd MMMM yyyy dddd", Tr)} - {hizmet.Ad} ({hizmet.SureDakika} dk) için boş saatler:\n");
            foreach (var grup in saatler.GroupBy(s => new { s.VeterinerId, s.VeterinerAdi }))
            {
                sb.AppendLine($"- [veterinerId={grup.Key.VeterinerId}] {grup.Key.VeterinerAdi}: " +
                              string.Join(", ", grup.Select(s => s.Baslangic.ToString("HH:mm"))));
            }
            return sb.ToString();
        }

        // ---------------- 3) AŞI TAKVİMİ (okuma, sadece kullanıcının kendi hayvanı) ----------------
        [McpServerTool(Name = "asi_takvimi"), Description("Kullanıcının evcil hayvanının geçmiş ve yaklaşan aşılarını döner. Örnek soru: 'Pamuk'un bir sonraki aşısı ne zaman?'")]
        public static async Task<string> AsiTakvimi(
            AppDbContext context,
            IHttpContextAccessor http,
            [Description("Evcil hayvanın adı, örnek: Pamuk")] string hayvanAdi)
        {
            var bugun = DateTime.Today;

            // KullaniciyaGore: üye sadece kendi hayvanlarını bulabilir
            var hayvanlar = await context.EvcilHayvanlar
                .KullaniciyaGore(Kullanici(http))
                .Include(h => h.AsiKayitlari)
                .ToListAsync();

            var hayvan = hayvanlar.FirstOrDefault(h => string.Equals(h.Ad, hayvanAdi.Trim(), StringComparison.CurrentCultureIgnoreCase));
            if (hayvan == null)
            {
                return hayvanlar.Any()
                    ? $"'{hayvanAdi}' adında bir evcil hayvanınız bulunamadı. Kayıtlı hayvanlarınız: {string.Join(", ", hayvanlar.Select(h => h.Ad))}."
                    : "Kayıtlı bir evcil hayvanınız yok.";
            }

            var sb = new StringBuilder($"{hayvan.Ad} ({hayvan.Tur}) aşı takvimi:\n");

            var yaklasan = hayvan.AsiKayitlari
                .Where(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToList();
            sb.AppendLine("Yaklaşan aşılar:");
            if (!yaklasan.Any()) sb.AppendLine("- yok");
            foreach (var a in yaklasan)
            {
                int kalan = (a.SonrakiDozTarihi!.Value - bugun).Days;
                sb.AppendLine($"- {a.AsiAdi}: {a.SonrakiDozTarihi.Value.ToString("dd MMMM yyyy", Tr)} ({kalan} gün sonra)");
            }

            sb.AppendLine("Geçmiş aşılar:");
            if (!hayvan.AsiKayitlari.Any()) sb.AppendLine("- yok");
            foreach (var a in hayvan.AsiKayitlari.OrderByDescending(a => a.YapildigiTarih))
                sb.AppendLine($"- {a.AsiAdi}: {a.YapildigiTarih.ToString("dd.MM.yyyy", Tr)}");

            return sb.ToString();
        }

        // ---------------- 4) RANDEVULARIM (okuma) ----------------
        [McpServerTool(Name = "randevularim"), Description("Kullanıcının bugünden sonraki randevularını ve durumlarını listeler.")]
        public static async Task<string> Randevularim(AppDbContext context, IHttpContextAccessor http)
        {
            var randevular = await context.Randevular
                .KullaniciyaGore(Kullanici(http))
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .Where(r => r.BaslangicZamani >= DateTime.Today)
                .OrderBy(r => r.BaslangicZamani)
                .ToListAsync();

            if (!randevular.Any())
                return "Yaklaşan randevunuz yok.";

            var sb = new StringBuilder("Yaklaşan randevular:\n");
            foreach (var r in randevular)
                sb.AppendLine($"- #{r.Id} {r.BaslangicZamani.ToString("dd.MM.yyyy HH:mm", Tr)} {r.EvcilHayvan?.Ad} - {r.Hizmet?.Ad} - {r.Veteriner?.AdSoyad} [{DurumGorunumu.Ad(r.Durum)}]");
            return sb.ToString();
        }

        // ---------------- 5) RANDEVU OLUŞTUR (VERİ YAZAN ARAÇ) ----------------
        [McpServerTool(Name = "randevu_olustur"), Description("Kullanıcının evcil hayvanı için 'Onay Bekliyor' durumunda randevu oluşturur. Saat uygun değilse nedenini açıklar. Önce uygun_saatler ile boş saat bulunması önerilir.")]
        public static async Task<string> RandevuOlustur(
            RandevuService randevuService,
            AppDbContext context,
            IHttpContextAccessor http,
            [Description("Evcil hayvanın adı, örnek: Pamuk")] string hayvanAdi,
            [Description("Hizmetin id'si")] int hizmetId,
            [Description("Veterinerin id'si (uygun_saatler aracından öğrenilebilir)")] int veterinerId,
            [Description("Randevu başlangıcı, yyyy-MM-dd HH:mm biçiminde. Örnek: 2026-12-21 10:30")] string tarihSaat)
        {
            var user = Kullanici(http);
            if (!user.IsInRole(SeedData.RolUye))
                return "Randevu sadece üye (hayvan sahibi) hesaplarıyla oluşturulabilir.";

            if (!DateTime.TryParseExact(tarihSaat, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
                return "tarihSaat yyyy-MM-dd HH:mm biçiminde olmalı (örnek: 2026-12-21 10:30).";

            string kullaniciId = user.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var hayvan = await context.EvcilHayvanlar
                .Where(h => h.SahipId == kullaniciId)
                .ToListAsync();
            var secilen = hayvan.FirstOrDefault(h => string.Equals(h.Ad, hayvanAdi.Trim(), StringComparison.CurrentCultureIgnoreCase));
            if (secilen == null)
                return $"'{hayvanAdi}' adında bir evcil hayvanınız bulunamadı.";

            // Web sitesindeki "Randevu Al" ile birebir aynı kurallar
            var sonuc = await randevuService.RandevuOlustur(kullaniciId, secilen.Id, hizmetId, veterinerId, baslangic);
            return sonuc.Basarili
                ? $"Tamam: {sonuc.Mesaj} Randevu no: #{sonuc.Randevu!.Id}."
                : $"Randevu oluşturulamadı: {sonuc.Mesaj}";
        }
    }
}
