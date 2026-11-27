namespace VeterinerKlinik.Servisler;

// Yönetimdeki klinik listesinin bir satırı; hizmet sayısı veritabanında sayılır
public record KlinikOzeti(int Id, string Ad, string Adres, string Telefon, int HizmetSayisi);
