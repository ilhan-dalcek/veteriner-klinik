using System.Security.Claims;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.AraKatmanlar;

// /mcp adresine gelen isteklerde üyenin kişisel anahtarını denetler
// Anahtar "Authorization: Bearer <anahtar>" başlığıyla gelir; geçerli değilse istek 401 ile burada durur
public class McpAnahtarDenetimi
{
    private readonly RequestDelegate _sonraki;

    public McpAnahtarDenetimi(RequestDelegate sonraki)
    {
        _sonraki = sonraki;
    }

    // Middleware uygulama boyunca tek nesnedir; her istekte yeniden oluşan servis bu yüzden kurucuda değil burada alınır
    public async Task InvokeAsync(HttpContext baglam, IMcpAnahtarServisi mcpAnahtarServisi)
    {
        // Sayfalar ve REST API bu denetime girmez; onları giriş çerezi açar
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
            // Sıradakine devredilmez (short-circuit); gövde yazıldığı için Türkçe durum sayfası da araya girmez
            baglam.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await baglam.Response.WriteAsJsonAsync(new { hata = "Geçerli bir MCP anahtarı gerekli." });
            return;
        }

        // İstek anahtarın sahibi olan üye adına çalışır; MCP araçları üyenin Id'sini bu kimlikten okur
        var talepler = new[] { new Claim(ClaimTypes.NameIdentifier, uyeId) };
        baglam.User = new ClaimsPrincipal(new ClaimsIdentity(talepler, "McpAnahtari"));

        await _sonraki(baglam);
    }
}
