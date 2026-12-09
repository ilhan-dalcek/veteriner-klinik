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
}
