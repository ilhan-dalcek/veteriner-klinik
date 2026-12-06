using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Randevu işlemleri; web formu, API ve MCP aynı metodu çağırır.
// Oluşturma ya da değiştirme işlemi yapamazsa nedenini döndürür, yaparsa null döner.
public interface IRandevuServisi
{
    // Randevu formu için hizmet: kliniği, kliniğin çalışma saatleri ve hizmeti veren hekimlerle; bulunamazsa null
    Task<Hizmet?> HizmetVeHekimleriGetirAsync(int hizmetId);

    // Kurallar sırayla kontrol edilir: hekim bu hizmeti veriyor mu, saat geçmişte mi, hekim müsait mi,
    // çakışan randevu var mı, hayvan bu üyenin mi. Uygunsa randevu Bekliyor durumunda kaydedilir.
    Task<string?> RandevuOlusturAsync(Randevu randevu, string sahipId);

    // Üyenin randevuları hayvan, hekim, hizmet ve klinikle birlikte; en yeni tarihli en üstte
    Task<List<Randevu>> RandevulariListeleAsync(string sahipId);

    // Üyenin Bekliyor durumundaki, saati gelmemiş randevusu; yoksa null
    Task<Randevu?> BekleyenRandevuGetirAsync(int id, string sahipId);

    // Hekim, tarih, saat ve hayvan değişir, hizmet değişmez; kurallar randevu alırken olduğu gibi yeniden denenir
    Task<string?> RandevuGuncelleAsync(Randevu guncel, string sahipId);

    // Bekliyor ya da Onaylandı durumundaki, saati gelmemiş randevu İptal edildi olur; böyle bir randevu yoksa false
    Task<bool> RandevuIptalEtAsync(int id, string sahipId);
}
