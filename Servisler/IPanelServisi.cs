namespace VeterinerKlinik.Servisler;

// Yönetim panelinin sayılarını getirir
public interface IPanelServisi
{
    Task<PanelSayilari> SayilariGetirAsync();
}
