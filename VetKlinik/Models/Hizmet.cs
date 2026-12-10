using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    // Klinikte verilen hizmet: muayene, aşı, kısırlaştırma vb.
    public class Hizmet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hizmet Adı")]
        public string Ad { get; set; } = "";

        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (dk)")]
        public int SureDakika { get; set; }

        [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100.000 arasında olmalıdır.")]
        [Display(Name = "Ücret (₺)")]
        public decimal Ucret { get; set; }

        [StringLength(500)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        // Bu hizmeti verebilen veterinerler (çoka-çok ilişki)
        public List<Veteriner> Veterinerler { get; set; } = new();
    }
}
