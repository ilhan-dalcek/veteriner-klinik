using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Controllers;

// Üyenin favori hekimleri; liste veritabanında değil session'da, hekim numaraları olarak tutulur
[Authorize(Roles = Roller.Uye)]
public class FavoriController : Controller
{
    // Session'daki listenin anahtarı; hekim kartı da hekimin favoride olup olmadığını bununla okur
    public const string FavoriAnahtari = "FavoriHekimler";

    private readonly IVeterinerServisi _veterinerServisi;

    public FavoriController(IVeterinerServisi veterinerServisi)
    {
        _veterinerServisi = veterinerServisi;
    }

    public async Task<IActionResult> Index()
    {
        var idler = HttpContext.Session.NesneOku<List<int>>(FavoriAnahtari) ?? new List<int>();
        var hekimler = await _veterinerServisi.FavoriHekimleriGetirAsync(idler);

        // Bu arada silinen bir hekim varsa session'daki listeden de çıkarılır
        if (hekimler.Count < idler.Count)
        {
            var kalanlar = hekimler.Select(hekim => hekim.Id).ToList();
            HttpContext.Session.NesneYaz(FavoriAnahtari, kalanlar);
        }

        return View(hekimler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(int id, string? donusAdresi)
    {
        var hekim = await _veterinerServisi.VeterinerGetirAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }

        var idler = HttpContext.Session.NesneOku<List<int>>(FavoriAnahtari) ?? new List<int>();
        if (!idler.Contains(id))
        {
            idler.Add(id);
            HttpContext.Session.NesneYaz(FavoriAnahtari, idler);
        }

        TempData["Mesaj"] = $"Vet. Hek. {hekim.Ad} {hekim.Soyad} favorilere eklendi.";
        return GeriDon(donusAdresi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikar(int id, string? donusAdresi)
    {
        var hekim = await _veterinerServisi.VeterinerGetirAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }

        var idler = HttpContext.Session.NesneOku<List<int>>(FavoriAnahtari) ?? new List<int>();
        idler.Remove(id);
        HttpContext.Session.NesneYaz(FavoriAnahtari, idler);

        TempData["Mesaj"] = $"Vet. Hek. {hekim.Ad} {hekim.Soyad} favorilerden çıkarıldı.";
        return GeriDon(donusAdresi);
    }

    // Düğmeye basılan sayfaya dönülür; yalnızca site içindeki bir adrese yönlendirilir
    private IActionResult GeriDon(string? donusAdresi)
    {
        if (Url.IsLocalUrl(donusAdresi))
        {
            return LocalRedirect(donusAdresi);
        }
        return RedirectToAction(nameof(Index));
    }
}
