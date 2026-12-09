namespace VeterinerKlinik.Dtos;

// Rapor API'sinin bir satırı: bir hizmetin seçilen aralıktaki randevu sayısı ve cirosu
public class HizmetRaporuDto
{
    public string HizmetAdi { get; set; } = string.Empty;
    public int RandevuSayisi { get; set; }
    public decimal Ciro { get; set; }
}
