using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Giriş formunun modeli
public class GirisVM
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    public string Eposta { get; set; } = string.Empty;

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = string.Empty;

    // İşaretlenirse giriş çerezi kalıcı olur, tarayıcı kapanınca silinmez
    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }

    // Giriş istenmeden önce açılmak istenen sayfa; girişten sonra oraya dönülür
    public string? DonusAdresi { get; set; }
}
