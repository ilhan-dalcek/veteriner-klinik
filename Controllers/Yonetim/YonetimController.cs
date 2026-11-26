using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers.Yonetim;

// Yönetim panelinin ana sayfası; yalnızca Admin rolü girebilir
[Authorize(Roles = Roller.Admin)]
public class YonetimController : Controller
{
    private readonly IPanelServisi _panelServisi;

    public YonetimController(IPanelServisi panelServisi)
    {
        _panelServisi = panelServisi;
    }

    public async Task<IActionResult> Index()
    {
        var sayilar = await _panelServisi.SayilariGetirAsync();
        return View(sayilar);
    }
}
