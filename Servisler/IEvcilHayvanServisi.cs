using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Üyenin evcil hayvanları. Hayvan yalnızca numarasıyla değil sahibiyle birlikte aranır;
// böylece adresteki numarayı değiştiren üye başkasının hayvanına ulaşamaz.
public interface IEvcilHayvanServisi
{
    // Üyenin hayvanları ada göre sıralı
    Task<List<EvcilHayvan>> HayvanlariListeleAsync(string sahipId);

    // Hayvan yoksa ya da bu üyenin değilse null
    Task<EvcilHayvan?> HayvanGetirAsync(int id, string sahipId);

    // Detay sayfası için hayvan, aşı kayıtlarıyla birlikte; yoksa ya da bu üyenin değilse null
    Task<EvcilHayvan?> HayvanDetayGetirAsync(int id, string sahipId);

    // MCP araçları için üyenin bu adlı hayvanları, aşı kayıtlarıyla; aynı adda birden çok hayvan olabilir
    Task<List<EvcilHayvan>> AdlaHayvanlariGetirAsync(string ad, string sahipId);

    Task HayvanEkleAsync(EvcilHayvan hayvan);

    // Ad, tür, ırk, doğum tarihi, kilo ve yeni yüklendiyse fotoğraf adını günceller; hayvan bu üyenin değilse false döner
    Task<bool> HayvanGuncelleAsync(EvcilHayvan guncel, string sahipId);

    // Hayvan silinemiyorsa nedenini, silinebiliyorsa null döndürür
    Task<string?> SilmeEngeliAsync(int id);

    // Hayvanın aşı kayıtları varsa silme onayında gösterilecek uyarı, yoksa null
    Task<string?> SilmeUyarisiAsync(int id);

    // Silinemiyorsa nedenini döndürür; hayvan bu üyenin değilse hiçbir şey silinmez
    Task<string?> HayvanSilAsync(int id, string sahipId);
}
