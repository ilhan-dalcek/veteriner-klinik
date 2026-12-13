using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Klinik ekleme ve düzenleme formu, çalışma saatleri 7 gün için satır satır girilir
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

// Klinik formundaki bir günün satırı: o gün açık mı, açılış ve kapanış saati
public class CalismaGunuVM : IValidatableObject
{
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Açık")]
    public bool Acik { get; set; }

    // DataType.Time ile form bu alan için saat kutusu (type="time") çizer
    [Display(Name = "Açılış saati")]
    [DataType(DataType.Time)]
    public TimeOnly? AcilisSaati { get; set; }

    [Display(Name = "Kapanış saati")]
    [DataType(DataType.Time)]
    public TimeOnly? KapanisSaati { get; set; }

    // İki alana birden bakan kural, kapalı günün saatlerine bakılmaz
    public IEnumerable<ValidationResult> Validate(ValidationContext baglam)
    {
        if (!Acik)
        {
            yield break;
        }

        if (AcilisSaati == null || KapanisSaati == null)
        {
            yield return new ValidationResult("Açık günde açılış ve kapanış saati girilmeli.", new[] { nameof(KapanisSaati) });
        }
        else if (KapanisSaati <= AcilisSaati)
        {
            yield return new ValidationResult("Kapanış saati açılıştan sonra olmalı.", new[] { nameof(KapanisSaati) });
        }
    }
}
