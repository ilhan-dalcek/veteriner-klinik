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
    private readonly IRandevuServisi _randevuServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;
    private readonly SignInManager<Kullanici> _girisYoneticisi;

    public VeterinerPanelController(IVeterinerServisi veterinerServisi, IMusaitlikServisi musaitlikServisi,
        IRandevuServisi randevuServisi, UserManager<Kullanici> kullaniciYoneticisi, SignInManager<Kullanici> girisYoneticisi)
    {
        _veterinerServisi = veterinerServisi;
        _musaitlikServisi = musaitlikServisi;
        _randevuServisi = randevuServisi;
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

        ViewBag.Musaitlik = new MusaitlikSayfasiVM(tablo) { Duzenlenebilir = false };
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

    // Formdaki alanlar Form.Gun adıyla gelir; parametrenin adı da form olduğu için model bağlama bu öneki kendisi kullanır
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle(MusaitlikFormVM form)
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

    // Hekimin randevuları; hangi listenin gösterileceği adresten gelir: VeterinerPanel/Randevular?suzgec=Bugun
    public async Task<IActionResult> Randevular(RandevuSuzgeci suzgec)
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        ViewBag.Suzgec = suzgec;
        var randevular = await _randevuServisi.HekiminRandevulariniListeleAsync(hekim.Id, suzgec);
        return View(randevular);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        // Servis randevuyu hekimin numarasıyla arar; başka bir hekimin randevu numarası gönderilirse 404 döner
        var onaylandi = await _randevuServisi.RandevuOnaylaAsync(id, hekim.Id);
        if (!onaylandi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Randevu onaylandı.";
        return RedirectToAction(nameof(Randevular));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var hekim = await HekimiBulAsync();
        if (hekim == null)
        {
            return await OturumuKapatAsync();
        }

        var reddedildi = await _randevuServisi.RandevuReddetAsync(id, hekim.Id);
        if (!reddedildi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Randevu reddedildi.";
        return RedirectToAction(nameof(Randevular));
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

        return View(nameof(Musaitlik), new MusaitlikSayfasiVM(tablo) { Form = form });
    }
}
