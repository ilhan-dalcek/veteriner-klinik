using VeterinerKlinik.Dtos;

namespace VeterinerKlinik.Servisler;

// Yönetim raporları, rapor API'si bu servisi çağırır
public interface IRaporServisi
{
    // Hizmete göre randevu sayısı ve ciro, boş süzgeç uygulanmaz
    // Verilen numarada klinik yoksa null döner
    Task<List<HizmetRaporuDto>?> HizmetRaporuGetirAsync(int? klinikId, DateOnly? baslangic, DateOnly? bitis);
}
