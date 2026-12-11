using VeterinerKlinik.Models;

namespace VeterinerKlinik.Dtos;

// Tek aşı kaydı; Kaynak "Klinik" (hekim girdi) ya da "SahipBeyani" (üye girdi) olur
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
