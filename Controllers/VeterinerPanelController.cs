using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Controllers;

// Hekimin kendi paneli; yalnızca Veteriner rolü girer.
// Hekim adresteki bir numaradan değil giriş yapan hesaptan bulunur, böylece başka bir hekimin sayfası açılamaz.
[Authorize(Roles = Roller.Veteriner)]
public class VeterinerPanelController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IMusaitlikServisi _musaitlikServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;
    private readonly SignInManager<Kullanici> _girisYoneticisi;

    public VeterinerPanelController(IVeterinerServisi veterinerServisi, IMusaitlikServisi musaitlikServisi,
        UserManager<Kullanici> kullaniciYoneticisi, SignInManager<Kullanici> girisYoneticisi)
    {
        _veterinerServisi = veterinerServisi;
        _musaitlikServisi = musaitlikServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
        _girisYoneticisi = girisYoneticisi;
    }

    public async Task<IActionResult> Index()
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        // Haftalık özet salt okunur gösterilir; aralıklar Müsaitlik sayfasında eklenip silinir
        var tablo = await _musaitlikServisi.TabloyuGetirAsync(hekim.Id);
        if (tablo == null)
        {
            return NotFound();
        }

        ViewBag.Musaitlik = new MusaitlikSayfasiVM { Tablo = tablo, Duzenlenebilir = false };
        return View(hekim);
    }

    public async Task<IActionResult> Musaitlik()
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        return await SayfayiGosterAsync(hekim.Id, new MusaitlikFormVM());
    }

    // Formdaki alanların adı Form.Gun biçiminde geldiği için önek belirtilir
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle([Bind(Prefix = nameof(MusaitlikSayfasiVM.Form))] MusaitlikFormVM form)
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        if (!ModelState.IsValid)
        {
            return await SayfayiGosterAsync(hekim.Id, form);
        }

        var aralik = form.AralikOlustur(hekim.Id);
        var hata = await _musaitlikServisi.AralikEkleAsync(aralik);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            return await SayfayiGosterAsync(hekim.Id, form);
        }

        TempData["Mesaj"] = $"{HaftaGunleri.Ad(aralik.Gun)} {aralik.BaslangicSaati:HH.mm}–{aralik.BitisSaati:HH.mm} eklendi.";
        return RedirectToAction(nameof(Musaitlik));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(int aralikId)
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        // Servis aralığı hekimin numarasıyla arar; başka bir hekimin aralık numarası gönderilse de silinmez
        var hata = await _musaitlikServisi.AralikSilAsync(hekim.Id, aralikId);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            return await SayfayiGosterAsync(hekim.Id, new MusaitlikFormVM());
        }

        TempData["Mesaj"] = "Aralık silindi.";
        return RedirectToAction(nameof(Musaitlik));
    }

    // Giriş yapan hesabın hekim kaydı; hekim bu arada silinmişse null döner
    private async Task<Veteriner?> HekimiBulAsync()
    {
        var kullaniciId = _kullaniciYoneticisi.GetUserId(User);
        if (kullaniciId == null)
        {
            return null;
        }

        return await _veterinerServisi.KullanicininHekiminiGetirAsync(kullaniciId);
    }

    // Admin hekimi silmişse çerez bir süre daha geçerli kalır ama hekim kaydı yoktur; oturum burada kapatılır
    private async Task<IActionResult> OturumuKapatAsync()
    {
        await _girisYoneticisi.SignOutAsync();
        TempData["Mesaj"] = "Hekim kaydınız bulunamadı, oturum kapatıldı.";
        return RedirectToAction("Giris", "Hesap");
    }

    // Müsaitlik sayfası her açılışta yeniden hazırlanır; hata varsa form girilen değerlerle geri gelir
    private async Task<IActionResult> SayfayiGosterAsync(int hekimId, MusaitlikFormVM form)
    {
        var tablo = await _musaitlikServisi.TabloyuGetirAsync(hekimId);
        if (tablo == null)
        {
            return NotFound();
        }

        return View(nameof(Musaitlik), new MusaitlikSayfasiVM { Tablo = tablo, Form = form });
    }
}
