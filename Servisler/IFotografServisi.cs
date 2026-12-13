namespace VeterinerKlinik.Servisler;

// Hayvan fotoğraflarını wwwroot dışındaki bir klasörde saklar
// Dosyalar adresle açılamaz, sahipliği kontrol eden action gönderir
public interface IFotografServisi
{
    // Dosyayı yeni ve rastgele bir adla kaydeder, bu adı döndürür
    Task<string> KaydetAsync(IFormFile dosya);

    // Dosya varsa siler, ad boşsa bir şey yapmaz
    void Sil(string? dosyaAdi);

    // Dosyanın diskteki tam yolu, dosya yoksa null
    string? YolGetir(string dosyaAdi);

    // Tarayıcıya bildirilecek içerik türü: image/jpeg ya da image/png
    string IcerikTuru(string dosyaAdi);
}
