using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinik.Models;

// Kliniğin sunduğu hizmet (muayene, aşı, tıraş vb.), süresi ve ücretiyle
public class Hizmet
{
    public int Id { get; set; }

    public int KlinikId { get; set; }

    // Hizmeti olan klinik silinemez
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Klinik? Klinik { get; set; }

    [Required]
    [MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    public int SureDakika { get; set; }

    [Precision(10, 2)]
    public decimal Ucret { get; set; }

    // Bu hizmeti verebilen hekimler (çoka-çok) ve hizmetin randevuları
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
