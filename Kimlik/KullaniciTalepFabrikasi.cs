using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Kimlik;

// Giriş çerezine konan bilgileri (talepleri) üretir
// Identity'nin varsayılanlarına ad soyadı ekler; menü her sayfada veritabanına gitmeden adı gösterir
public class KullaniciTalepFabrikasi : UserClaimsPrincipalFactory<Kullanici, IdentityRole>
{
    public KullaniciTalepFabrikasi(UserManager<Kullanici> kullaniciYoneticisi,
        RoleManager<IdentityRole> rolYoneticisi, IOptions<IdentityOptions> secenekler)
        : base(kullaniciYoneticisi, rolYoneticisi, secenekler)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Kullanici kullanici)
    {
        var kimlik = await base.GenerateClaimsAsync(kullanici);
        kimlik.AddClaim(new Claim("AdSoyad", $"{kullanici.Ad} {kullanici.Soyad}"));
        return kimlik;
    }
}
