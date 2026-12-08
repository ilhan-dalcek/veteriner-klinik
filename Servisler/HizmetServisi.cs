using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IHizmetServisi'nin veritabanıyla çalışan hâli
public class HizmetServisi : IHizmetServisi
{
    private readonly VeriTabani _veriTabani;

    public HizmetServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<List<Hizmet>> HizmetleriListeleAsync(int? klinikId)
    {
        IQueryable<Hizmet> sorgu = _veriTabani.Hizmetler
            .AsNoTracking()
            .Include(hizmet => hizmet.Klinik);

        // Klinik seçildiyse sorguya filtre eklenir; seçilmediyse bütün hizmetler gelir
        if (klinikId.HasValue)
        {
            sorgu = sorgu.Where(hizmet => hizmet.KlinikId == klinikId.Value);
        }

        return await sorgu
            .OrderBy(hizmet => hizmet.Klinik!.Ad)
            .ThenBy(hizmet => hizmet.Ad)
            .ToListAsync();
    }

    public async Task<Hizmet?> HizmetGetirAsync(int id)
    {
        return await _veriTabani.Hizmetler
            .AsNoTracking()
            .Include(hizmet => hizmet.Klinik)
            .FirstOrDefaultAsync(hizmet => hizmet.Id == id);
    }

    public async Task<string?> HizmetEkleAsync(Hizmet hizmet)
    {
        if (!await _veriTabani.Klinikler.AnyAsync(klinik => klinik.Id == hizmet.KlinikId))
        {
            return "Seçilen klinik bulunamadı.";
        }

        if (await AdKullaniliyorMuAsync(hizmet.KlinikId, hizmet.Ad, hizmet.Id))
        {
            return "Bu klinikte aynı adda bir hizmet var.";
        }

        _veriTabani.Hizmetler.Add(hizmet);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> HizmetGuncelleAsync(Hizmet guncel)
    {
        var mevcut = await _veriTabani.Hizmetler.FindAsync(guncel.Id);
        if (mevcut == null)
        {
            return "Hizmet bulunamadı.";
        }

        // Ad, hizmetin kayıtlı kliniğinde karşılaştırılır; formdan gelen klinik kullanılmaz
        if (await AdKullaniliyorMuAsync(mevcut.KlinikId, guncel.Ad, mevcut.Id))
        {
            return "Bu klinikte aynı adda bir hizmet var.";
        }

        mevcut.Ad = guncel.Ad;
        mevcut.SureDakika = guncel.SureDakika;
        mevcut.Ucret = guncel.Ucret;
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SilmeEngeliAsync(int id)
    {
        var randevuSayisi = await _veriTabani.Randevular.CountAsync(randevu => randevu.HizmetId == id);
        if (randevuSayisi > 0)
        {
            return $"Bu hizmetle alınmış {randevuSayisi} randevu var; randevusu olan hizmet silinemez.";
        }

        return null;
    }

    public async Task<string?> SilmeUyarisiAsync(int id)
    {
        // Verdiği hizmetlerden biri bu hizmet olan hekimler sayılır
        var hekimSayisi = await _veriTabani.Veterinerler
            .CountAsync(hekim => hekim.Hizmetler.Any(hizmet => hizmet.Id == id));
        if (hekimSayisi == 0)
        {
            return null;
        }

        return $"Bu hizmet {hekimSayisi} hekimden kaldırılacak.";
    }

    public async Task<string?> HizmetSilAsync(int id)
    {
        var engel = await SilmeEngeliAsync(id);
        if (engel != null)
        {
            return engel;
        }

        var hizmet = await _veriTabani.Hizmetler.FindAsync(id);
        if (hizmet == null)
        {
            return "Hizmet bulunamadı.";
        }

        // Hekimlerle bağlantısı (çoka-çok ara tablo) veritabanında birlikte silinir
        _veriTabani.Hizmetler.Remove(hizmet);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    // Aynı klinikte aynı adda başka hizmet var mı; düzenlenen hizmet kendisiyle karşılaştırılmaz
    private async Task<bool> AdKullaniliyorMuAsync(int klinikId, string ad, int haricTutulanId)
    {
        return await _veriTabani.Hizmetler.AnyAsync(hizmet =>
            hizmet.KlinikId == klinikId && hizmet.Ad == ad && hizmet.Id != haricTutulanId);
    }
}
