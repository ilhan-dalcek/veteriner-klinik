using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Hekim işlemleri. Ekle, Guncelle ve Sil yapamazsa nedenini döndürür
public interface IVeterinerServisi
{
    // Klinik ve hekim adına göre sıralı, klinikId ya da uzmanlikId verilirse süzülür
    Task<List<VeterinerOzeti>> VeterinerleriListeleAsync(int? klinikId, int? uzmanlikId);

    // Kliniği, hesabı, uzmanlıkları ve hizmetleriyle tek hekim, bulunamazsa null
    Task<Veteriner?> VeterinerGetirAsync(int id);

    // Hekim paneli için giriş yapan hesabın hekimi, yoksa null
    Task<Veteriner?> KullanicininHekiminiGetirAsync(string kullaniciId);

    // Favori sayfası için numaraları verilen hekimler, klinik ve ada göre sıralı
    Task<List<Veteriner>> FavoriHekimleriGetirAsync(List<int> idler);

    // Hekimin giriş hesabını açar, Veteriner rolünü verir ve hekim kaydını ekler
    Task<string?> VeterinerEkleAsync(Veteriner hekim, string eposta, string sifre,
        List<int> uzmanlikIdleri, List<int> hizmetIdleri);

    // Ad, soyad, telefon ve seçimleri günceller, kliniği ve e-postası değişmez
    Task<string?> VeterinerGuncelleAsync(Veteriner guncel, List<int> uzmanlikIdleri, List<int> hizmetIdleri);

    // Hekim silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    // Hekim kaydını ve giriş hesabını birlikte siler
    Task<string?> VeterinerSilAsync(int id);
}

// Yönetimdeki hekim listesinin bir satırı, hepsi tek sorguyla gelir
public record VeterinerOzeti(int Id, string Ad, string Soyad, string Eposta, string KlinikAdi,
    List<string> Uzmanliklar, int HizmetSayisi);
