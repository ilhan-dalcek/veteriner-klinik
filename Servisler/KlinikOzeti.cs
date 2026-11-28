namespace VeterinerKlinik.Servisler;

// Yönetimdeki klinik listesinin bir satırı; hizmet ve hekim sayısı veritabanında sayılır
public record KlinikOzeti(int Id, string Ad, string Adres, string Telefon, int HizmetSayisi, int HekimSayisi);
