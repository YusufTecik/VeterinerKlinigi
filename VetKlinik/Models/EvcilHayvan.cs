using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Models
{
    // Üyeye (hayvan sahibine) ait evcil hayvan.
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Adı")]
        public string Ad { get; set; } = "";

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Türü")]
        public string Tur { get; set; } = "";   // Kedi, köpek, kuş...

        [StringLength(50)]
        [Display(Name = "Irkı")]
        public string? Irk { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime DogumTarihi { get; set; }

        [Required(ErrorMessage = "Kilo zorunludur.")]
        [Range(0.01, 200, ErrorMessage = "Kilo 0.01 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public double Kilo { get; set; }

        // Sahibin kullanıcı Id'si. Yetki kontrolü bu alan üzerinden yapılacak.
        public string SahipId { get; set; } = "";
        public IdentityUser? Sahip { get; set; }

        public List<AsiKaydi> AsiKayitlari { get; set; } = new();
        public List<Randevu> Randevular { get; set; } = new();
    }
}
