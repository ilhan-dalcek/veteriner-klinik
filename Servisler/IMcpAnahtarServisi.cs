namespace VeterinerKlinik.Servisler;

// Üyenin MCP anahtarı; yapay zekâ asistanı /mcp adresine bu anahtarla bağlanır
public interface IMcpAnahtarServisi
{
    // Kullanıcının daha önce oluşturduğu bir anahtar var mı
    Task<bool> AnahtarVarMiAsync(string kullaniciId);

    // Yeni anahtar üretir ve döndürür, varsa eski anahtar o anda geçersiz olur; kullanıcı yoksa null
    Task<string?> YeniAnahtarOlusturAsync(string kullaniciId);

    // Anahtar bir kullanıcıya aitse onun Id'si, değilse null
    Task<string?> AnahtarSahibiniBulAsync(string anahtar);
}
