using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.ViewModels
{
    // Randevuyu yeniden planlama (tarih / saat / veteriner değiştirme) formu
    public class RandevuDuzenleViewModel
    {
        public int RandevuId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Tarih")]
        public DateTime? Tarih { get; set; }

        [Display(Name = "Veteriner")]
        public int? VeterinerId { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Saat")]
        public TimeSpan? Saat { get; set; }

        // Ekranda gösterilecekler (controller doldurur)
        public Randevu? Randevu { get; set; }
        public List<Veteriner> Veterinerler { get; set; } = new();
        public List<UygunSaat> UygunSaatler { get; set; } = new();
    }
}
