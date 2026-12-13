using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Randevu işlemleri. Web formu, API ve MCP aynı metodu çağırır
// Oluşturma, değiştirme ve silme yapamazsa nedenini döndürür
public interface IRandevuServisi
{
    // Randevu formu için hizmet: kliniği, çalışma saatleri ve hekimleriyle gelir
    Task<Hizmet?> HizmetVeHekimleriGetirAsync(int hizmetId);

    // Kurallar sırayla denenir: hekim bu hizmeti veriyor mu, saat geçmişte mi, hekim müsait mi,
    // çakışan randevu var mı, hayvan bu üyenin mi
    // Uygunsa randevu Bekliyor durumunda kaydedilir
    Task<string?> RandevuOlusturAsync(Randevu randevu, string sahipId);

    // Üyenin randevuları hayvan, hekim, hizmet ve klinikle, en yenisi en üstte
    Task<List<Randevu>> RandevulariListeleAsync(string sahipId);

    // API için üyenin tek randevusu, başka üyenin randevusuysa null
    Task<Randevu?> UyeninRandevusunuGetirAsync(int id, string sahipId);

    // Üyenin saati gelmemiş Bekliyor randevusu, yoksa null
    Task<Randevu?> BekleyenRandevuGetirAsync(int id, string sahipId);

    // Hekim, tarih, saat ve hayvan değişir, hizmet değişmez. Kurallar yeniden denenir
    Task<string?> RandevuGuncelleAsync(Randevu guncel, string sahipId);

    // Saati gelmemiş Bekliyor ya da Onaylandı randevu iptal edilir, yoksa false
    Task<bool> RandevuIptalEtAsync(int id, string sahipId);

    // Hekimin kendi randevuları: onay bekleyenler, bugünküler ya da hepsi
    Task<List<Randevu>> HekiminRandevulariniListeleAsync(int hekimId, RandevuSuzgeci suzgec);

    // Menüdeki rozet için, giriş yapan hekimin onay bekleyen randevularının sayısı
    Task<int> OnayBekleyenSayisiAsync(string kullaniciId);

    // Yönetim için bütün randevular, en yenisi en üstte
    Task<List<Randevu>> TumRandevulariListeleAsync();

    // Yönetimdeki silme sayfası için tek randevu, bulunamazsa null
    Task<Randevu?> RandevuGetirAsync(int id);

    // Bekliyor randevu Onaylandı ya da Reddedildi olur, böyle randevu yoksa false
    // Hekim kendi numarasını verir, admin null verir ve hepsini yanıtlayabilir
    Task<bool> RandevuOnaylaAsync(int id, int? hekimId);
    Task<bool> RandevuReddetAsync(int id, int? hekimId);

    // Hekimin saati gelmiş Onaylandı randevusu Tamamlandı olur, yoksa false
    Task<bool> RandevuTamamlaAsync(int id, int hekimId);

    // Randevu silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    Task<string?> RandevuSilAsync(int id);
}

// Hekimin Randevularım sayfasındaki listeler, seçim yoksa ilk değer (Bekleyen) gelir
public enum RandevuSuzgeci
{
    Bekleyen,
    Bugun,
    Tumu
}
