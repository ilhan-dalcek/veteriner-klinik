using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinik.Models;

// Tamamlanan randevu için hekimin girdiği not
// Bir randevunun en fazla bir muayene notu olur
[Index(nameof(RandevuId), IsUnique = true)]
public class Muayene
{
    public int Id { get; set; }

    public int RandevuId { get; set; }

    // Muayene notu olan randevu silinemez
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Randevu? Randevu { get; set; }

    [Required]
    [MaxLength(500)]
    public string Sikayet { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Tani { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Tedavi { get; set; } = string.Empty;

    public DateTime KayitZamani { get; set; }
}
