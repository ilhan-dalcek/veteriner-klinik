using System.ComponentModel.DataAnnotations;
using VeterinerKlinik.Dogrulama;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

// Aşı ekleme ve düzenleme formu; hayvan adresten, kaynak sunucudan alınır
public class AsiFormVM : IValidatableObject
{
    // 0 ise yeni kayıt eklenir, değilse bu numaralı kayıt düzenlenir
    public int Id { get; set; }

    [Display(Name = "Aşı adı")]
    [Required(ErrorMessage = "Aşının adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir.")]
    public string AsiAdi { get; set; } = string.Empty;

    [Display(Name = "Yapıldığı tarih")]
    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    [DataType(DataType.Date)]
    [GelecekTarihOlamaz]
    public DateOnly? YapildigiTarih { get; set; }

    // İsteğe bağlı; boş bırakılırsa null gelir
    [Display(Name = "Sonraki doz tarihi")]
    [DataType(DataType.Date)]
    public DateOnly? SonrakiDozTarihi { get; set; }

    // İki tarihe birden bakan kural; yalnızca sunucuda çalışır
    public IEnumerable<ValidationResult> Validate(ValidationContext baglam)
    {
        if (YapildigiTarih == null || SonrakiDozTarihi == null)
        {
            yield break;
        }

        if (SonrakiDozTarihi <= YapildigiTarih)
        {
            yield return new ValidationResult("Sonraki doz tarihi yapıldığı tarihten sonra olmalı.", new[] { nameof(SonrakiDozTarihi) });
        }
    }

    // Formdaki bilgilerden aşı kaydı oluşturulur; doğrulamadan sonra çağrıldığı için zorunlu alanlar boş değildir
    public AsiKaydi KayitOlustur(int hayvanId, AsiKaynagi kaynak)
    {
        return new AsiKaydi
        {
            Id = Id,
            EvcilHayvanId = hayvanId,
            AsiAdi = AsiAdi.Trim(),
            YapildigiTarih = YapildigiTarih.GetValueOrDefault(),
            SonrakiDozTarihi = SonrakiDozTarihi,
            Kaynak = kaynak
        };
    }
}
