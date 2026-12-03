using System.ComponentModel.DataAnnotations;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

// Müsaitlik sayfasındaki ekleme formu: gün ile 15'er dakikalık listeden seçilen başlangıç ve bitiş saati
public class MusaitlikFormVM : IValidatableObject
{
    [Display(Name = "Gün")]
    [Required(ErrorMessage = "Bir gün seçin.")]
    public DayOfWeek? Gun { get; set; }

    [Display(Name = "Başlangıç")]
    [Required(ErrorMessage = "Başlangıç saatini seçin.")]
    public TimeOnly? BaslangicSaati { get; set; }

    [Display(Name = "Bitiş")]
    [Required(ErrorMessage = "Bitiş saatini seçin.")]
    public TimeOnly? BitisSaati { get; set; }

    // İki alana birden bakan kurallar; listede olmayan bir saat gönderilirse de burada yakalanır
    public IEnumerable<ValidationResult> Validate(ValidationContext baglam)
    {
        if (BaslangicSaati == null || BitisSaati == null)
        {
            yield break;
        }

        if (BitisSaati <= BaslangicSaati)
        {
            yield return new ValidationResult("Bitiş saati başlangıçtan sonra olmalı.", new[] { nameof(BitisSaati) });
        }

        if (BaslangicSaati.Value.Minute % 15 != 0 || BitisSaati.Value.Minute % 15 != 0)
        {
            yield return new ValidationResult("Saatler 15 dakikanın katı olmalı.", new[] { nameof(BitisSaati) });
        }
    }

    // Formdan verilen hekime ait yeni aralık oluşturulur; doğrulamadan sonra çağrıldığı için alanlar boş değildir
    public MusaitlikSaati AralikOlustur(int hekimId)
    {
        return new MusaitlikSaati
        {
            VeterinerId = hekimId,
            Gun = Gun.GetValueOrDefault(),
            BaslangicSaati = BaslangicSaati.GetValueOrDefault(),
            BitisSaati = BitisSaati.GetValueOrDefault()
        };
    }
}
