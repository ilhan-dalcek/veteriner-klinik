using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Hekimlerin müsaitlik saatleri, Ekle ve Sil yapamazsa nedenini döndürür
public interface IMusaitlikServisi
{
    // Hekimin haftası: her gün kliniğin saati ve hekimin aralıkları. Hekim yoksa null
    Task<MusaitlikTablosu?> TabloyuGetirAsync(int hekimId);

    // Sıra, 15'in katı, kliniğin o günkü saatleri ve aynı gündeki diğer aralıklar kontrol edilir
    Task<string?> AralikEkleAsync(MusaitlikSaati aralik);

    // Aralık kendi hekiminin numarasıyla bulunur, ileri tarihli randevusu varsa silinmez
    Task<string?> AralikSilAsync(int hekimId, int aralikId);
}

// Hekimin haftalık müsaitliği: pazartesiden pazara günler ve formdaki saat seçenekleri
public record MusaitlikTablosu(string HekimAdi, string KlinikAdi,
    List<MusaitlikGunu> Gunler, List<TimeOnly> SaatSecenekleri);

// Müsaitlik tablosunun bir günü: kliniğin o günkü saati (kapalıysa null) ve hekimin o günkü aralıkları
public record MusaitlikGunu(DayOfWeek Gun, CalismaSaati? KlinikSaati, List<MusaitlikSaati> Araliklar);
