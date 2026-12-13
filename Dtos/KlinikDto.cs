namespace VeterinerKlinik.Dtos;

// MCP'nin klinik_hizmetleri aracındaki bir klinik: hizmetleri ve her hizmeti veren hekimlerle
public class KlinikDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public List<HizmetDto> Hizmetler { get; set; } = new List<HizmetDto>();
}

// Klinikteki bir hizmet, randevu_olustur aracındaki hizmetId buradaki Id'dir
public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public List<HekimDto> Hekimler { get; set; } = new List<HekimDto>();
}

// Hizmeti veren hekim, randevu_olustur aracındaki veterinerId bu Id'dir
public class HekimDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
}
