using System.ComponentModel.DataAnnotations;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Dtos;

// POST /api/randevular isteğinin gövdesi; randevuyu alan üye gövdeden değil giriş yapan hesaptan alınır
public class RandevuIstegiDto
{
    [Required(ErrorMessage = "Hayvan zorunludur.")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hekim zorunludur.")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Hizmet zorunludur.")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Randevu zamanı zorunludur.")]
    public DateTime? BaslangicZamani { get; set; }

    // İstekten randevu kaydı oluşturulur; doğrulamadan sonra çağrıldığı için alanlar boş değildir
    public Randevu RandevuOlustur()
    {
        return new Randevu
        {
            EvcilHayvanId = EvcilHayvanId.GetValueOrDefault(),
            VeterinerId = VeterinerId.GetValueOrDefault(),
            HizmetId = HizmetId.GetValueOrDefault(),
            BaslangicZamani = BaslangicZamani.GetValueOrDefault()
        };
    }
}
