using Microsoft.AspNetCore.Identity;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Veri;

// Uygulama açılırken rolleri ve admin hesabını ekler; zaten varsa dokunmaz
public static class BaslangicVerisi
{
    // istenen admin hesabı
    private const string AdminEposta = "b241210074@sakarya.edu.tr";
    private const string AdminSifre = "sau";

    public static async Task YukleAsync(IServiceProvider servisler)
    {
        var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();
        var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<Kullanici>>();

        foreach (var rol in new[] { Roller.Admin, Roller.Veteriner, Roller.Uye })
        {
            if (!await rolYoneticisi.RoleExistsAsync(rol))
            {
                await rolYoneticisi.CreateAsync(new IdentityRole(rol));
            }
        }

        if (await kullaniciYoneticisi.FindByEmailAsync(AdminEposta) != null)
        {
            return;
        }

        var admin = new Kullanici
        {
            UserName = AdminEposta,
            Email = AdminEposta,
            Ad = "İlhan",
            Soyad = "Dalçek"
        };

        var sonuc = await kullaniciYoneticisi.CreateAsync(admin, AdminSifre);
        // Admin oluşturulamazsa uygulama açılmaz, hata hemen görülür
        if (!sonuc.Succeeded)
        {
            throw new InvalidOperationException("Admin hesabı oluşturulamadı: "
                + string.Join(" ", sonuc.Errors.Select(hata => hata.Description)));
        }

        await kullaniciYoneticisi.AddToRoleAsync(admin, Roller.Admin);
    }
}
