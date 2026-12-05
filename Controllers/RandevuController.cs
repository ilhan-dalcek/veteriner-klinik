using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Controllers;

// Üyenin randevu alma sayfası; yalnızca Üye rolü girer. Kurallar RandevuServisi'ndedir.
[Authorize(Roles = Roller.Uye)]
public class RandevuController : Controller
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public RandevuController(IRandevuServisi randevuServisi, IHizmetServisi hizmetServisi,
        IEvcilHayvanServisi hayvanServisi, UserManager<Kullanici> kullaniciYoneticisi)
    {
        _randevuServisi = randevuServisi;
        _hizmetServisi = hizmetServisi;
        _hayvanServisi = hayvanServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Hizmet adresten gelir: Randevu/Al?hizmetId=3
    public async Task<IActionResult> Al(int? hizmetId)
    {
        await FormuHazirlaAsync(hizmetId);
        return View(new RandevuAlVM { HizmetId = hizmetId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Al(RandevuAlVM model)
    {
        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(model.HizmetId);
            return View(model);
        }

        // Kuralların hepsi serviste; tutmayan kuralın nedeni formun üstüne yazılır
        var randevu = model.RandevuOlustur();
        var hata = await _randevuServisi.RandevuOlusturAsync(randevu, SahipId());
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            await FormuHazirlaAsync(model.HizmetId);
            return View(model);
        }

        TempData["Mesaj"] = $"Randevunuz alındı: {randevu.BaslangicZamani:d MMMM dddd HH.mm}. Hekim onaylayınca kesinleşir.";
        return RedirectToAction("Index", "Home");
    }

    // Hizmet listesi her zaman hazırlanır. Hizmet seçildiyse saat listesi, hekimler ve üyenin hayvanları da gelir.
    private async Task FormuHazirlaAsync(int? hizmetId)
    {
        var hizmetler = await _hizmetServisi.HizmetleriListeleAsync(null);

        // Son parametre seçenekleri kliniğe göre gruplar
        ViewBag.Hizmetler = new SelectList(hizmetler, nameof(Hizmet.Id), nameof(Hizmet.Ad), hizmetId, "Klinik.Ad");

        if (!hizmetId.HasValue)
        {
            return;
        }

        var hizmet = await _randevuServisi.HizmetVeHekimleriGetirAsync(hizmetId.Value);
        if (hizmet?.Klinik == null)
        {
            return;
        }

        ViewBag.Hizmet = hizmet;
        ViewBag.Saatler = CeyrekSaatler.Listele(hizmet.Klinik.CalismaSaatleri);
        ViewBag.Hayvanlar = await _hayvanServisi.HayvanlariListeleAsync(SahipId());
    }

    private string SahipId()
    {
        return _kullaniciYoneticisi.GetUserId(User) ?? string.Empty;
    }
}
