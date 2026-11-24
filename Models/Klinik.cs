using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models;

// Klinik bilgileri; çalışma saatleri, hizmetler ve hekimler bir kliniğe bağlıdır
public class Klinik
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Adres { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefon { get; set; } = string.Empty;

    // Bu kliniğe bağlı kayıtlar (bire-çok)
    public ICollection<CalismaSaati> CalismaSaatleri { get; set; } = new List<CalismaSaati>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}
