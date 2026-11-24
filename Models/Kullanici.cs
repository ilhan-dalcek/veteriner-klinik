using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinik.Models;

// Sisteme giriş yapan kişi (admin, hekim ya da üye)
// E-posta ve şifre özeti gibi alanlar IdentityUser'dan gelir
public class Kullanici : IdentityUser
{
    [Required]
    [MaxLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Soyad { get; set; } = string.Empty;

    // Anahtarın kendisi değil, SHA-256 özeti tutulur
    [MaxLength(64)]
    public string? McpAnahtarOzeti { get; set; }

    // Üyenin kayıtlı hayvanları
    public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();
}
