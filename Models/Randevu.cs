using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinik.Models;

// Randevu; Bekliyor olarak oluşur, hekim ya da admin onaylar veya reddeder
public class Randevu
{
    public int Id { get; set; }

    // Randevusu olan hayvan, hekim ve hizmet silinemez
    public int EvcilHayvanId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Hizmet? Hizmet { get; set; }

    public DateTime BaslangicZamani { get; set; }

    // Süre ve ücret, randevu alındığı andaki hizmetten kopyalanır
    public int SureDakika { get; set; }

    [Precision(10, 2)]
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; }
    public DateTime OlusturmaZamani { get; set; }

    // Randevu tamamlanınca hekimin girdiği muayene notu
    public Muayene? Muayene { get; set; }

    // Veritabanında sütunu yok, başlangıç ve süreden hesaplanır
    [NotMapped]
    public DateTime BitisZamani => BaslangicZamani.AddMinutes(SureDakika);
}
