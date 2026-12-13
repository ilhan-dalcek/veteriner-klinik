using System.ComponentModel.DataAnnotations;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

// Hekimin muayene notu formu, randevunun numarası adresten alınır
public class MuayeneFormVM
{
    [Display(Name = "Şikayet")]
    [Required(ErrorMessage = "Şikayet zorunludur.")]
    [StringLength(500, ErrorMessage = "Şikayet en fazla 500 karakter olabilir.")]
    public string Sikayet { get; set; } = string.Empty;

    [Display(Name = "Tanı")]
    [Required(ErrorMessage = "Tanı zorunludur.")]
    [StringLength(500, ErrorMessage = "Tanı en fazla 500 karakter olabilir.")]
    public string Tani { get; set; } = string.Empty;

    [Display(Name = "Tedavi")]
    [Required(ErrorMessage = "Tedavi zorunludur.")]
    [StringLength(1000, ErrorMessage = "Tedavi en fazla 1000 karakter olabilir.")]
    public string Tedavi { get; set; } = string.Empty;

    // Formdan muayene kaydı oluşturulur, doğrulamadan sonra çağrılır
    public Muayene KayitOlustur(int randevuId)
    {
        return new Muayene
        {
            RandevuId = randevuId,
            Sikayet = Sikayet.Trim(),
            Tani = Tani.Trim(),
            Tedavi = Tedavi.Trim()
        };
    }
}
