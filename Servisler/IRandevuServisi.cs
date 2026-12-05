using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Randevu işlemleri; web formu, API ve MCP aynı metodu çağırır.
// Oluşturma işlemi yapamazsa nedenini döndürür, yaparsa null döner.
public interface IRandevuServisi
{
    // Randevu formu için hizmet: kliniği, kliniğin çalışma saatleri ve hizmeti veren hekimlerle; bulunamazsa null
    Task<Hizmet?> HizmetVeHekimleriGetirAsync(int hizmetId);

    // Kurallar sırayla kontrol edilir: hekim bu hizmeti veriyor mu, saat geçmişte mi, hekim müsait mi,
    // çakışan randevu var mı, hayvan bu üyenin mi. Uygunsa randevu Bekliyor durumunda kaydedilir.
    Task<string?> RandevuOlusturAsync(Randevu randevu, string sahipId);
}
