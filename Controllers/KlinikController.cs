using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers;

// Ziyaretçinin de görebildiği klinik listesi ve klinik detayı
public class KlinikController : Controller
{
    private readonly IKlinikServisi _klinikServisi;

    public KlinikController(IKlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var klinikler = await _klinikServisi.KlinikleriListeleAsync();
        return View(klinikler);
    }

    // Çalışma saatleri ve hizmetleriyle klinik sayfası
    public async Task<IActionResult> Detay(int id)
    {
        var klinik = await _klinikServisi.KlinikGetirAsync(id);
        if (klinik == null)
        {
            return NotFound();
        }

        return View(klinik);
    }
}
