using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models;

// Evcil hayvan türleri; Display ile ekranda Türkçe yazılışı görünür
public enum HayvanTuru
{
    Kedi,
    [Display(Name = "Köpek")]
    Kopek,
    [Display(Name = "Kuş")]
    Kus,
    [Display(Name = "Tavşan")]
    Tavsan,
    Kemirgen,
    [Display(Name = "Sürüngen")]
    Surungen,
    [Display(Name = "Diğer")]
    Diger
}
