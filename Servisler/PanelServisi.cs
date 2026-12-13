using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// Yönetim panelindeki sayıları veritabanında sayar
public class PanelServisi : IPanelServisi
{
    private readonly VeriTabani _veriTabani;

    public PanelServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<PanelSayilari> SayilariGetirAsync()
    {
        // Üye rolündeki kullanıcılar: kullanıcı-rol tablosu, rol tablosuyla rol adına göre birleştirilir
        var uyeSayisi = await (from kullaniciRolu in _veriTabani.UserRoles
                               join rol in _veriTabani.Roles on kullaniciRolu.RoleId equals rol.Id
                               where rol.Name == Roller.Uye
                               select kullaniciRolu).CountAsync();

        var klinikSayisi = await _veriTabani.Klinikler.CountAsync();
        var hekimSayisi = await _veriTabani.Veterinerler.CountAsync();
        var hayvanSayisi = await _veriTabani.EvcilHayvanlar.CountAsync();

        return new PanelSayilari(uyeSayisi, klinikSayisi, hekimSayisi, hayvanSayisi);
    }
}
