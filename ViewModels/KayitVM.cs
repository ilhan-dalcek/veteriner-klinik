using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Üye olma formunun modeli; hata mesajları hem tarayıcıda hem sunucuda Türkçe görünür
public class KayitVM
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string Soyad { get; set; } = string.Empty;

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
    public string Eposta { get; set; } = string.Empty;

    // Identity en az 3 karakter kabul eder (admin şifresi sau); üyelerden 6 istenir
    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre 6 ile 100 karakter arasında olmalı.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = string.Empty;

    [Display(Name = "Şifre (tekrar)")]
    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare(nameof(Sifre), ErrorMessage = "Şifreler aynı değil.")]
    [DataType(DataType.Password)]
    public string SifreTekrar { get; set; } = string.Empty;
}
