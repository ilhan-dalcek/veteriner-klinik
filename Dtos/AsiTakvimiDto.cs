using VeterinerKlinik.Models;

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

// Tek aşı kaydı, Kaynak "Klinik" (hekim girdi) ya da "SahipBeyani" (üye girdi) olur
public class AsiDto
{
    public string AsiAdi { get; set; } = string.Empty;
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
    public string Kaynak { get; set; } = string.Empty;

    public static AsiDto Olustur(AsiKaydi asi)
    {
        return new AsiDto
        {
            AsiAdi = asi.AsiAdi,
            YapildigiTarih = asi.YapildigiTarih,
            SonrakiDozTarihi = asi.SonrakiDozTarihi,
            Kaynak = asi.Kaynak.ToString()
        };
    }
}
