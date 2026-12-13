namespace VeterinerKlinik.Servisler;

// Üyenin MCP anahtarı, yapay zeka asistanı /mcp adresine bununla bağlanır
public interface IMcpAnahtarServisi
{
    // Kullanıcının daha önce oluşturduğu bir anahtar var mı
    Task<bool> AnahtarVarMiAsync(string kullaniciId);

    // Yeni anahtar üretip döndürür, eski anahtar geçersiz olur. Kullanıcı yoksa null
    Task<string?> YeniAnahtarOlusturAsync(string kullaniciId);

    // Anahtar bir kullanıcıya aitse onun Id'si, değilse null
    Task<string?> AnahtarSahibiniBulAsync(string anahtar);
}
