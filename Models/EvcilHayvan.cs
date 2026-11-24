using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinik.Models;

// Üyeye ait evcil hayvan
public class EvcilHayvan
{
    public int Id { get; set; }

    [Required]
    public string SahipId { get; set; } = string.Empty;

    // Hayvanı olan üye silinemez
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Kullanici? Sahip { get; set; }

    [Required]
    [MaxLength(50)]
    public string Ad { get; set; } = string.Empty;

    public HayvanTuru Tur { get; set; }

    [MaxLength(50)]
    public string? Irk { get; set; }

    public DateOnly DogumTarihi { get; set; }

    [Precision(5, 2)]
    public decimal Kilo { get; set; }

    // Sadece dosya adı tutulur, fotoğrafın kendisi Yuklemeler klasöründe durur
    [MaxLength(100)]
    public string? FotografAdi { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
