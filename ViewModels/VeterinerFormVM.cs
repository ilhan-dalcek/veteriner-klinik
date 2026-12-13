using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Hekim ekleme ve düzenleme formlarının ortak alanları
// Uzmanlıklar ve hizmetler onay kutularıyla seçilir
public class VeterinerFormVM
{
    // Onay kutularına da yazılır, tarayıcı ve sunucu aynı mesajı gösterir
    public const string UzmanlikMesaji = "En az bir uzmanlık alanı seçin.";

    // 0 ise yeni hekim eklenir, değilse bu numaralı hekim düzenlenir
    public int Id { get; set; }

    [Required(ErrorMessage = "Bir klinik seçin.")]
    public int? KlinikId { get; set; }

    [Display(Name = "Ad")]
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Soyad")]
    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string Soyad { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    [Required(ErrorMessage = "Telefon zorunludur.")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(@"^0\d{3} ?\d{3} ?\d{2} ?\d{2}$", ErrorMessage = "Telefonu 0532 555 10 20 biçiminde yazın.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    public string Telefon { get; set; } = string.Empty;

    // İşaretlenen kutuların değerleri: uzmanlık ve hizmet numaraları
    [MinLength(1, ErrorMessage = UzmanlikMesaji)]
    public List<int> UzmanlikIdleri { get; set; } = new List<int>();

    public List<int> HizmetIdleri { get; set; } = new List<int>();
}

// Hekim ekleme formu: ortak alanlara ek olarak hekimin giriş hesabı için e-posta ve ilk şifre
public class VeterinerEkleVM : VeterinerFormVM
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256, ErrorMessage = "E-posta en fazla 256 karakter olabilir.")]
    public string Eposta { get; set; } = string.Empty;

    // Hekim hesabında da 6 karakter istenir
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
