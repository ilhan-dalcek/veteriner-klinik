using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Aşı kayıtları. Üye yalnızca kendi girdiği (Sahip beyanı) kaydı değiştirebilir
public interface IAsiServisi
{
    // Hayvanıyla birlikte gelir, başkasının ya da kliniğin kaydıysa null döner
    Task<AsiKaydi?> SahipKaydiGetirAsync(int id, string sahipId);

    Task AsiEkleAsync(AsiKaydi asi);

    // Aşı adını ve tarihleri günceller, üye bu kaydı değiştiremiyorsa false döner
    Task<bool> AsiGuncelleAsync(AsiKaydi guncel, string sahipId);

    // Kayıt bu üyenin değiştirebileceği bir kayıt değilse hiçbir şey silinmez, false döner
    Task<bool> AsiSilAsync(int id, string sahipId);
}
