using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels
{
    // Giriş formundan gelen bilgiler
    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = "";

        [Display(Name = "Beni hatırla")]
        public bool BeniHatirla { get; set; }

        // Giriş yaptıktan sonra dönülecek sayfa
        public string? ReturnUrl { get; set; }
    }
}
