using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models;

// Aşıyı kimin kaydettiği: klinik ya da aşıyı başka yerde yaptıran sahip
public enum AsiKaynagi
{
    Klinik,
    [Display(Name = "Sahip beyanı")]
    SahipBeyani
}
