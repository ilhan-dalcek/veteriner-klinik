using System.Diagnostics;

namespace VeterinerKlinik.AraKatmanlar;

// Her sayfa ve API isteğini yöntemi, adresi, sonucu ve süresiyle uygulama günlüğüne yazar
// Örnek satır: GET /Hesap/Giris 200 - 12 ms (Visual Studio'da Output penceresinde görünür)
public class IstekGunlugu
{
    private readonly RequestDelegate _sonraki;
    private readonly ILogger<IstekGunlugu> _gunluk;

    public IstekGunlugu(RequestDelegate sonraki, ILogger<IstekGunlugu> gunluk)
    {
        _sonraki = sonraki;
        _gunluk = gunluk;
    }

    public async Task InvokeAsync(HttpContext baglam)
    {
        var yol = baglam.Request.Path.Value ?? string.Empty;

        // css, js, resim gibi dosyalar ve geliştirme araçlarının istekleri yazılmaz
        if (Path.HasExtension(yol) || yol.StartsWith("/_", StringComparison.Ordinal))
        {
            await _sonraki(baglam);
            return;
        }

        var sure = Stopwatch.StartNew();
        // Sonraki adımlarda hata çıkarsa istek 500 olarak yazılır
        var durumKodu = StatusCodes.Status500InternalServerError;
        try
        {
            await _sonraki(baglam);
            durumKodu = baglam.Response.StatusCode;
        }
        finally
        {
            sure.Stop();
            _gunluk.LogInformation("{Yontem} {Adres} {DurumKodu} - {Sure} ms",
                baglam.Request.Method, yol, durumKodu, sure.ElapsedMilliseconds);
        }
    }
}
