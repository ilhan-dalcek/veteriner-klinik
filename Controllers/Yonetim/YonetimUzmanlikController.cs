using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelinde hekimlerin uzmanlık alanları; yalnızca Admin rolü girebilir
[Authorize(Roles = Roller.Admin)]
public class YonetimUzmanlikController : Controller
{
    private readonly IUzmanlikServisi _uzmanlikServisi;

    public YonetimUzmanlikController(IUzmanlikServisi uzmanlikServisi)
    {
        _uzmanlikServisi = uzmanlikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var uzmanliklar = await _uzmanlikServisi.UzmanliklariListeleAsync();
        return View(uzmanliklar);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View("Form", new UzmanlikFormVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(UzmanlikFormVM model)
    {
        // Yeni kaydın numarasını veritabanı verir; formdan gelen değer kullanılmaz
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var hata = await _uzmanlikServisi.UzmanlikEkleAsync(new UzmanlikAlani { Ad = model.Ad.Trim() });
        if (hata != null)
        {
            ModelState.AddModelError(nameof(model.Ad), hata);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var uzmanlik = await _uzmanlikServisi.UzmanlikGetirAsync(id);
        if (uzmanlik == null)
        {
            return NotFound();
        }

        return View("Form", new UzmanlikFormVM { Id = uzmanlik.Id, Ad = uzmanlik.Ad });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, UzmanlikFormVM model)
    {
        // Düzenlenen uzmanlığın numarası adresten gelir (Duzenle/5)
        model.Id = id;

        var uzmanlik = await _uzmanlikServisi.UzmanlikGetirAsync(id);
        if (uzmanlik == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var hata = await _uzmanlikServisi.UzmanlikGuncelleAsync(new UzmanlikAlani { Id = id, Ad = model.Ad.Trim() });
        if (hata != null)
        {
            ModelState.AddModelError(nameof(model.Ad), hata);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // Silme onay sayfası; uzmanlık hekimlerde kullanılıyorsa kaç hekimden kalkacağı yazılır
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var uzmanlik = await _uzmanlikServisi.UzmanlikGetirAsync(id);
        if (uzmanlik == null)
        {
            return NotFound();
        }

        ViewBag.SilmeUyarisi = await _uzmanlikServisi.SilmeUyarisiAsync(id);
        return View(uzmanlik);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var silindi = await _uzmanlikServisi.UzmanlikSilAsync(id);
        if (!silindi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Uzmanlık alanı silindi.";
        return RedirectToAction(nameof(Index));
    }
}
