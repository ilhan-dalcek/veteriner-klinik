using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Hekim işlemleri; Ekle, Guncelle ve Sil işlemi yapamazsa nedenini döndürür, yaparsa null döner
public interface IVeterinerServisi
{
    // Klinik adına, sonra hekim adına göre sıralı; klinikId ya da uzmanlikId verilirse liste süzülür
    Task<List<VeterinerOzeti>> VeterinerleriListeleAsync(int? klinikId, int? uzmanlikId);

    // Kliniği, hesabı, uzmanlıkları ve hizmetleriyle tek hekim; bulunamazsa null
    Task<Veteriner?> VeterinerGetirAsync(int id);

    // Giriş yapan hesaba bağlı hekim (hekim paneli için); hesabın hekim kaydı yoksa null
    Task<Veteriner?> KullanicininHekiminiGetirAsync(string kullaniciId);

    // Favori sayfası için numaraları verilen hekimler; kliniğe, sonra hekim adına göre sıralı
    Task<List<Veteriner>> FavoriHekimleriGetirAsync(List<int> idler);

    // Hekimin giriş hesabını açar, Veteriner rolünü verir ve hekim kaydını ekler
    Task<string?> VeterinerEkleAsync(Veteriner hekim, string eposta, string sifre,
        List<int> uzmanlikIdleri, List<int> hizmetIdleri);

    // Ad, soyad, telefon ve seçimleri günceller; hekimin kliniği ve e-postası değişmez
    Task<string?> VeterinerGuncelleAsync(Veteriner guncel, List<int> uzmanlikIdleri, List<int> hizmetIdleri);

    // Hekim silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    // Hekim kaydını ve giriş hesabını birlikte siler
    Task<string?> VeterinerSilAsync(int id);
}
