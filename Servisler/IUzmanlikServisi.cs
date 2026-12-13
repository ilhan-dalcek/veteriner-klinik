using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Uzmanlık alanı işlemleri. Ekle ve Guncelle yapamazsa nedenini döndürür
public interface IUzmanlikServisi
{
    // Ada göre sıralı, her uzmanlığın hekim sayısıyla
    Task<List<UzmanlikOzeti>> UzmanliklariListeleAsync();

    // Tek uzmanlık, bulunamazsa null
    Task<UzmanlikAlani?> UzmanlikGetirAsync(int id);

    Task<string?> UzmanlikEkleAsync(UzmanlikAlani uzmanlik);

    Task<string?> UzmanlikGuncelleAsync(UzmanlikAlani guncel);

    // Uzmanlık hekimlerde kullanılıyorsa silme onayında gösterilecek uyarı, kullanılmıyorsa null
    Task<string?> SilmeUyarisiAsync(int id);

    // Hekimlerle bağlantıları da silinir, uzmanlık bulunamazsa false döner
    Task<bool> UzmanlikSilAsync(int id);
}

// Uzmanlık listesinin bir satırı, hekim sayısı veritabanında sayılır
public record UzmanlikOzeti(int Id, string Ad, int HekimSayisi);
