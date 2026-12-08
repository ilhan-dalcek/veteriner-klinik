using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;

namespace VeterinerKlinik.Controllers;

// Üyenin kendi hayvanlarına girdiği aşı kayıtları; yalnızca Üye rolü girer.
// Hayvan adresten, kaynak sunucudan alınır; başkasının hayvanı ya da kliniğin girdiği kayıt 404 döner.
[Authorize(Roles = Roller.Uye)]
public class AsiController : Controller
{
    private readonly IAsiServisi _asiServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public AsiController(IAsiServisi asiServisi, IEvcilHayvanServisi hayvanServisi,
        UserManager<Kullanici> kullaniciYoneticisi)
    {
        _asiServisi = asiServisi;
        _hayvanServisi = hayvanServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Hayvanın numarası adresten gelir: Asi/Ekle?hayvanId=5
    [HttpGet]
    public async Task<IActionResult> Ekle(int hayvanId)
    {
        var hayvan = await _hayvanServisi.HayvanGetirAsync(hayvanId, SahipId());
        if (hayvan == null)
        {
            return NotFound();
        }

        ViewBag.Hayvan = hayvan;
        return View("Form", new AsiFormVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(int hayvanId, AsiFormVM model)
    {
        // Form hatalı olsa bile başkasının hayvanı için form gösterilmez
        var hayvan = await _hayvanServisi.HayvanGetirAsync(hayvanId, SahipId());
        if (hayvan == null)
        {
            return NotFound();
        }

        // Yeni kaydın numarasını veritabanı verir; formdan gelen değer kullanılmaz
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            ViewBag.Hayvan = hayvan;
            return View("Form", model);
        }

        // Üyenin girdiği kayıt "Sahip beyanı" olarak saklanır
        await _asiServisi.AsiEkleAsync(model.KayitOlustur(hayvan.Id, AsiKaynagi.SahipBeyani));

        TempData["Mesaj"] = $"{hayvan.Ad} için aşı kaydı eklendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = hayvan.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var asi = await _asiServisi.SahipKaydiGetirAsync(id, SahipId());
        if (asi == null)
        {
            return NotFound();
        }

        ViewBag.Hayvan = asi.EvcilHayvan;
        return View("Form", new AsiFormVM
        {
            Id = asi.Id,
            AsiAdi = asi.AsiAdi,
            YapildigiTarih = asi.YapildigiTarih,
            SonrakiDozTarihi = asi.SonrakiDozTarihi
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AsiFormVM model)
    {
        // Düzenlenen kaydın numarası adresten gelir (Duzenle/12)
        model.Id = id;
        var sahipId = SahipId();

        var mevcut = await _asiServisi.SahipKaydiGetirAsync(id, sahipId);
        if (mevcut == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Hayvan = mevcut.EvcilHayvan;
            return View("Form", model);
        }

        var guncellendi = await _asiServisi.AsiGuncelleAsync(model.KayitOlustur(mevcut.EvcilHayvanId, AsiKaynagi.SahipBeyani), sahipId);
        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Aşı kaydı güncellendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = mevcut.EvcilHayvanId });
    }

    // Hayvan detayındaki tablodan gönderilir; ayrı bir onay sayfası yoktur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var sahipId = SahipId();

        // Silindikten sonra dönülecek hayvan sayfası için kayıt önce okunur
        var asi = await _asiServisi.SahipKaydiGetirAsync(id, sahipId);
        if (asi == null)
        {
            return NotFound();
        }

        var silindi = await _asiServisi.AsiSilAsync(id, sahipId);
        if (!silindi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Aşı kaydı silindi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = asi.EvcilHayvanId });
    }

    // Giriş yapan üyenin numarası; sayfa [Authorize] ile korunduğu için boş gelmez
    private string SahipId()
    {
        return _kullaniciYoneticisi.GetUserId(User) ?? string.Empty;
    }
}
