using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Giriş yapmış kullanıcının kendi şifresini değiştirdiği form
public class SifreDegistirVM
{
    [Display(Name = "Mevcut şifre")]
    [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
    [DataType(DataType.Password)]
    public string MevcutSifre { get; set; } = string.Empty;

    [Display(Name = "Yeni şifre")]
    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Yeni şifre 6 ile 100 karakter arasında olmalı.")]
    [DataType(DataType.Password)]
    public string YeniSifre { get; set; } = string.Empty;

    [Display(Name = "Yeni şifre (tekrar)")]
    [Required(ErrorMessage = "Yeni şifre tekrarı zorunludur.")]
    [Compare(nameof(YeniSifre), ErrorMessage = "Yeni şifreler aynı değil.")]
    [DataType(DataType.Password)]
    public string YeniSifreTekrar { get; set; } = string.Empty;
}
