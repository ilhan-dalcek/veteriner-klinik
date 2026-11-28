namespace VeterinerKlinik.Servisler;

// Uzmanlık listesinin bir satırı; hekim sayısı veritabanında sayılır
public record UzmanlikOzeti(int Id, string Ad, int HekimSayisi);
