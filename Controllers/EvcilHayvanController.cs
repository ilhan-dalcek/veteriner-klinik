using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;

namespace VeterinerKlinik.Controllers;

// Üyenin kendi evcil hayvanları; yalnızca Üye rolü girer.
// Hayvanın sahibi formdan ya da adresten değil giriş yapan hesaptan alınır; başkasının hayvanı 404 döner.
[Authorize(Roles = Roller.Uye)]
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public EvcilHayvanController(IEvcilHayvanServisi hayvanServisi, UserManager<Kullanici> kullaniciYoneticisi)
    {
        _hayvanServisi = hayvanServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Hayvanlarım
    public async Task<IActionResult> Index()
    {
        var hayvanlar = await _hayvanServisi.HayvanlariListeleAsync(SahipId());
        return View(hayvanlar);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var hayvan = await _hayvanServisi.HayvanGetirAsync(id, SahipId());
        if (hayvan == null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    public IActionResult Ekle()
    {
        return View("Form", new EvcilHayvanFormVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(EvcilHayvanFormVM model)
    {
        // Yeni kaydın numarasını veritabanı verir; formdan gelen değer kullanılmaz
        model.Id = 0;

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var hayvan = FormdanHayvan(model);
        hayvan.SahipId = SahipId();
        await _hayvanServisi.HayvanEkleAsync(hayvan);

        TempData["Mesaj"] = $"{hayvan.Ad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var hayvan = await _hayvanServisi.HayvanGetirAsync(id, SahipId());
        if (hayvan == null)
        {
            return NotFound();
        }

        return View("Form", new EvcilHayvanFormVM
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, EvcilHayvanFormVM model)
    {
        // Düzenlenen hayvanın numarası adresten gelir (Duzenle/5)
        model.Id = id;
        var sahipId = SahipId();

        // Form hatalı olsa bile başkasının hayvanı için form gösterilmez
        if (await _hayvanServisi.HayvanGetirAsync(id, sahipId) == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var guncellendi = await _hayvanServisi.HayvanGuncelleAsync(FormdanHayvan(model), sahipId);
        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = $"{model.Ad.Trim()} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // Silme onay sayfası; hayvan silinemiyorsa nedeni, aşı kayıtları varsa uyarı ViewBag ile gösterilir
    public async Task<IActionResult> Sil(int id)
    {
        var hayvan = await _hayvanServisi.HayvanGetirAsync(id, SahipId());
        if (hayvan == null)
        {
            return NotFound();
        }

        ViewBag.SilmeEngeli = await _hayvanServisi.SilmeEngeliAsync(id);
        ViewBag.SilmeUyarisi = await _hayvanServisi.SilmeUyarisiAsync(id);
        return View(hayvan);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var sahipId = SahipId();
        var hayvan = await _hayvanServisi.HayvanGetirAsync(id, sahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        var engel = await _hayvanServisi.HayvanSilAsync(id, sahipId);
        if (engel != null)
        {
            // Onay sayfası açıkken hayvana randevu alınmış olabilir; sayfa nedeniyle yeniden açılır
            return RedirectToAction(nameof(Sil), new { id });
        }

        TempData["Mesaj"] = $"{hayvan.Ad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Giriş yapan üyenin numarası; sayfa [Authorize] ile korunduğu için boş gelmez
    private string SahipId()
    {
        return _kullaniciYoneticisi.GetUserId(User) ?? string.Empty;
    }

    // Formdaki bilgilerden hayvan kaydı oluşturulur; doğrulama geçtiği için zorunlu alanlar boş değildir
    private static EvcilHayvan FormdanHayvan(EvcilHayvanFormVM model)
    {
        // Irk isteğe bağlı; yalnızca boşluk yazıldıysa da boş sayılır
        string? irk = null;
        if (!string.IsNullOrWhiteSpace(model.Irk))
        {
            irk = model.Irk.Trim();
        }

        return new EvcilHayvan
        {
            Id = model.Id,
            Ad = model.Ad.Trim(),
            Tur = model.Tur.GetValueOrDefault(),
            Irk = irk,
            DogumTarihi = model.DogumTarihi.GetValueOrDefault(),
            Kilo = model.Kilo.GetValueOrDefault()
        };
    }
}
