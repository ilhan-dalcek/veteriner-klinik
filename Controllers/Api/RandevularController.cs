using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Dtos;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Controllers.Api;

// Üyenin randevu API'si; kurallar web formundakiyle aynı RandevuServisi metodundadır, yalnızca Üye rolü çağırabilir.
// Giriş yoksa 401, yetki yoksa 403 döner; başkasının hayvanı ya da randevusu 404 döner.
[ApiController]
[Route("api/randevular")]
[Authorize(Roles = Roller.Uye)]
// 401 ve 403 cevaplarına sitenin HTML hata sayfası eklenmesin (Program.cs'teki UseStatusCodePagesWithReExecute)
[SkipStatusCodePages]
public class RandevularController : ControllerBase
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public RandevularController(IRandevuServisi randevuServisi, IEvcilHayvanServisi hayvanServisi,
        UserManager<Kullanici> kullaniciYoneticisi)
    {
        _randevuServisi = randevuServisi;
        _hayvanServisi = hayvanServisi;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    // GET /api/randevular/41: üyenin kendi randevusu; yeni randevunun 201 cevabındaki adres burayı gösterir
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id)
    {
        var randevu = await _randevuServisi.UyeninRandevusunuGetirAsync(id, SahipId());
        if (randevu == null)
        {
            return NotFound(new { hata = "Randevu bulunamadı." });
        }

        return Ok(DtoOlustur(randevu));
    }

    // POST /api/randevular: gövdedeki JSON'dan Bekliyor durumunda randevu oluşturur
    [HttpPost]
    public async Task<IActionResult> Olustur([FromBody] RandevuIstegiDto istek)
    {
        var sahipId = SahipId();

        // Hayvan bu üyenin değilse kayıt yokmuş gibi 404 döner
        var hayvan = await _hayvanServisi.HayvanGetirAsync(istek.EvcilHayvanId.GetValueOrDefault(), sahipId);
        if (hayvan == null)
        {
            return NotFound(new { hata = "Seçilen hayvan bulunamadı." });
        }

        // Tutmayan kuralın nedeni 400 ile döner: müsaitlik, çakışma, geçmiş saat gibi
        var randevu = istek.RandevuOlustur();
        var hata = await _randevuServisi.RandevuOlusturAsync(randevu, sahipId);
        if (hata != null)
        {
            return BadRequest(new { hata = hata });
        }

        // 201 cevabında yeni randevu ve adresi (Location: /api/randevular/41) olur
        var kayit = await _randevuServisi.UyeninRandevusunuGetirAsync(randevu.Id, sahipId);
        if (kayit == null)
        {
            return NotFound(new { hata = "Randevu bulunamadı." });
        }

        return CreatedAtAction(nameof(Getir), new { id = kayit.Id }, DtoOlustur(kayit));
    }

    // Giriş yapan üyenin numarası; [Authorize] olduğu için boş gelmez
    private string SahipId()
    {
        return _kullaniciYoneticisi.GetUserId(User) ?? string.Empty;
    }

    // Entity'den yalnızca gösterilecek alanlar alınır
    private static RandevuDto DtoOlustur(Randevu randevu)
    {
        return new RandevuDto
        {
            Id = randevu.Id,
            Durum = randevu.Durum.ToString(),
            Baslangic = randevu.BaslangicZamani,
            SureDakika = randevu.SureDakika,
            Ucret = randevu.Ucret,
            Hayvan = randevu.EvcilHayvan?.Ad ?? string.Empty,
            Hekim = $"{randevu.Veteriner?.Ad} {randevu.Veteriner?.Soyad}",
            Hizmet = randevu.Hizmet?.Ad ?? string.Empty
        };
    }
}
