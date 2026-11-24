using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinik.Models;

// Klinikte çalışan hekim; sisteme kendi kullanıcı hesabıyla giriş yapar
// Bir giriş hesabı yalnızca bir hekime bağlanır
[Index(nameof(KullaniciId), IsUnique = true)]
public class Veteriner
{
    public int Id { get; set; }

    public int KlinikId { get; set; }

    // Hekimi olan klinik ve hesap silinemez
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Klinik? Klinik { get; set; }

    [Required]
    public string KullaniciId { get; set; } = string.Empty;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Kullanici? Kullanici { get; set; }

    [Required]
    [MaxLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefon { get; set; } = string.Empty;

    // Uzmanlıklar ve hizmetler çoka-çok, müsaitlik ve randevular bire-çok
    public ICollection<UzmanlikAlani> UzmanlikAlanlari { get; set; } = new List<UzmanlikAlani>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<MusaitlikSaati> MusaitlikSaatleri { get; set; } = new List<MusaitlikSaati>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
