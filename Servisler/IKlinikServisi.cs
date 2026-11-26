using VeterinerKlinik.Models;

namespace VeterinerKlinik.Servisler;

// Klinik işlemleri; MVC sayfaları, API ve MCP aynı servisi kullanır
public interface IKlinikServisi
{
    // Klinikleri ada göre sıralı getirir
    Task<List<Klinik>> KlinikleriListeleAsync();
}
