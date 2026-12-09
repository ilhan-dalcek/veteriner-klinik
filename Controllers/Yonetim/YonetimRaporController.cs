using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelindeki hizmet raporu; tabloyu sayfadaki JavaScript rapor API'sinden doldurur. Yalnızca Admin rolü girebilir
[Authorize(Roles = Roller.Admin)]
public class YonetimRaporController : Controller
{
    private readonly IKlinikServisi _klinikServisi;

    public YonetimRaporController(IKlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    // Sayfa yalnızca süzgeç formunu hazırlar; rapor verisi API'den gelir
    public async Task<IActionResult> Index()
    {
        var klinikler = await _klinikServisi.KlinikleriListeleAsync();
        ViewBag.Klinikler = new SelectList(klinikler, nameof(Klinik.Id), nameof(Klinik.Ad));

        // Rapor bu ayla açılır: ayın ilk gününden son gününe
        var bugun = DateOnly.FromDateTime(DateTime.Now);
        var ayBasi = new DateOnly(bugun.Year, bugun.Month, 1);
        ViewBag.Baslangic = ayBasi;
        ViewBag.Bitis = ayBasi.AddMonths(1).AddDays(-1);

        return View();
    }
}
