using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

// Uzmanlık alanı ekleme ve düzenleme formu
public class UzmanlikFormVM
{
    // 0 ise yeni uzmanlık eklenir, değilse bu numaralı uzmanlık düzenlenir
    public int Id { get; set; }

    [Display(Name = "Uzmanlık alanı")]
    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(100, ErrorMessage = "Uzmanlık alanı en fazla 100 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;
}
