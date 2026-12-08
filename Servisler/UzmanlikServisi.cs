using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IUzmanlikServisi'nin veritabanıyla çalışan hâli
public class UzmanlikServisi : IUzmanlikServisi
{
    private readonly VeriTabani _veriTabani;

    public UzmanlikServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<List<UzmanlikOzeti>> UzmanliklariListeleAsync()
    {
        // Hekim sayısı, hekimler yüklenmeden veritabanında sayılır
        return await _veriTabani.UzmanlikAlanlari
            .OrderBy(uzmanlik => uzmanlik.Ad)
            .Select(uzmanlik => new UzmanlikOzeti(uzmanlik.Id, uzmanlik.Ad, uzmanlik.Veterinerler.Count))
            .ToListAsync();
    }

    public async Task<UzmanlikAlani?> UzmanlikGetirAsync(int id)
    {
        return await _veriTabani.UzmanlikAlanlari
            .AsNoTracking()
            .FirstOrDefaultAsync(uzmanlik => uzmanlik.Id == id);
    }

    public async Task<string?> UzmanlikEkleAsync(UzmanlikAlani uzmanlik)
    {
        if (await AdKullaniliyorMuAsync(uzmanlik.Ad, uzmanlik.Id))
        {
            return "Bu adla kayıtlı bir uzmanlık alanı zaten var.";
        }

        _veriTabani.UzmanlikAlanlari.Add(uzmanlik);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UzmanlikGuncelleAsync(UzmanlikAlani guncel)
    {
        var mevcut = await _veriTabani.UzmanlikAlanlari.FindAsync(guncel.Id);
        if (mevcut == null)
        {
            return "Uzmanlık alanı bulunamadı.";
        }

        if (await AdKullaniliyorMuAsync(guncel.Ad, guncel.Id))
        {
            return "Bu adla kayıtlı başka bir uzmanlık alanı var.";
        }

        mevcut.Ad = guncel.Ad;
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SilmeUyarisiAsync(int id)
    {
        // Uzmanlıklarından biri bu uzmanlık olan hekimler sayılır
        var hekimSayisi = await _veriTabani.Veterinerler
            .CountAsync(hekim => hekim.UzmanlikAlanlari.Any(uzmanlik => uzmanlik.Id == id));
        if (hekimSayisi == 0)
        {
            return null;
        }

        return $"Bu uzmanlık {hekimSayisi} hekimden kaldırılacak.";
    }

    public async Task<bool> UzmanlikSilAsync(int id)
    {
        var uzmanlik = await _veriTabani.UzmanlikAlanlari.FindAsync(id);
        if (uzmanlik == null)
        {
            return false;
        }

        // Hekimlerle bağlantısı (çoka-çok ara tablo) veritabanında birlikte silinir
        _veriTabani.UzmanlikAlanlari.Remove(uzmanlik);
        await _veriTabani.SaveChangesAsync();
        return true;
    }

    // Aynı adda başka bir uzmanlık var mı; düzenlenen kayıt kendisiyle karşılaştırılmaz
    private async Task<bool> AdKullaniliyorMuAsync(string ad, int haricTutulanId)
    {
        return await _veriTabani.UzmanlikAlanlari.AnyAsync(uzmanlik => uzmanlik.Ad == ad && uzmanlik.Id != haricTutulanId);
    }
}
