namespace VeterinerKlinik.Servisler;

// Yönetim panelinin sayılarını getirir
public interface IPanelServisi
{
    Task<PanelSayilari> SayilariGetirAsync();
}

// Yönetim panelinde gösterilen sayılar
public record PanelSayilari(int Uye, int Klinik, int Hekim, int Hayvan);
