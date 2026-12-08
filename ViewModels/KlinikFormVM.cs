using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Klinik ekleme ve düzenleme formu; çalışma saatleri haftanın 7 günü için satır satır girilir
public class KlinikFormVM
{
    // 0 ise yeni klinik eklenir, değilse bu numaralı klinik düzenlenir
    public int Id { get; set; }

    [Display(Name = "Klinik adı")]
    [Required(ErrorMessage = "Klinik adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Klinik adı en fazla 100 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Adres")]
    [Required(ErrorMessage = "Adres zorunludur.")]
    [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
    public string Adres { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    [Required(ErrorMessage = "Telefon zorunludur.")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(@"^0\d{3} ?\d{3} ?\d{2} ?\d{2}$", ErrorMessage = "Telefonu 0264 555 10 20 biçiminde yazın.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    public string Telefon { get; set; } = string.Empty;

    // Pazartesiden pazara 7 satır
    public List<CalismaGunuVM> Gunler { get; set; } = new List<CalismaGunuVM>();
}
