using System.ComponentModel.DataAnnotations;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

// Randevu alma ve düzenleme formu: hizmet önceki adımda seçilir, düzenlemede değişmez; hekim, tarih, saat ve hayvan bu formda seçilir
public class RandevuFormVM
{
    // 0 ise yeni randevu alınır, değilse bu numaralı randevu değiştirilir
    public int Id { get; set; }

    public int? HizmetId { get; set; }

    [Display(Name = "Hekim")]
    [Required(ErrorMessage = "Bir hekim seçin.")]
    public int? VeterinerId { get; set; }

    [Display(Name = "Tarih")]
    [Required(ErrorMessage = "Tarihi seçin.")]
    [DataType(DataType.Date)]
    public DateOnly? Tarih { get; set; }

    [Display(Name = "Saat")]
    [Required(ErrorMessage = "Saati seçin.")]
    public TimeOnly? Saat { get; set; }

    [Display(Name = "Hayvan")]
    [Required(ErrorMessage = "Bir hayvan seçin.")]
    public int? EvcilHayvanId { get; set; }

    // Seçilen tarih ve saat tek bir randevu anı olur; doğrulamadan sonra çağrıldığı için alanlar boş değildir
    public Randevu RandevuOlustur()
    {
        return new Randevu
        {
            Id = Id,
            HizmetId = HizmetId.GetValueOrDefault(),
            VeterinerId = VeterinerId.GetValueOrDefault(),
            EvcilHayvanId = EvcilHayvanId.GetValueOrDefault(),
            BaslangicZamani = Tarih.GetValueOrDefault().ToDateTime(Saat.GetValueOrDefault())
        };
    }
}
