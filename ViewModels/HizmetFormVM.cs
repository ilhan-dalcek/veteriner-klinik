using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Hizmet ekleme ve düzenleme formu
public class HizmetFormVM : IValidatableObject
{
    // 0 ise yeni hizmet eklenir, değilse bu numaralı hizmet düzenlenir
    public int Id { get; set; }

    // Sayı alanları boş olabilir (?) tanımlanır: boş gelen değer null olur ve [Required] mesajı görünür
    [Display(Name = "Klinik")]
    [Required(ErrorMessage = "Bir klinik seçin.")]
    public int? KlinikId { get; set; }

    [Display(Name = "Hizmet adı")]
    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Süre")]
    [Required(ErrorMessage = "Bir süre seçin.")]
    [Range(15, 240, ErrorMessage = "Süre 15 ile 240 dakika arasında olmalı.")]
    public int? SureDakika { get; set; }

    [Display(Name = "Ücret")]
    [Required(ErrorMessage = "Ücret zorunludur.")]
    [Range(1.0, 100000.0, ErrorMessage = "Ücret 1 ile 100.000 TL arasında olmalı.")]
    public decimal? Ucret { get; set; }

    // Boş saatler çeyrek saatlik adımlarla hesaplanacağı için süre 15 dakikanın katı olmalı
    public IEnumerable<ValidationResult> Validate(ValidationContext baglam)
    {
        if (SureDakika.HasValue && SureDakika.Value % 15 != 0)
        {
            yield return new ValidationResult("Süre 15 dakikanın katı olmalı.", new[] { nameof(SureDakika) });
        }
    }
}
