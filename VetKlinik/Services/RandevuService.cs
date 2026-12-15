using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Helpers;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    // Bir işlemin sonucu: başarılı mı, kullanıcıya gösterilecek mesaj ve oluşan randevu
    public class IslemSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; } = "";
        public Randevu? Randevu { get; set; }

        public static IslemSonucu Hata(string mesaj) => new() { Basarili = false, Mesaj = mesaj };
    }

    // Bir veterinerin boş olduğu bir zaman
    public record UygunSaat(int VeterinerId, string VeterinerAdi, DateTime Baslangic);

    // RANDEVU İŞ KURALLARI BU SINIFTA, TEK YERDE.
    // MVC sayfaları, REST API ve MCP sunucusu hep bu servisi kullanır.
    public class RandevuService
    {
        // Uygun saatler kaç dakikalık aralıklarla listelensin
        private const int AralikDakika = 15;

        private readonly AppDbContext _context;

        public RandevuService(AppDbContext context)
        {
            _context = context;
        }

        // İki zaman aralığı çakışıyor mu? (A başlar B bitmeden ve B başlar A bitmeden)
        private static bool Cakisir(DateTime bas1, DateTime bit1, DateTime bas2, DateTime bit2)
        {
            return bas1 < bit2 && bas2 < bit1;
        }

        // Belirli bir günün iptal edilmemiş (reddedilmemiş) randevuları
        private async Task<List<Randevu>> GununRandevulari(DateTime gun)
        {
            var gunBasi = gun.Date;
            var gunSonu = gunBasi.AddDays(1);
            return await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Where(r => r.BaslangicZamani >= gunBasi && r.BaslangicZamani < gunSonu)
                .Where(r => r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();
        }

        // Seçilen hizmeti veren veterinerlerin, seçilen gündeki boş saatleri
        public async Task<List<UygunSaat>> UygunSaatleriGetir(int hizmetId, DateTime tarih, int? veterinerId = null)
        {
            var sonuc = new List<UygunSaat>();

            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
                return sonuc;

            var gun = tarih.Date;
            var sure = TimeSpan.FromMinutes(hizmet.SureDakika);

            // LINQ: bu hizmeti verebilen veterinerler (istenirse tek bir veteriner)
            var veterinerler = await _context.Veterinerler
                .Include(v => v.Musaitlikler)
                .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
                .Where(v => veterinerId == null || v.Id == veterinerId)
                .ToListAsync();

            var randevular = await GununRandevulari(gun);

            foreach (var vet in veterinerler)
            {
                // Veterinerin o gün çalıştığı saat aralıkları
                foreach (var m in vet.Musaitlikler.Where(m => m.Gun == gun.DayOfWeek))
                {
                    // Aralık içinde 15'er dakika ilerleyerek, hizmet süresinin sığdığı her başlangıcı dene
                    for (var saat = m.BaslangicSaati; saat + sure <= m.BitisSaati; saat += TimeSpan.FromMinutes(AralikDakika))
                    {
                        var baslangic = gun + saat;
                        var bitis = baslangic + sure;

                        if (baslangic <= DateTime.Now)
                            continue;   // geçmiş saatler listelenmez

                        bool dolu = randevular.Any(r => r.VeterinerId == vet.Id &&
                                                        Cakisir(baslangic, bitis, r.BaslangicZamani, r.BitisZamani));
                        if (!dolu)
                            sonuc.Add(new UygunSaat(vet.Id, vet.AdSoyad, baslangic));
                    }
                }
            }

            return sonuc.OrderBy(s => s.Baslangic).ThenBy(s => s.VeterinerAdi).ToList();
        }

        // Randevu oluşturur. Uygun değilse nedenini açıklayan bir mesaj döner.
        public async Task<IslemSonucu> RandevuOlustur(string kullaniciId, int hayvanId, int hizmetId, int veterinerId, DateTime baslangic)
        {
            // 1) Hayvan bu kullanıcıya mı ait?
            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == kullaniciId);
            if (hayvan == null)
                return IslemSonucu.Hata("Evcil hayvan bulunamadı.");

            // 2) Hizmet var mı?
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
                return IslemSonucu.Hata("Hizmet bulunamadı.");

            // 3) Veteriner var mı ve bu hizmeti veriyor mu?
            var vet = await _context.Veterinerler
                .Include(v => v.Hizmetler)
                .Include(v => v.Musaitlikler)
                .FirstOrDefaultAsync(v => v.Id == veterinerId);
            if (vet == null)
                return IslemSonucu.Hata("Veteriner bulunamadı.");
            if (!vet.Hizmetler.Any(h => h.Id == hizmetId))
                return IslemSonucu.Hata($"{vet.AdSoyad} \"{hizmet.Ad}\" hizmetini vermiyor.");

            var bitis = baslangic.AddMinutes(hizmet.SureDakika);
            string aralik = $"{baslangic:dd.MM.yyyy HH:mm}-{bitis:HH:mm}";

            // 4) Geçmiş bir zaman mı?
            if (baslangic <= DateTime.Now)
                return IslemSonucu.Hata("Geçmiş bir zamana randevu alınamaz.");

            // 5) Veteriner o saatte çalışıyor mu? (hizmet süresi de çalışma saatine sığmalı)
            var saat = baslangic.TimeOfDay;
            var oGunkuSaatler = vet.Musaitlikler.Where(m => m.Gun == baslangic.DayOfWeek).ToList();
            bool calisiyor = oGunkuSaatler.Any(m => m.BaslangicSaati <= saat && saat + TimeSpan.FromMinutes(hizmet.SureDakika) <= m.BitisSaati);
            if (!calisiyor)
            {
                string gun = Gunler.Ad(baslangic.DayOfWeek);
                if (!oGunkuSaatler.Any())
                    return IslemSonucu.Hata($"{vet.AdSoyad} {gun} günleri çalışmıyor. Lütfen başka bir gün seçin.");

                string calismaSaatleri = string.Join(", ", oGunkuSaatler.OrderBy(m => m.BaslangicSaati)
                    .Select(m => $"{m.BaslangicSaati:hh\\:mm}-{m.BitisSaati:hh\\:mm}"));
                return IslemSonucu.Hata(
                    $"{vet.AdSoyad} {aralik} arasında müsait değil. " +
                    $"{gun} çalışma saatleri: {calismaSaatleri} (hizmet süresi de bu saatlere sığmalıdır).");
            }

            // 6) Veterinerin bu saatte başka randevusu var mı? (hizmet süresi dahil)
            var randevular = await GununRandevulari(baslangic);
            var vetCakisan = randevular.FirstOrDefault(r => r.VeterinerId == vet.Id &&
                                                            Cakisir(baslangic, bitis, r.BaslangicZamani, r.BitisZamani));
            if (vetCakisan != null)
                return IslemSonucu.Hata(
                    $"{vet.AdSoyad} {vetCakisan.BaslangicZamani:HH:mm}-{vetCakisan.BitisZamani:HH:mm} arasında başka bir randevuda. " +
                    "Lütfen listeden uygun bir saat seçin.");

            // 7) Hayvanın aynı saatte başka randevusu var mı?
            var hayvanCakisan = randevular.FirstOrDefault(r => r.EvcilHayvanId == hayvan.Id &&
                                                               Cakisir(baslangic, bitis, r.BaslangicZamani, r.BitisZamani));
            if (hayvanCakisan != null)
                return IslemSonucu.Hata(
                    $"{hayvan.Ad} için {hayvanCakisan.BaslangicZamani:HH:mm}-{hayvanCakisan.BitisZamani:HH:mm} arasında zaten bir randevu var.");

            // Her şey uygun: randevuyu "Bekliyor" durumunda oluştur
            var randevu = new Randevu
            {
                EvcilHayvanId = hayvan.Id,
                HizmetId = hizmet.Id,
                VeterinerId = vet.Id,
                BaslangicZamani = baslangic,
                SureDakika = hizmet.SureDakika,   // o anki süre ve ücret kopyalanır
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor,
                OlusturmaTarihi = DateTime.Now
            };
            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();

            return new IslemSonucu
            {
                Basarili = true,
                Mesaj = $"{hayvan.Ad} için {aralik} {hizmet.Ad} randevusu oluşturuldu (onay bekliyor).",
                Randevu = randevu
            };
        }
    }
}
