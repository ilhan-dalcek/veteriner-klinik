using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IMuayeneServisi'nin veritabanıyla çalışan hâli
public class MuayeneServisi : IMuayeneServisi
{
    private readonly VeriTabani _veriTabani;

    public MuayeneServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<Randevu?> TamamlananRandevuGetirAsync(int randevuId, int hekimId)
    {
        return await TamamlananRandevular(hekimId)
            .AsNoTracking()
            .Include(randevu => randevu.EvcilHayvan)
            .Include(randevu => randevu.Hizmet)
            .Include(randevu => randevu.Muayene)
            .FirstOrDefaultAsync(randevu => randevu.Id == randevuId);
    }

    public async Task<bool> NotKaydetAsync(Muayene muayene, int hekimId)
    {
        var randevu = await TamamlananRandevular(hekimId)
            .Include(kayit => kayit.Muayene)
            .FirstOrDefaultAsync(kayit => kayit.Id == muayene.RandevuId);
        if (randevu == null)
        {
            return false;
        }

        // Bir randevunun tek notu olur: ilk seferde eklenir, sonrakilerde aynı not değişir
        if (randevu.Muayene == null)
        {
            muayene.KayitZamani = DateTime.Now;
            _veriTabani.Muayeneler.Add(muayene);
        }
        else
        {
            randevu.Muayene.Sikayet = muayene.Sikayet;
            randevu.Muayene.Tani = muayene.Tani;
            randevu.Muayene.Tedavi = muayene.Tedavi;
        }

        await _veriTabani.SaveChangesAsync();
        return true;
    }

    public async Task<List<Randevu>> MuayeneGecmisiGetirAsync(int hayvanId, string sahipId)
    {
        // Numara tek başına yetmez; hayvanın sahibi de giriş yapan üye olmalı
        return await _veriTabani.Randevular
            .AsNoTracking()
            .Include(randevu => randevu.Veteriner)
            .Include(randevu => randevu.Hizmet)
            .Include(randevu => randevu.Muayene)
            .Where(randevu => randevu.EvcilHayvanId == hayvanId
                && randevu.EvcilHayvan!.SahipId == sahipId
                && randevu.Muayene != null)
            .OrderByDescending(randevu => randevu.BaslangicZamani)
            .ToListAsync();
    }

    // Hekimin tamamladığı randevular; başka bir hekimin randevu numarası gönderilse de bulunamaz
    private IQueryable<Randevu> TamamlananRandevular(int hekimId)
    {
        return _veriTabani.Randevular
            .Where(randevu => randevu.VeterinerId == hekimId && randevu.Durum == RandevuDurumu.Tamamlandi);
    }
}
