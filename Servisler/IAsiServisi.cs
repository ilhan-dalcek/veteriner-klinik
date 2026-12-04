using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Aşı kayıtları; üye yalnızca kendi hayvanına kendisinin girdiği (Sahip beyanı) kaydı değiştirebilir
public interface IAsiServisi
{
    // Hayvan bilgisiyle gelir; kayıt yoksa, başka üyenin hayvanına aitse ya da kliniğin girdiği kayıtsa null
    Task<AsiKaydi?> SahipKaydiGetirAsync(int id, string sahipId);

    Task AsiEkleAsync(AsiKaydi asi);

    // Aşı adını ve tarihleri günceller; kayıt bu üyenin değiştirebileceği bir kayıt değilse false döner
    Task<bool> AsiGuncelleAsync(AsiKaydi guncel, string sahipId);

    // Kayıt bu üyenin değiştirebileceği bir kayıt değilse hiçbir şey silinmez, false döner
    Task<bool> AsiSilAsync(int id, string sahipId);
}
