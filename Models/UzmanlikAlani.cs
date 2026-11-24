using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models;

// Hekim uzmanlık alanı (küçük hayvan, cerrahi, dermatoloji vb.)
public class UzmanlikAlani
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Ad { get; set; } = string.Empty;

    // Bu uzmanlığa sahip hekimler (çoka-çok)
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}
