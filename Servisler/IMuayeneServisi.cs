using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Muayene notları. Hekim yalnızca kendi tamamladığı randevuya not girer
// Üye yalnızca kendi hayvanının notlarını görür
public interface IMuayeneServisi
{
    // Hekimin tamamladığı randevu, hayvanı, hizmeti ve varsa notuyla. Yoksa null
    Task<Randevu?> TamamlananRandevuGetirAsync(int randevuId, int hekimId);

    // Not yoksa eklenir, varsa güncellenir. Hekimin böyle bir randevusu yoksa false
    Task<bool> NotKaydetAsync(Muayene muayene, int hekimId);

    // Hayvanın notu girilmiş randevuları hekim ve hizmetle, en yenisi en üstte
    Task<List<Randevu>> MuayeneGecmisiGetirAsync(int hayvanId, string sahipId);
}
