using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers;

// Ziyaretçinin de görebildiği genel sayfalar
public class HomeController : Controller
{
    private readonly IKlinikServisi _klinikServisi;

    public HomeController(IKlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    // Ana sayfa: tanıtım, randevu adımları ve klinik listesi
    public async Task<IActionResult> Index()
    {
        var klinikler = await _klinikServisi.KlinikleriListeleAsync();
        return View(klinikler);
    }

    // 404 gibi durum kodlarında gösterilen sayfa (Program.cs'teki UseStatusCodePagesWithReExecute)
    public IActionResult Durum(int kod)
    {
        return View(kod);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
