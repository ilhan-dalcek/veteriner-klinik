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
    private readonly IFotografServisi _fotografServisi;
    private readonly IMuayeneServisi _muayeneServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public EvcilHayvanController(IEvcilHayvanServisi hayvanServisi, IFotografServisi fotografServisi,
        IMuayeneServisi muayeneServisi, UserManager<Kullanici> kullaniciYoneticisi)
    {
        _hayvanServisi = hayvanServisi;
        _fotografServisi = fotografServisi;
        _muayeneServisi = muayeneServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // Hayvanlarım
    public async Task<IActionResult> Index()
    {
        var hayvanlar = await _hayvanServisi.HayvanlariListeleAsync(SahipId());
        return View(hayvanlar);
    }

    // Hayvanın bilgileri, aşı kayıtları ve muayene geçmişi
    public async Task<IActionResult> Detay(int id)
    {
        var sahipId = SahipId();
        var hayvan = await _hayvanServisi.HayvanDetayGetirAsync(id, sahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        ViewBag.Muayeneler = await _muayeneServisi.MuayeneGecmisiGetirAsync(id, sahipId);
        return View(hayvan);
    }

    // Fotoğraf wwwroot dışında durduğu için bu action ile gönderilir; yalnızca hayvanın sahibi görebilir
    public async Task<IActionResult> Fotograf(int id)
    {
        var hayvan = await _hayvanServisi.HayvanGetirAsync(id, SahipId());
        if (hayvan == null || hayvan.FotografAdi == null)
        {
            return NotFound();
        }

        var yol = _fotografServisi.YolGetir(hayvan.FotografAdi);
        if (yol == null)
        {
            return NotFound();
        }

        // Tarayıcı dosyanın içeriğine bakıp onu resimden başka bir şey (ör. HTML) sanmasın
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        // Fotoğraf yalnızca sahibine ait; tarayıcı her açılışta değişip değişmediğini sunucuya sorar
        Response.Headers.CacheControl = "private, no-cache";
        return PhysicalFile(yol, _fotografServisi.IcerikTuru(hayvan.FotografAdi));
    }

    [HttpGet]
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

        // Dosya, form doğrulamadan geçtikten sonra kaydedilir
        if (model.Fotograf != null)
        {
            hayvan.FotografAdi = await _fotografServisi.KaydetAsync(model.Fotograf);
        }

        await _hayvanServisi.HayvanEkleAsync(hayvan);

        TempData["Mesaj"] = $"{hayvan.Ad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hayvan = await _hayvanServisi.HayvanGetirAsync(id, SahipId());
        if (hayvan == null)
        {
            return NotFound();
        }

        // Formda mevcut fotoğrafın küçük hâli gösterilir
        ViewBag.FotografVar = hayvan.FotografAdi != null;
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
        var mevcut = await _hayvanServisi.HayvanGetirAsync(id, sahipId);
        if (mevcut == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.FotografVar = mevcut.FotografAdi != null;
            return View("Form", model);
        }

        var guncel = FormdanHayvan(model);
        if (model.Fotograf != null)
        {
            guncel.FotografAdi = await _fotografServisi.KaydetAsync(model.Fotograf);
        }

        var guncellendi = await _hayvanServisi.HayvanGuncelleAsync(guncel, sahipId);
        if (!guncellendi)
        {
            // Hayvan bu arada silinmişse az önce kaydedilen dosya da silinir
            _fotografServisi.Sil(guncel.FotografAdi);
            return NotFound();
        }

        // Yeni fotoğraf kaydedildiyse eskisinin dosyası artık kullanılmaz
        if (guncel.FotografAdi != null)
        {
            _fotografServisi.Sil(mevcut.FotografAdi);
        }

        TempData["Mesaj"] = $"{model.Ad.Trim()} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // Silme onay sayfası; hayvan silinemiyorsa nedeni, aşı kayıtları varsa uyarı ViewBag ile gösterilir
    [HttpGet]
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

        // Kayıt silindikten sonra fotoğraf dosyası da silinir
        _fotografServisi.Sil(hayvan.FotografAdi);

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
