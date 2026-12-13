using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Klinik işlemleri. Sayfalar, API ve MCP aynı servisi kullanır
// Ekle, Guncelle ve Sil yapamazsa nedenini döndürür
public interface IKlinikServisi
{
    // Klinikleri ada göre sıralı getirir
    Task<List<Klinik>> KlinikleriListeleAsync();

    // Yönetim listesi: her kliniğin hizmet ve hekim sayısıyla
    Task<List<KlinikOzeti>> KlinikOzetleriniGetirAsync();

    // Çalışma saatleri, hizmetleri ve hekimleriyle tek klinik, bulunamazsa null
    Task<Klinik?> KlinikGetirAsync(int id);

    // MCP aracı için klinikler, hizmetleri ve hekimleriyle. Ad verilirse adında o geçenler gelir
    Task<List<Klinik>> HizmetleriyleListeleAsync(string? klinikAdi);

    Task<string?> KlinikEkleAsync(Klinik klinik);

    // Ad, adres, telefon ve çalışma saatlerini günceller.
    // Yeni saatler bir hekimin müsaitlik aralığını dışarıda bırakıyorsa güncellemez ve nedenini söyler.
    Task<string?> KlinikGuncelleAsync(Klinik guncel);

    // Klinik silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    Task<string?> KlinikSilAsync(int id);
}

// Yönetimdeki klinik listesinin bir satırı, sayılar veritabanında hesaplanır
public record KlinikOzeti(int Id, string Ad, string Adres, string Telefon, int HizmetSayisi, int HekimSayisi);
