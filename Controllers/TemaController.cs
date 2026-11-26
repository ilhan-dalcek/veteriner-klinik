using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinik.Controllers;

// Açık ve koyu tema arasında geçiş; seçim "tema" çerezinde saklanır
public class TemaController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Degistir(string? donusAdresi)
    {
        // Çereze yalnızca "koyu" ya da "acik" yazılır
        var yeniTema = Request.Cookies["tema"] == "koyu" ? "acik" : "koyu";

        Response.Cookies.Append("tema", yeniTema, new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddYears(1),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });

        // Yalnızca site içindeki bir adrese geri dönülür
        if (Url.IsLocalUrl(donusAdresi))
        {
            return LocalRedirect(donusAdresi);
        }
        return RedirectToAction("Index", "Home");
    }
}
