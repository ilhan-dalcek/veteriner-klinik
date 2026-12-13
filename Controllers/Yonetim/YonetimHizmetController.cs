using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelinde kliniklerin hizmetleri
[Authorize(Roles = Roller.Admin)]
public class YonetimHizmetController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IKlinikServisi _klinikServisi;

    public YonetimHizmetController(IHizmetServisi hizmetServisi, IKlinikServisi klinikServisi)
    {
        _hizmetServisi = hizmetServisi;
        _klinikServisi = klinikServisi;
    }

    // klinikId adresten gelir (?klinikId=3), boşsa bütün hizmetler listelenir
    public async Task<IActionResult> Index(int? klinikId)
    {
        await KlinikListesiniHazirlaAsync(klinikId);
        ViewBag.SeciliKlinikId = klinikId;

        var hizmetler = await _hizmetServisi.HizmetleriListeleAsync(klinikId);
        return View(hizmetler);
    }

    // Listede bir klinik seçiliyse yeni hizmet o klinikle başlar
    [HttpGet]
    public async Task<IActionResult> Ekle(int? klinikId)
    {
        await KlinikListesiniHazirlaAsync(klinikId);
        return View("Form", new HizmetFormVM { KlinikId = klinikId, SureDakika = 30 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(HizmetFormVM model)
    {
        // Yeni hizmetin numarasını veritabanı verir
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            await KlinikListesiniHazirlaAsync(model.KlinikId);
            return View("Form", model);
        }

        var hata = await _hizmetServisi.HizmetEkleAsync(FormdanHizmet(model));
        if (hata != null)
        {
            ModelState.AddModelError(nameof(model.Ad), hata);
            await KlinikListesiniHazirlaAsync(model.KlinikId);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} eklendi.";
        return RedirectToAction(nameof(Index), new { klinikId = model.KlinikId });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hizmet = await _hizmetServisi.HizmetGetirAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        // Hizmetin kliniği değiştirilemediği için formda yalnızca adı yazılır
        ViewBag.KlinikAdi = hizmet.Klinik?.Ad;
        return View("Form", new HizmetFormVM
        {
            Id = hizmet.Id,
            KlinikId = hizmet.KlinikId,
            Ad = hizmet.Ad,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, HizmetFormVM model)
    {
        // Numara adresten gelir
        model.Id = id;

        var hizmet = await _hizmetServisi.HizmetGetirAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.KlinikAdi = hizmet.Klinik?.Ad;
            return View("Form", model);
        }

        var hata = await _hizmetServisi.HizmetGuncelleAsync(FormdanHizmet(model));
        if (hata != null)
        {
            ModelState.AddModelError(nameof(model.Ad), hata);
            ViewBag.KlinikAdi = hizmet.Klinik?.Ad;
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} güncellendi.";
        return RedirectToAction(nameof(Index), new { klinikId = hizmet.KlinikId });
    }

    // Hizmet silinemiyorsa nedeni, hekimler veriyorsa uyarı ViewBag ile gönderilir
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var hizmet = await _hizmetServisi.HizmetGetirAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        ViewBag.SilmeEngeli = await _hizmetServisi.SilmeEngeliAsync(id);
        ViewBag.SilmeUyarisi = await _hizmetServisi.SilmeUyarisiAsync(id);
        return View(hizmet);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var engel = await _hizmetServisi.HizmetSilAsync(id);
        if (engel != null)
        {
            // Hizmet silinemediyse onay sayfası nedeniyle tekrar açılır
            return RedirectToAction(nameof(Sil), new { id });
        }

        TempData["Mesaj"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Klinik açılır listesi ViewBag ile görünüme gönderilir
    private async Task KlinikListesiniHazirlaAsync(int? seciliKlinikId)
    {
        var klinikler = await _klinikServisi.KlinikleriListeleAsync();
        ViewBag.Klinikler = new SelectList(klinikler, nameof(Klinik.Id), nameof(Klinik.Ad), seciliKlinikId);
    }

    // Formdan hizmet kaydı oluşturulur, doğrulama geçtiyse boş alan kalmaz
    private static Hizmet FormdanHizmet(HizmetFormVM model)
    {
        return new Hizmet
        {
            Id = model.Id,
            KlinikId = model.KlinikId.GetValueOrDefault(),
            Ad = model.Ad.Trim(),
            SureDakika = model.SureDakika.GetValueOrDefault(),
            Ucret = model.Ucret.GetValueOrDefault()
        };
    }
}
