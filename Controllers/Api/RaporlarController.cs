using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers.Api;

// Yönetim raporlarının API'si; HTML yerine JSON döndürür, yalnızca Admin rolü çağırabilir.
// Giriş yoksa 401, yetki yoksa 403 döner; [ApiController] olduğu için giriş sayfasına yönlendirilmez.
[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = Roller.Admin)]
// 401 ve 403 cevaplarına sitenin HTML hata sayfası eklenmesin (Program.cs'teki UseStatusCodePagesWithReExecute)
[SkipStatusCodePages]
public class RaporlarController : ControllerBase
{
    private readonly IRaporServisi _raporServisi;

    public RaporlarController(IRaporServisi raporServisi)
    {
        _raporServisi = raporServisi;
    }

    // GET /api/raporlar/hizmetler?klinikId=1&baslangic=2026-12-01&bitis=2026-12-31
    // Süzgeçler adresten gelir, üçü de isteğe bağlıdır
    [HttpGet("hizmetler")]
    public async Task<IActionResult> Hizmetler(int? klinikId, DateOnly? baslangic, DateOnly? bitis)
    {
        if (baslangic.HasValue && bitis.HasValue && bitis.Value < baslangic.Value)
        {
            return BadRequest(new { hata = "Bitiş tarihi başlangıçtan önce olamaz." });
        }

        var rapor = await _raporServisi.HizmetRaporuGetirAsync(klinikId, baslangic, bitis);
        if (rapor == null)
        {
            return NotFound(new { hata = "Seçilen klinik bulunamadı." });
        }

        return Ok(rapor);
    }
}
