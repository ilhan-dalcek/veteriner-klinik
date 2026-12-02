namespace VeterinerKlinik.Servisler;

// IFotografServisi'nin dosyaları proje klasöründeki Yuklemeler altında tutan hâli
public class FotografServisi : IFotografServisi
{
    private readonly string _klasor;

    public FotografServisi(IWebHostEnvironment ortam)
    {
        // Yuklemeler klasörü wwwroot'un dışında durur ve .gitignore'da olduğu için repoya girmez
        _klasor = Path.Combine(ortam.ContentRootPath, "Yuklemeler");
    }

    public async Task<string> KaydetAsync(IFormFile dosya)
    {
        Directory.CreateDirectory(_klasor);

        // Kullanıcının verdiği dosya adı kullanılmaz, yalnızca uzantısı alınır ([IzinliResim] uzantıyı denetledi)
        var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
        var dosyaAdi = Guid.NewGuid().ToString("N") + uzanti;

        using (var akis = new FileStream(Path.Combine(_klasor, dosyaAdi), FileMode.CreateNew))
        {
            await dosya.CopyToAsync(akis);
        }

        return dosyaAdi;
    }

    public void Sil(string? dosyaAdi)
    {
        if (string.IsNullOrEmpty(dosyaAdi))
        {
            return;
        }

        var yol = YolGetir(dosyaAdi);
        if (yol != null)
        {
            File.Delete(yol);
        }
    }

    public string? YolGetir(string dosyaAdi)
    {
        // Ad veritabanından gelir; yine de klasör dışını gösteren bir ad (..\dosya) kabul edilmez
        if (Path.GetFileName(dosyaAdi) != dosyaAdi)
        {
            return null;
        }

        var yol = Path.Combine(_klasor, dosyaAdi);
        if (!File.Exists(yol))
        {
            return null;
        }

        return yol;
    }

    public string IcerikTuru(string dosyaAdi)
    {
        if (Path.GetExtension(dosyaAdi) == ".png")
        {
            return "image/png";
        }

        return "image/jpeg";
    }
}
