namespace VeterinerKlinik.Dtos;

// Klinikteki bir hizmet; randevu_olustur aracına verilen hizmetId buradaki Id'dir
public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public List<HekimDto> Hekimler { get; set; } = new List<HekimDto>();
}
