using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;
using VeterinerKlinik.ViewModels;

namespace VeterinerKlinik.Controllers;

// Üye olma, giriş, çıkış, şifre değiştirme ve üyenin MCP anahtarı
public class HesapController : Controller
{
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;
    private readonly SignInManager<Kullanici> _girisYoneticisi;
    private readonly IMcpAnahtarServisi _mcpAnahtarServisi;

    public HesapController(UserManager<Kullanici> kullaniciYoneticisi, SignInManager<Kullanici> girisYoneticisi,
        IMcpAnahtarServisi mcpAnahtarServisi)
    {
        _kullaniciYoneticisi = kullaniciYoneticisi;
        _girisYoneticisi = girisYoneticisi;
        _mcpAnahtarServisi = mcpAnahtarServisi;
    }

    [HttpGet]
    public IActionResult Kayit()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Kullanıcı adı olarak e-posta kullanılır
        var kullanici = new Kullanici
        {
            UserName = model.Eposta,
            Email = model.Eposta,
            Ad = model.Ad,
            Soyad = model.Soyad
        };

        var sonuc = await _kullaniciYoneticisi.CreateAsync(kullanici, model.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }
            return View(model);
        }

        await _kullaniciYoneticisi.AddToRoleAsync(kullanici, Roller.Uye);
        await _girisYoneticisi.SignInAsync(kullanici, isPersistent: false);
        // Çıkış yapılmadan hesap değiştirilirse önceki hesabın favorileri taşınmasın
        HttpContext.Session.Clear();

        TempData["Mesaj"] = $"Hoş geldiniz {kullanici.Ad}, üyeliğiniz oluşturuldu.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Giris(string? donusAdresi)
    {
        return View(new GirisVM { DonusAdresi = donusAdresi });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // lockoutOnFailure: hatalı denemeler sayılır, sınır aşılınca hesap kilitlenir
        var sonuc = await _girisYoneticisi.PasswordSignInAsync(
            model.Eposta, model.Sifre, model.BeniHatirla, lockoutOnFailure: true);

        if (sonuc.Succeeded)
        {
            // Çıkış yapılmadan hesap değiştirilirse önceki hesabın favorileri taşınmasın
            HttpContext.Session.Clear();

            // Yalnızca site içindeki bir adrese dönülür, başka siteye yönlendirme yapılmaz
            if (Url.IsLocalUrl(model.DonusAdresi))
            {
                return LocalRedirect(model.DonusAdresi);
            }

            // Admin yönetim paneline, hekim kendi paneline, üye ana sayfaya gider
            var kullanici = await _kullaniciYoneticisi.FindByEmailAsync(model.Eposta);
            if (kullanici != null)
            {
                if (await _kullaniciYoneticisi.IsInRoleAsync(kullanici, Roller.Admin))
                {
                    return RedirectToAction("Index", "Yonetim");
                }
                if (await _kullaniciYoneticisi.IsInRoleAsync(kullanici, Roller.Veteriner))
                {
                    return RedirectToAction("Index", "VeterinerPanel");
                }
            }
            return RedirectToAction("Index", "Home");
        }

        if (sonuc.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Hesabınız kilitlendi, birkaç dakika sonra tekrar deneyin.");
        }
        else
        {
            // Hangi bilginin yanlış olduğu söylenmez
            ModelState.AddModelError(string.Empty, "E-posta ya da şifre hatalı.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _girisYoneticisi.SignOutAsync();
        // Aynı tarayıcıyı sonra kullanan kişi önceki üyenin favorilerini görmesin
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    // Giriş yapmış herkes kendi şifresini değiştirebilir
    [Authorize]
    [HttpGet]
    public IActionResult SifreDegistir()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SifreDegistir(SifreDegistirVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var kullanici = await _kullaniciYoneticisi.GetUserAsync(User);
        if (kullanici == null)
        {
            // Hesap bu arada silinmişse oturum da kapatılır
            await _girisYoneticisi.SignOutAsync();
            return RedirectToAction(nameof(Giris));
        }

        var sonuc = await _kullaniciYoneticisi.ChangePasswordAsync(kullanici, model.MevcutSifre, model.YeniSifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
            {
                // Yanlış girilen mevcut şifrenin mesajı kendi kutusunun altında görünür
                var alan = hata.Code == nameof(IdentityErrorDescriber.PasswordMismatch) ? nameof(model.MevcutSifre) : string.Empty;
                ModelState.AddModelError(alan, hata.Description);
            }
            return View(model);
        }

        // Şifre değişince güvenlik damgası da değişir; çerez yenilenir ve kullanıcı oturumda kalır
        await _girisYoneticisi.RefreshSignInAsync(kullanici);

        TempData["Mesaj"] = "Şifreniz değiştirildi.";
        return RedirectToAction("Index", "Home");
    }

    // Üye, yapay zekâ asistanını uygulamaya bağlamak için kişisel anahtarını buradan alır
    [Authorize(Roles = Roller.Uye)]
    [HttpGet]
    public async Task<IActionResult> McpAnahtari()
    {
        var model = new McpAnahtariVM
        {
            AnahtarVar = await _mcpAnahtarServisi.AnahtarVarMiAsync(KullaniciId()),
            // Anahtar yalnızca oluşturulduktan hemen sonraki açılışta gelir; sayfa yenilenince görünmez
            YeniAnahtar = TempData["YeniAnahtar"] as string,
            McpAdresi = $"{Request.Scheme}://{Request.Host}/mcp"
        };
        return View(model);
    }

    [Authorize(Roles = Roller.Uye)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> McpAnahtariOlustur()
    {
        var anahtar = await _mcpAnahtarServisi.YeniAnahtarOlusturAsync(KullaniciId());
        if (anahtar == null)
        {
            return NotFound();
        }

        // Anahtar yönlendirmeden sonraki sayfada bir kez gösterilir; veritabanında yalnızca özeti kalır
        TempData["YeniAnahtar"] = anahtar;
        return RedirectToAction(nameof(McpAnahtari));
    }

    [HttpGet]
    public IActionResult ErisimEngellendi()
    {
        return View();
    }

    // Kullanıcının Id'si giriş çerezinden okunur, formdan alınmaz
    private string KullaniciId()
    {
        return _kullaniciYoneticisi.GetUserId(User) ?? string.Empty;
    }
}
