using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.ViewComponents;

// Hekim menüsündeki rozet: onay bekleyen randevu sayısını kendisi getirir, sayfaların controller'ları bununla uğraşmaz
public class OnayBekleyenViewComponent : ViewComponent
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public OnayBekleyenViewComponent(IRandevuServisi randevuServisi, UserManager<Kullanici> kullaniciYoneticisi)
    {
        _randevuServisi = randevuServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var kullaniciId = _kullaniciYoneticisi.GetUserId(HttpContext.User) ?? string.Empty;
        var sayi = await _randevuServisi.OnayBekleyenSayisiAsync(kullaniciId);
        return View(sayi);
    }
}
