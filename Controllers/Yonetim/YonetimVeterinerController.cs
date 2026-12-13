using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelinde hekimler ve hekimlerin giriş hesapları
[Authorize(Roles = Roller.Admin)]
public class YonetimVeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IKlinikServisi _klinikServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IUzmanlikServisi _uzmanlikServisi;
    private readonly IMusaitlikServisi _musaitlikServisi;

    public YonetimVeterinerController(IVeterinerServisi veterinerServisi, IKlinikServisi klinikServisi,
        IHizmetServisi hizmetServisi, IUzmanlikServisi uzmanlikServisi, IMusaitlikServisi musaitlikServisi)
    {
        _veterinerServisi = veterinerServisi;
        _klinikServisi = klinikServisi;
        _hizmetServisi = hizmetServisi;
        _uzmanlikServisi = uzmanlikServisi;
        _musaitlikServisi = musaitlikServisi;
    }

    // Süzgeçler adresten gelir (?klinikId=1&uzmanlikId=2), boş olan uygulanmaz
    public async Task<IActionResult> Index(int? klinikId, int? uzmanlikId)
    {
        var klinikler = await _klinikServisi.KlinikleriListeleAsync();
        var uzmanliklar = await _uzmanlikServisi.UzmanliklariListeleAsync();
        ViewBag.Klinikler = new SelectList(klinikler, nameof(Klinik.Id), nameof(Klinik.Ad), klinikId);
        ViewBag.Uzmanliklar = new SelectList(uzmanliklar, nameof(UzmanlikOzeti.Id), nameof(UzmanlikOzeti.Ad), uzmanlikId);
        ViewBag.SeciliKlinikId = klinikId;
        ViewBag.Suzuldu = klinikId.HasValue || uzmanlikId.HasValue;

        var hekimler = await _veterinerServisi.VeterinerleriListeleAsync(klinikId, uzmanlikId);
        return View(hekimler);
    }

    // Önce klinik seçilir, hizmet kutuları o kliniğin hizmetlerinden oluşur
    [HttpGet]
    public async Task<IActionResult> Ekle(int? klinikId)
    {
        await SecenekleriHazirlaAsync(klinikId);
        return View("Form", new VeterinerEkleVM { KlinikId = klinikId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerEkleVM model)
    {
        // Yeni hekimin numarasını veritabanı verir
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            await SecenekleriHazirlaAsync(model.KlinikId);
            return View("Form", model);
        }

        var hata = await _veterinerServisi.VeterinerEkleAsync(FormdanVeteriner(model), model.Eposta.Trim(),
            model.Sifre, model.UzmanlikIdleri, model.HizmetIdleri);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            await SecenekleriHazirlaAsync(model.KlinikId);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} {model.Soyad} eklendi, giriş hesabı açıldı.";
        return RedirectToAction(nameof(Index), new { klinikId = model.KlinikId });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hekim = await _veterinerServisi.VeterinerGetirAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }

        // Klinik ve e-posta değiştirilemediği için formda yalnızca yazı olarak görünür
        await SecenekleriHazirlaAsync(hekim.KlinikId);
        ViewBag.Eposta = hekim.Kullanici?.Email;
        return View("Form", new VeterinerFormVM
        {
            Id = hekim.Id,
            KlinikId = hekim.KlinikId,
            Ad = hekim.Ad,
            Soyad = hekim.Soyad,
            Telefon = hekim.Telefon,
            UzmanlikIdleri = hekim.UzmanlikAlanlari.Select(uzmanlik => uzmanlik.Id).ToList(),
            HizmetIdleri = hekim.Hizmetler.Select(hizmet => hizmet.Id).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, VeterinerFormVM model)
    {
        // Numara adresten gelir
        model.Id = id;

        var hekim = await _veterinerServisi.VeterinerGetirAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await SecenekleriHazirlaAsync(hekim.KlinikId);
            ViewBag.Eposta = hekim.Kullanici?.Email;
            return View("Form", model);
        }

        var hata = await _veterinerServisi.VeterinerGuncelleAsync(FormdanVeteriner(model),
            model.UzmanlikIdleri, model.HizmetIdleri);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            await SecenekleriHazirlaAsync(hekim.KlinikId);
            ViewBag.Eposta = hekim.Kullanici?.Email;
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} {model.Soyad} güncellendi.";
        return RedirectToAction(nameof(Index), new { klinikId = hekim.KlinikId });
    }

    // Hekim silinemiyorsa nedeni ViewBag ile gönderilir
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var hekim = await _veterinerServisi.VeterinerGetirAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }

        ViewBag.SilmeEngeli = await _veterinerServisi.SilmeEngeliAsync(id);
        return View(hekim);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var engel = await _veterinerServisi.VeterinerSilAsync(id);
        if (engel != null)
        {
            // Hekim silinemediyse onay sayfası nedeniyle tekrar açılır
            return RedirectToAction(nameof(Sil), new { id });
        }

        TempData["Mesaj"] = "Hekim ve giriş hesabı silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Hekimin müsaitlik saatleri, hekim panelindeki görünüm kullanılır
    public async Task<IActionResult> Musaitlik(int id)
    {
        return await MusaitlikSayfasiAsync(id, new MusaitlikFormVM());
    }

    // Alanlar Form.Gun adıyla gelir, parametrenin adı bu yüzden form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle(int id, MusaitlikFormVM form)
    {
        if (!ModelState.IsValid)
        {
            return await MusaitlikSayfasiAsync(id, form);
        }

        var aralik = form.AralikOlustur(id);
        var hata = await _musaitlikServisi.AralikEkleAsync(aralik);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            return await MusaitlikSayfasiAsync(id, form);
        }

        TempData["Mesaj"] = $"{HaftaGunleri.Ad(aralik.Gun)} {aralik.BaslangicSaati:HH.mm}-{aralik.BitisSaati:HH.mm} eklendi.";
        return RedirectToAction(nameof(Musaitlik), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(int id, int aralikId)
    {
        var hata = await _musaitlikServisi.AralikSilAsync(id, aralikId);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            return await MusaitlikSayfasiAsync(id, new MusaitlikFormVM());
        }

        TempData["Mesaj"] = "Aralık silindi.";
        return RedirectToAction(nameof(Musaitlik), new { id });
    }

    // Sayfa her seferinde yeniden hazırlanır, formlar hekimin numarasıyla gider
    private async Task<IActionResult> MusaitlikSayfasiAsync(int hekimId, MusaitlikFormVM form)
    {
        var tablo = await _musaitlikServisi.TabloyuGetirAsync(hekimId);
        if (tablo == null)
        {
            return NotFound();
        }

        return View(nameof(Musaitlik), new MusaitlikSayfasiVM(tablo) { Form = form, RotaHekimId = hekimId });
    }

    // Seçenekler ViewBag ile gider: klinikler, seçili kliniğin hizmetleri, uzmanlıklar
    // Klinik seçilmediyse KlinikAdi boş kalır ve form klinik seçimiyle başlar
    private async Task SecenekleriHazirlaAsync(int? klinikId)
    {
        var klinikler = await _klinikServisi.KlinikleriListeleAsync();
        ViewBag.Klinikler = new SelectList(klinikler, nameof(Klinik.Id), nameof(Klinik.Ad), klinikId);

        var klinik = klinikler.FirstOrDefault(kayit => kayit.Id == klinikId);
        if (klinik == null)
        {
            return;
        }

        ViewBag.KlinikAdi = klinik.Ad;
        ViewBag.Hizmetler = await _hizmetServisi.HizmetleriListeleAsync(klinik.Id);
        ViewBag.UzmanlikSecenekleri = await _uzmanlikServisi.UzmanliklariListeleAsync();
    }

    // Formdan hekim kaydı oluşturulur, doğrulama geçtiyse boş alan kalmaz
    private static Veteriner FormdanVeteriner(VeterinerFormVM model)
    {
        return new Veteriner
        {
            Id = model.Id,
            KlinikId = model.KlinikId.GetValueOrDefault(),
            Ad = model.Ad.Trim(),
            Soyad = model.Soyad.Trim(),
            Telefon = model.Telefon.Trim()
        };
    }
}
