using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Hekim ekleme formu: ortak alanlara ek olarak hekimin giriş hesabı için e-posta ve ilk şifre
public class VeterinerEkleVM : VeterinerFormVM
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
    public string Eposta { get; set; } = string.Empty;

    // Identity en az 3 karakter kabul eder (admin şifresi sau); hekim hesabında 6 istenir
    [Display(Name = "İlk şifre")]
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
