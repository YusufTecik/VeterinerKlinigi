using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetKlinik.Models
{
    public enum RandevuDurumu
    {
        Bekliyor,
        Onaylandi,
        Reddedildi,
        Tamamlandi
    }

    // Hayvan sahibinin aldığı randevu.
    public class Randevu
    {
        public int Id { get; set; }

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Display(Name = "Tarih / Saat")]
        public DateTime BaslangicZamani { get; set; }

        // Hizmetin süre ve ücreti randevu anında kopyalanır.
        // Böylece hizmetin fiyatı sonradan değişse bile eski randevu bozulmaz.
        [Display(Name = "Süre (dk)")]
        public int SureDakika { get; set; }

        [Display(Name = "Ücret (₺)")]
        public decimal Ucret { get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        // Randevu tamamlanınca veterinerin yazdığı muayene notu
        [StringLength(2000)]
        [Display(Name = "Muayene Notu")]
        public string? MuayeneNotu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Bitiş zamanı veritabanında tutulmaz, hesaplanır (çakışma kontrolünde kullanılacak)
        [NotMapped]
        public DateTime BitisZamani => BaslangicZamani.AddMinutes(SureDakika);
    }
}
