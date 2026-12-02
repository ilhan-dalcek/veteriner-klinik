using System.ComponentModel.DataAnnotations;
using VeterinerKlinik.Dogrulama;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

// Evcil hayvan ekleme ve düzenleme formu; hayvanın sahibi formdan değil giriş yapan üyeden alınır
public class EvcilHayvanFormVM
{
    // 0 ise yeni hayvan eklenir, değilse bu numaralı hayvan düzenlenir
    public int Id { get; set; }

    [Display(Name = "Ad")]
    [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    // Boş olabilir (?) tanımlanır: tür seçilmezse null gelir ve [Required] mesajı görünür
    [Display(Name = "Tür")]
    [Required(ErrorMessage = "Bir tür seçin.")]
    public HayvanTuru? Tur { get; set; }

    [Display(Name = "Irk")]
    [StringLength(50, ErrorMessage = "Irk en fazla 50 karakter olabilir.")]
    public string? Irk { get; set; }

    // DataType.Date ile kutu tarih seçici (type="date") olarak çizilir
    [Display(Name = "Doğum tarihi")]
    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [GelecekTarihOlamaz]
    public DateOnly? DogumTarihi { get; set; }

    [Display(Name = "Kilo")]
    [Required(ErrorMessage = "Kilo zorunludur.")]
    [Range(0.01, 200.0, ErrorMessage = "Kilo 0,01 ile 200 kg arasında olmalı.")]
    public decimal? Kilo { get; set; }

    // İsteğe bağlı; seçilmezse null gelir. Düzenlemede boş bırakılırsa mevcut fotoğraf kalır
    [Display(Name = "Fotoğraf")]
    [IzinliResim]
    public IFormFile? Fotograf { get; set; }
}
