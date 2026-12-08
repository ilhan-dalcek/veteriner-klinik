using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelinde bütün hekimlerin randevuları: onaylama, reddetme ve silme; yalnızca Admin rolü girebilir
[Authorize(Roles = Roller.Admin)]
public class YonetimRandevuController : Controller
{
    private readonly IRandevuServisi _randevuServisi;

    public YonetimRandevuController(IRandevuServisi randevuServisi)
    {
        _randevuServisi = randevuServisi;
    }

    public async Task<IActionResult> Index()
    {
        var randevular = await _randevuServisi.TumRandevulariListeleAsync();
        return View(randevular);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        // Admin her hekimin randevusunu yanıtlayabilir; bu yüzden hekim numarası yerine null verilir
        var onaylandi = await _randevuServisi.RandevuOnaylaAsync(id, null);
        if (!onaylandi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Randevu onaylandı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var reddedildi = await _randevuServisi.RandevuReddetAsync(id, null);
        if (!reddedildi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Randevu reddedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var randevu = await _randevuServisi.RandevuGetirAsync(id);
        if (randevu == null)
        {
            return NotFound();
        }

        ViewBag.SilmeEngeli = await _randevuServisi.SilmeEngeliAsync(id);
        return View(randevu);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var engel = await _randevuServisi.RandevuSilAsync(id);
        if (engel != null)
        {
            // Onay sayfası açıkken muayene notu girilmiş olabilir; sayfa nedeniyle yeniden açılır, randevu silinmişse 404 döner
            return RedirectToAction(nameof(Sil), new { id });
        }

        TempData["Mesaj"] = "Randevu silindi.";
        return RedirectToAction(nameof(Index));
    }
}
