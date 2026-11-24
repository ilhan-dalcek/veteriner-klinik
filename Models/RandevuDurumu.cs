using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models;

// Randevu durumları; Bekliyor, Onaylandı ve Tamamlandı hekimin saatini doldurur
public enum RandevuDurumu
{
    Bekliyor,
    [Display(Name = "Onaylandı")]
    Onaylandi,
    Reddedildi,
    [Display(Name = "Tamamlandı")]
    Tamamlandi,
    [Display(Name = "İptal edildi")]
    IptalEdildi
}
