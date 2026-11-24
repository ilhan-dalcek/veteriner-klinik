using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models;

// Hayvanın aşı kaydı; sonraki doz tarihi bilinmiyorsa boş kalabilir
public class AsiKaydi
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    [Required]
    [MaxLength(100)]
    public string AsiAdi { get; set; } = string.Empty;

    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
    public AsiKaynagi Kaynak { get; set; }
}
