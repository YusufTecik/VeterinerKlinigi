using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    // Klinikte çalışan veteriner hekim.
    public class Veteriner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Uzmanlık Alanı")]
        public string Uzmanlik { get; set; } = "";   // Küçük hayvan, egzotik, cerrahi, dermatoloji...

        [StringLength(20)]
        public string? Telefon { get; set; }

        // Veterinerin giriş yaptığı kullanıcı hesabının Id'si (Identity tablosu)
        public string? KullaniciId { get; set; }

        // Verebildiği hizmetler (çoka-çok ilişki)
        public List<Hizmet> Hizmetler { get; set; } = new();

        // Haftalık müsaitlik saatleri
        public List<VeterinerMusaitlik> Musaitlikler { get; set; } = new();
    }
}
