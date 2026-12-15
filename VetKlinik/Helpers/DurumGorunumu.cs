using VetKlinik.Models;

namespace VetKlinik.Helpers
{
    // Randevu durumunun ekranda nasıl görüneceği (Türkçe ad + Bootstrap rengi)
    public static class DurumGorunumu
    {
        public static string Ad(RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Bekliyor => "Onay Bekliyor",
            RandevuDurumu.Onaylandi => "Onaylandı",
            RandevuDurumu.Reddedildi => "Reddedildi",
            _ => "Tamamlandı"
        };

        public static string Renk(RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Bekliyor => "warning text-dark",
            RandevuDurumu.Onaylandi => "success",
            RandevuDurumu.Reddedildi => "danger",
            _ => "secondary"
        };
    }
}
