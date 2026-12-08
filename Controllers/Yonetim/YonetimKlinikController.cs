using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelinde klinikler ve çalışma saatleri; yalnızca Admin rolü girebilir
[Authorize(Roles = Roller.Admin)]
public class YonetimKlinikController : Controller
{
    private readonly IKlinikServisi _klinikServisi;

    public YonetimKlinikController(IKlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var klinikler = await _klinikServisi.KlinikOzetleriniGetirAsync();
        return View(klinikler);
    }

    // Ekle ve Duzenle aynı Form görünümünü kullanır
    [HttpGet]
    public IActionResult Ekle()
    {
        var model = new KlinikFormVM();

        // Yeni klinikte hafta içi açık gelir; bütün günlere 09.00-18.00 önerilir
        foreach (var gun in HaftaGunleri.Sirali)
        {
            model.Gunler.Add(new CalismaGunuVM
            {
                Gun = gun,
                Acik = gun != DayOfWeek.Saturday && gun != DayOfWeek.Sunday,
                AcilisSaati = new TimeOnly(9, 0),
                KapanisSaati = new TimeOnly(18, 0)
            });
        }

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(KlinikFormVM model)
    {
        // Yeni kaydın numarasını veritabanı verir; formdan gelen değer kullanılmaz
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var hata = await _klinikServisi.KlinikEkleAsync(FormdanKlinik(model));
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
        var klinik = await _klinikServisi.KlinikGetirAsync(id);
        if (klinik == null)
        {
            return NotFound();
        }

        var model = new KlinikFormVM
        {
            Id = klinik.Id,
            Ad = klinik.Ad,
            Adres = klinik.Adres,
            Telefon = klinik.Telefon
        };

        // Kayıtlı saati olan gün açık gelir; kapalı günlere 09.00-18.00 önerilir
        foreach (var gun in HaftaGunleri.Sirali)
        {
            var saat = klinik.CalismaSaatleri.FirstOrDefault(kayit => kayit.Gun == gun);
            model.Gunler.Add(new CalismaGunuVM
            {
                Gun = gun,
                Acik = saat != null,
                AcilisSaati = saat?.AcilisSaati ?? new TimeOnly(9, 0),
                KapanisSaati = saat?.KapanisSaati ?? new TimeOnly(18, 0)
            });
        }

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, KlinikFormVM model)
    {
        // Düzenlenen kliniğin numarası adresten gelir (Duzenle/5)
        model.Id = id;

        var klinik = await _klinikServisi.KlinikGetirAsync(id);
        if (klinik == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var hata = await _klinikServisi.KlinikGuncelleAsync(FormdanKlinik(model));
        if (hata != null)
        {
            // Hata klinik adıyla ya da hekimlerin müsaitliğiyle ilgili olabilir; formun üstünde gösterilir
            ModelState.AddModelError(string.Empty, hata);
            return View("Form", model);
        }

        TempData["Mesaj"] = $"{model.Ad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // Silme onay sayfası; klinik silinemiyorsa nedeni ViewBag ile gösterilir
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var klinik = await _klinikServisi.KlinikGetirAsync(id);
        if (klinik == null)
        {
            return NotFound();
        }

        ViewBag.SilmeEngeli = await _klinikServisi.SilmeEngeliAsync(id);
        return View(klinik);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var engel = await _klinikServisi.KlinikSilAsync(id);
        if (engel != null)
        {
            // Onay sayfası açıkken kliniğe hizmet eklenmiş olabilir; sayfa nedeniyle yeniden açılır, klinik silinmişse 404 döner
            return RedirectToAction(nameof(Sil), new { id });
        }

        TempData["Mesaj"] = "Klinik silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Formdaki bilgilerden klinik kaydı oluşturulur; yalnızca açık günlerin saatleri alınır
    private static Klinik FormdanKlinik(KlinikFormVM model)
    {
        var klinik = new Klinik
        {
            Id = model.Id,
            Ad = model.Ad.Trim(),
            Adres = model.Adres.Trim(),
            Telefon = model.Telefon.Trim()
        };

        // Her gün en fazla bir kez alınır; istek değiştirilip aynı gün iki kez gelse de tek kayıt oluşur
        foreach (var gun in HaftaGunleri.Sirali)
        {
            var satir = model.Gunler.FirstOrDefault(gunSatiri => gunSatiri.Gun == gun);
            if (satir != null && satir.Acik && satir.AcilisSaati.HasValue && satir.KapanisSaati.HasValue)
            {
                klinik.CalismaSaatleri.Add(new CalismaSaati
                {
                    Gun = gun,
                    AcilisSaati = satir.AcilisSaati.Value,
                    KapanisSaati = satir.KapanisSaati.Value
                });
            }
        }

        return klinik;
    }
}
