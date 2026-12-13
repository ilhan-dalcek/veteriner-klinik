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

// Üyenin randevuları: alma, listeleme, değiştirme ve iptal etme
// Yalnızca Üye rolü girer, başkasının randevusu 404 döner
// Kurallar RandevuServisi'ndedir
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

    // Randevularım
    public async Task<IActionResult> Index()
    {
        var randevular = await _randevuServisi.RandevulariListeleAsync(SahipId());
        return View(randevular);
    }

    // Hizmet adresten gelir: Randevu/Al?hizmetId=3
    [HttpGet]
    public async Task<IActionResult> Al(int? hizmetId)
    {
        await FormuHazirlaAsync(hizmetId);
        return View("Form", new RandevuFormVM { HizmetId = hizmetId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Al(RandevuFormVM model)
    {
        // Yeni randevunun numarasını veritabanı verir
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(model.HizmetId);
            return View("Form", model);
        }

        // Kurallar serviste denenir, tutmayan kuralın nedeni formun üstüne yazılır
        var randevu = model.RandevuOlustur();
        var hata = await _randevuServisi.RandevuOlusturAsync(randevu, SahipId());
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            await FormuHazirlaAsync(model.HizmetId);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"Randevunuz alındı: {randevu.BaslangicZamani:d MMMM dddd HH.mm}. Hekim onaylayınca kesinleşir.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var randevu = await _randevuServisi.BekleyenRandevuGetirAsync(id, SahipId());
        if (randevu == null)
        {
            return NotFound();
        }

        await FormuHazirlaAsync(randevu.HizmetId);
        return View("Form", new RandevuFormVM
        {
            Id = randevu.Id,
            HizmetId = randevu.HizmetId,
            VeterinerId = randevu.VeterinerId,
            Tarih = DateOnly.FromDateTime(randevu.BaslangicZamani),
            Saat = TimeOnly.FromDateTime(randevu.BaslangicZamani),
            EvcilHayvanId = randevu.EvcilHayvanId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, RandevuFormVM model)
    {
        // Numara adresten gelir
        model.Id = id;
        var sahipId = SahipId();

        // Başkasının randevusu ya da artık bekleyen olmayan randevu için form gösterilmez
        var mevcut = await _randevuServisi.BekleyenRandevuGetirAsync(id, sahipId);
        if (mevcut == null)
        {
            return NotFound();
        }

        // Hizmet değişmez, formdaki değer yerine kayıttaki kullanılır
        model.HizmetId = mevcut.HizmetId;

        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(model.HizmetId);
            return View("Form", model);
        }

        var randevu = model.RandevuOlustur();
        var hata = await _randevuServisi.RandevuGuncelleAsync(randevu, sahipId);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            await FormuHazirlaAsync(model.HizmetId);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"Randevunuz değiştirildi: {randevu.BaslangicZamani:d MMMM dddd HH.mm}. Hekim onaylayınca kesinleşir.";
        return RedirectToAction(nameof(Index));
    }

    // Randevularım'daki düğmeyle gönderilir, onay sayfası yoktur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalEt(int id)
    {
        var iptalEdildi = await _randevuServisi.RandevuIptalEtAsync(id, SahipId());
        if (!iptalEdildi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Randevunuz iptal edildi.";
        return RedirectToAction(nameof(Index));
    }

    // Hizmet listesi her zaman hazırlanır
    // Hizmet seçildiyse saatler, hekimler ve üyenin hayvanları da gelir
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
