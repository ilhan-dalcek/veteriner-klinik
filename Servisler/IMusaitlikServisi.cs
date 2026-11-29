using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Hekimlerin müsaitlik saatleri; Ekle ve Sil işlemi yapamazsa nedenini döndürür, yaparsa null döner
public interface IMusaitlikServisi
{
    // Hekimin haftası: her gün için kliniğin saati ve hekimin aralıkları; hekim bulunamazsa null
    Task<MusaitlikTablosu?> TabloyuGetirAsync(int hekimId);

    // Sıra, 15'in katı, kliniğin o günkü saatleri ve aynı gündeki diğer aralıklar kontrol edilir
    Task<string?> AralikEkleAsync(MusaitlikSaati aralik);

    // Aralık yalnızca kendi hekiminin numarasıyla bulunur; içinde ileri tarihli randevu varsa silinmez
    Task<string?> AralikSilAsync(int hekimId, int aralikId);
}
