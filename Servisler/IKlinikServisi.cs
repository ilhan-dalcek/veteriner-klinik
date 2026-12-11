using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Klinik işlemleri; MVC sayfaları, API ve MCP aynı servisi kullanır.
// Ekle, Guncelle ve Sil işlemi yapamazsa nedenini döndürür, yaparsa null döner.
public interface IKlinikServisi
{
    // Klinikleri ada göre sıralı getirir
    Task<List<Klinik>> KlinikleriListeleAsync();

    // Yönetim listesi: her kliniğin hizmet ve hekim sayısıyla
    Task<List<KlinikOzeti>> KlinikOzetleriniGetirAsync();

    // Çalışma saatleri, hizmetleri ve hekimleriyle tek klinik; bulunamazsa null
    Task<Klinik?> KlinikGetirAsync(int id);

    // MCP aracı için klinikler, hizmetleri ve her hizmeti veren hekimlerle; ad verilirse adında o geçen klinikler
    Task<List<Klinik>> HizmetleriyleListeleAsync(string? klinikAdi);

    Task<string?> KlinikEkleAsync(Klinik klinik);

    // Ad, adres, telefon ve çalışma saatlerini günceller.
    // Yeni saatler bir hekimin müsaitlik aralığını dışarıda bırakıyorsa güncellemez ve nedenini söyler.
    Task<string?> KlinikGuncelleAsync(Klinik guncel);

    // Klinik silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    Task<string?> KlinikSilAsync(int id);
}
