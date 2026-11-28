using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Hizmet işlemleri; Ekle, Guncelle ve Sil işlemi yapamazsa nedenini döndürür, yaparsa null döner
public interface IHizmetServisi
{
    // Klinik adına, sonra hizmet adına göre sıralı; klinikId verilirse yalnızca o kliniğin hizmetleri
    Task<List<Hizmet>> HizmetleriListeleAsync(int? klinikId);

    // Kliniğiyle birlikte tek hizmet; bulunamazsa null
    Task<Hizmet?> HizmetGetirAsync(int id);

    Task<string?> HizmetEkleAsync(Hizmet hizmet);

    // Ad, süre ve ücreti günceller; hizmetin kliniği değişmez
    Task<string?> HizmetGuncelleAsync(Hizmet guncel);

    // Hizmet silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    // Hizmeti veren hekim varsa silme onayında gösterilecek uyarı, yoksa null
    Task<string?> SilmeUyarisiAsync(int id);

    Task<string?> HizmetSilAsync(int id);
}
