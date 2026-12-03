using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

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

    // İki alana birden bakan kural; kapalı günün saatlerine bakılmaz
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
