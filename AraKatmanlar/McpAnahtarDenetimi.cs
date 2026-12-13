using System.Security.Claims;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.AraKatmanlar;

// /mcp adresine gelen isteklerde üyenin kişisel anahtarını denetler
// Anahtar Authorization: Bearer başlığıyla gelir, geçersizse 401 döner
public class McpAnahtarDenetimi
{
    private readonly RequestDelegate _sonraki;

    public McpAnahtarDenetimi(RequestDelegate sonraki)
    {
        _sonraki = sonraki;
    }

    // Middleware tek nesne olduğu için servis kurucuda değil burada alınır
    public async Task InvokeAsync(HttpContext baglam, IMcpAnahtarServisi mcpAnahtarServisi)
    {
        // Sayfalar ve REST API bu denetime girmez, onlarda giriş çerezi kullanılır
        if (!baglam.Request.Path.StartsWithSegments("/mcp"))
        {
            await _sonraki(baglam);
            return;
        }

        string? baslik = baglam.Request.Headers.Authorization;
        var onEk = "Bearer ";
        string? uyeId = null;
        if (baslik != null && baslik.StartsWith(onEk, StringComparison.OrdinalIgnoreCase))
        {
            var anahtar = baslik.Substring(onEk.Length).Trim();
            uyeId = await mcpAnahtarServisi.AnahtarSahibiniBulAsync(anahtar);
        }

        if (uyeId == null)
        {
            // İstek burada biter, gövde yazıldığı için hata sayfası araya girmez
            baglam.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await baglam.Response.WriteAsJsonAsync(new { hata = "Geçerli bir MCP anahtarı gerekli." });
            return;
        }

        // İstek anahtarın sahibi adına çalışır, MCP araçları üyenin Id'sini buradan okur
        var talepler = new[] { new Claim(ClaimTypes.NameIdentifier, uyeId) };
        baglam.User = new ClaimsPrincipal(new ClaimsIdentity(talepler, "McpAnahtari"));

        await _sonraki(baglam);
    }
}
