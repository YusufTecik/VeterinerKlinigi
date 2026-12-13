using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels
{
    // Veteriner ekleme/düzenleme formu.
    // Entity yerine ViewModel kullanıyoruz çünkü formda veritabanında olmayan alanlar da var
    // (giriş e-postası, şifre, seçilen hizmetler).
    public class VeterinerFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Uzmanlık Alanı")]
        public string Uzmanlik { get; set; } = "";

        [StringLength(20)]
        public string? Telefon { get; set; }

        // Veterinerin sisteme giriş yapacağı hesap (sadece eklerken girilir)
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "Giriş E-postası")]
        public string? Email { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Giriş Şifresi")]
        public string? Sifre { get; set; }

        // İşaretlenen hizmetlerin Id'leri
        [Display(Name = "Verebildiği Hizmetler")]
        public List<int> SecilenHizmetIdler { get; set; } = new();

        // Formda checkbox olarak gösterilecek tüm hizmetler
        public List<Hizmet> TumHizmetler { get; set; } = new();
    }
}
