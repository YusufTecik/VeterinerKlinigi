using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    // Bir veterinerin haftanın belirli bir gününde çalıştığı saat aralığı.
    // Örnek: Pazartesi 09:00 - 17:00
    public class VeterinerMusaitlik
    {
        public int Id { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Display(Name = "Gün")]
        public DayOfWeek Gun { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Başlangıç")]
        public TimeSpan BaslangicSaati { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Bitiş")]
        public TimeSpan BitisSaati { get; set; }
    }
}
