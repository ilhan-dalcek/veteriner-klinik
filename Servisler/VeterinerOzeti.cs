namespace VeterinerKlinik.Servisler;

// Yönetimdeki hekim listesinin bir satırı; uzmanlık adları, hizmet sayısı ve haftalık müsaitlik aynı sorguyla gelir
public record VeterinerOzeti(int Id, string Ad, string Soyad, string Eposta, string KlinikAdi,
    List<string> Uzmanliklar, int HizmetSayisi, int HaftalikDakika);
