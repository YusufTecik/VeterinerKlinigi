using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    // Kliniğin genel bilgileri ve çalışma saatleri.
    // Projede tek klinik var (ödevde tek klinik kabul ediliyor).
    public class Klinik
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Klinik Adı")]
        public string Ad { get; set; } = "";

        [StringLength(250)]
        public string? Adres { get; set; }

        [StringLength(20)]
        public string? Telefon { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Açılış Saati")]
        public TimeSpan AcilisSaati { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Kapanış Saati")]
        public TimeSpan KapanisSaati { get; set; }
    }
}
