using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.ViewModels
{
    // Randevu alma sayfası.
    // 1. adım: hayvan + hizmet + tarih seçilir -> uygun saatler listelenir
    // 2. adım: veteriner + saat seçilip randevu oluşturulur
    public class RandevuOlusturViewModel
    {
        [Display(Name = "Evcil Hayvan")]
        public int? HayvanId { get; set; }

        [Display(Name = "Hizmet")]
        public int? HizmetId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Tarih")]
        public DateTime? Tarih { get; set; }

        [Display(Name = "Veteriner")]
        public int? VeterinerId { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Saat")]
        public TimeSpan? Saat { get; set; }

        // Açılır menüler ve uygun saat listesi (formdan gelmez, controller doldurur)
        public List<EvcilHayvan> Hayvanlar { get; set; } = new();
        public List<Hizmet> Hizmetler { get; set; } = new();
        public List<Veteriner> Veterinerler { get; set; } = new();
        public List<UygunSaat> UygunSaatler { get; set; } = new();

        public Hizmet? SecilenHizmet => Hizmetler.FirstOrDefault(h => h.Id == HizmetId);
    }
}
