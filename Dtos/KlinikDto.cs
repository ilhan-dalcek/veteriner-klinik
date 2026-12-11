namespace VeterinerKlinik.Dtos;

// MCP'nin klinik_hizmetleri aracındaki bir klinik: hizmetleri ve her hizmeti veren hekimlerle
public class KlinikDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public List<HizmetDto> Hizmetler { get; set; } = new List<HizmetDto>();
}
