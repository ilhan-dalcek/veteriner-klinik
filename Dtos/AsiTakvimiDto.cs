namespace VeterinerKlinik.Dtos;

// MCP'nin asi_takvimi aracındaki bir hayvan: yapılan ve yaklaşan aşılarıyla
public class AsiTakvimiDto
{
    public string Hayvan { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }

    // Yapıldığı tarihe göre yeniden eskiye
    public List<AsiDto> YapilanAsilar { get; set; } = new List<AsiDto>();

    // Sonraki dozu bugün ya da daha ileride olanlar, en yakını başta
    public List<AsiDto> YaklasanAsilar { get; set; } = new List<AsiDto>();
}
