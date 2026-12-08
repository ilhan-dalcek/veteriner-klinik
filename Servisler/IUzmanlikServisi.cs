using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Hekim uzmanlık alanı işlemleri; Ekle ve Guncelle işlemi yapamazsa nedenini döndürür, yaparsa null döner
public interface IUzmanlikServisi
{
    // Ada göre sıralı, her uzmanlığın hekim sayısıyla
    Task<List<UzmanlikOzeti>> UzmanliklariListeleAsync();

    // Tek uzmanlık; bulunamazsa null
    Task<UzmanlikAlani?> UzmanlikGetirAsync(int id);

    Task<string?> UzmanlikEkleAsync(UzmanlikAlani uzmanlik);

    Task<string?> UzmanlikGuncelleAsync(UzmanlikAlani guncel);

    // Uzmanlık hekimlerde kullanılıyorsa silme onayında gösterilecek uyarı, kullanılmıyorsa null
    Task<string?> SilmeUyarisiAsync(int id);

    // Silmeyi engelleyen kayıt yoktur, hekimlerle bağlantıları da birlikte silinir; uzmanlık bulunamazsa false döner
    Task<bool> UzmanlikSilAsync(int id);
}
