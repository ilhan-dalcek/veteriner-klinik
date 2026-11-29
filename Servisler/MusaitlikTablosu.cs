namespace VeterinerKlinik.Servisler;

// Bir hekimin haftalık müsaitliği: pazartesiden pazara günler ve formdaki 15'er dakikalık saat seçenekleri
public record MusaitlikTablosu(int HekimId, string HekimAdi, string KlinikAdi,
    List<MusaitlikGunu> Gunler, List<TimeOnly> SaatSecenekleri);
