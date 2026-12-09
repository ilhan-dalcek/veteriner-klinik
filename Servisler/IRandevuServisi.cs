using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Randevu işlemleri; web formu, API ve MCP aynı metodu çağırır.
// Oluşturma, değiştirme ya da silme işlemi yapamazsa nedenini döndürür, yaparsa null döner.
public interface IRandevuServisi
{
    // Randevu formu için hizmet: kliniği, kliniğin çalışma saatleri ve hizmeti veren hekimlerle; bulunamazsa null
    Task<Hizmet?> HizmetVeHekimleriGetirAsync(int hizmetId);

    // Kurallar sırayla kontrol edilir: hekim bu hizmeti veriyor mu, saat geçmişte mi, hekim müsait mi,
    // çakışan randevu var mı, hayvan bu üyenin mi. Uygunsa randevu Bekliyor durumunda kaydedilir.
    Task<string?> RandevuOlusturAsync(Randevu randevu, string sahipId);

    // Üyenin randevuları hayvan, hekim, hizmet ve klinikle birlikte; en yeni tarihli en üstte
    Task<List<Randevu>> RandevulariListeleAsync(string sahipId);

    // Üyenin tek randevusu hayvan, hekim ve hizmetle birlikte (randevu API'si için); başka üyenin randevusuysa null
    Task<Randevu?> UyeninRandevusunuGetirAsync(int id, string sahipId);

    // Üyenin Bekliyor durumundaki, saati gelmemiş randevusu; yoksa null
    Task<Randevu?> BekleyenRandevuGetirAsync(int id, string sahipId);

    // Hekim, tarih, saat ve hayvan değişir, hizmet değişmez; kurallar randevu alırken olduğu gibi yeniden denenir
    Task<string?> RandevuGuncelleAsync(Randevu guncel, string sahipId);

    // Bekliyor ya da Onaylandı durumundaki, saati gelmemiş randevu İptal edildi olur; böyle bir randevu yoksa false
    Task<bool> RandevuIptalEtAsync(int id, string sahipId);

    // Hekimin kendi randevuları: onay bekleyenler, bugünküler ya da hepsi
    Task<List<Randevu>> HekiminRandevulariniListeleAsync(int hekimId, RandevuSuzgeci suzgec);

    // Menüdeki rozet için, giriş yapan hekimin onay bekleyen randevularının sayısı
    Task<int> OnayBekleyenSayisiAsync(string kullaniciId);

    // Yönetim için bütün hekimlerin randevuları; en yeni tarihli en üstte
    Task<List<Randevu>> TumRandevulariListeleAsync();

    // Hayvanı, sahibi, hekimi ve hizmetiyle tek randevu (yönetimdeki silme sayfası için); bulunamazsa null
    Task<Randevu?> RandevuGetirAsync(int id);

    // Bekliyor durumundaki randevu Onaylandı ya da Reddedildi olur; böyle bir randevu yoksa false döner.
    // Hekim kendi numarasını verir ve yalnızca kendi randevusunu yanıtlar; admin null verir, hepsini yanıtlayabilir.
    Task<bool> RandevuOnaylaAsync(int id, int? hekimId);
    Task<bool> RandevuReddetAsync(int id, int? hekimId);

    // Hekimin Onaylandı durumundaki, saati gelmiş randevusu Tamamlandı olur; böyle bir randevusu yoksa false döner
    Task<bool> RandevuTamamlaAsync(int id, int hekimId);

    // Randevu silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    Task<string?> RandevuSilAsync(int id);
}
