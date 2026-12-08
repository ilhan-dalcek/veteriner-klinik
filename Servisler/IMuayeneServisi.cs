using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Muayene notları; hekim yalnızca kendi tamamladığı randevuya not girer, üye yalnızca kendi hayvanının notlarını görür
public interface IMuayeneServisi
{
    // Hekimin tamamladığı randevu: hayvanı, hizmeti ve girildiyse muayene notuyla; böyle bir randevusu yoksa null
    Task<Randevu?> TamamlananRandevuGetirAsync(int randevuId, int hekimId);

    // Randevunun notu yoksa eklenir, varsa güncellenir; hekimin böyle tamamlanmış bir randevusu yoksa false döner
    Task<bool> NotKaydetAsync(Muayene muayene, int hekimId);

    // Üyenin hayvanına muayene notu girilmiş randevular, hekim ve hizmetle birlikte; en yeni tarihli en üstte
    Task<List<Randevu>> MuayeneGecmisiGetirAsync(int hayvanId, string sahipId);
}
