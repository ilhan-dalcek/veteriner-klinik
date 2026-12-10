using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IMcpAnahtarServisi'nin veritabanıyla çalışan hâli
// Veritabanına anahtarın kendisi değil SHA-256 özeti yazılır; veritabanı ele geçse bile anahtar ele geçmez
public class McpAnahtarServisi : IMcpAnahtarServisi
{
    private readonly VeriTabani _veriTabani;

    public McpAnahtarServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<bool> AnahtarVarMiAsync(string kullaniciId)
    {
        return await _veriTabani.Users
            .AnyAsync(kullanici => kullanici.Id == kullaniciId && kullanici.McpAnahtarOzeti != null);
    }

    public async Task<string?> YeniAnahtarOlusturAsync(string kullaniciId)
    {
        var kullanici = await _veriTabani.Users.FindAsync(kullaniciId);
        if (kullanici == null)
        {
            return null;
        }

        // 32 rastgele bayt, 64 karakterlik onaltılık (hex) metin olur; tahmin edilemez
        var anahtar = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        // Eski özetin yerine yenisi yazılır; eski anahtarla gelen istek artık kimseye eşleşmez
        kullanici.McpAnahtarOzeti = OzetHesapla(anahtar);
        await _veriTabani.SaveChangesAsync();
        return anahtar;
    }

    public async Task<string?> AnahtarSahibiniBulAsync(string anahtar)
    {
        var ozet = OzetHesapla(anahtar);
        return await _veriTabani.Users
            .Where(kullanici => kullanici.McpAnahtarOzeti == ozet)
            .Select(kullanici => kullanici.Id)
            .FirstOrDefaultAsync();
    }

    // Aynı anahtar her seferinde aynı özeti verir, bu yüzden özetle arama yapılabilir; özetten anahtar geri bulunamaz
    private static string OzetHesapla(string anahtar)
    {
        var ozet = SHA256.HashData(Encoding.UTF8.GetBytes(anahtar));
        return Convert.ToHexString(ozet);
    }
}
