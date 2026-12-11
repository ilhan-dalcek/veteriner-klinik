using VeterinerKlinik.Models;

namespace VeterinerKlinik.Dtos;

// API'nin döndürdüğü randevu: yalnızca gösterilecek alanlar; hayvan sahibinin bilgileri dışarı çıkmaz
public class RandevuDto
{
    public int Id { get; set; }
    public string Durum { get; set; } = string.Empty;
    public DateTime Baslangic { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Hayvan { get; set; } = string.Empty;
    public string Hekim { get; set; } = string.Empty;
    public string Hizmet { get; set; } = string.Empty;

    // Entity'den yalnızca gösterilecek alanlar alınır; randevu API'si ve MCP aracı aynı dönüşümü kullanır
    public static RandevuDto Olustur(Randevu randevu)
    {
        return new RandevuDto
        {
            Id = randevu.Id,
            Durum = randevu.Durum.ToString(),
            Baslangic = randevu.BaslangicZamani,
            SureDakika = randevu.SureDakika,
            Ucret = randevu.Ucret,
            Hayvan = randevu.EvcilHayvan?.Ad ?? string.Empty,
            Hekim = $"{randevu.Veteriner?.Ad} {randevu.Veteriner?.Soyad}",
            Hizmet = randevu.Hizmet?.Ad ?? string.Empty
        };
    }
}
