using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Hekim ekleme ve düzenleme formlarının ortak alanları; uzmanlıklar ve hizmetler onay kutularıyla seçilir
public class VeterinerFormVM
{
    // Görünümdeki onay kutularına da yazılır; tarayıcı ve sunucu aynı mesajı gösterir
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
