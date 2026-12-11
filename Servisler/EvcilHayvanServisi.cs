using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IEvcilHayvanServisi'nin veritabanıyla çalışan hâli
public class EvcilHayvanServisi : IEvcilHayvanServisi
{
    private readonly VeriTabani _veriTabani;

    public EvcilHayvanServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<List<EvcilHayvan>> HayvanlariListeleAsync(string sahipId)
    {
        return await _veriTabani.EvcilHayvanlar
            .AsNoTracking()
            .Where(hayvan => hayvan.SahipId == sahipId)
            .OrderBy(hayvan => hayvan.Ad)
            .ThenBy(hayvan => hayvan.Id)
            .ToListAsync();
    }

    public async Task<EvcilHayvan?> HayvanGetirAsync(int id, string sahipId)
    {
        // Numara tek başına yetmez; hayvanın sahibi de giriş yapan üye olmalı
        return await _veriTabani.EvcilHayvanlar
            .AsNoTracking()
            .FirstOrDefaultAsync(hayvan => hayvan.Id == id && hayvan.SahipId == sahipId);
    }

    public async Task<EvcilHayvan?> HayvanDetayGetirAsync(int id, string sahipId)
    {
        // Aşılar yapıldığı tarihe göre yeniden eskiye sıralı gelir; aynı gün yapılanlar ada göre dizilir
        return await _veriTabani.EvcilHayvanlar
            .AsNoTracking()
            .Include(hayvan => hayvan.AsiKayitlari
                .OrderByDescending(asi => asi.YapildigiTarih)
                .ThenBy(asi => asi.AsiAdi))
            .FirstOrDefaultAsync(hayvan => hayvan.Id == id && hayvan.SahipId == sahipId);
    }

    public async Task<List<EvcilHayvan>> AdlaHayvanlariGetirAsync(string ad, string sahipId)
    {
        // Yalnızca bu üyenin hayvanları aranır; ad karşılaştırmasında büyük-küçük harf fark etmez
        var aranan = ad.Trim();
        return await _veriTabani.EvcilHayvanlar
            .AsNoTracking()
            .Include(hayvan => hayvan.AsiKayitlari
                .OrderByDescending(asi => asi.YapildigiTarih)
                .ThenBy(asi => asi.AsiAdi))
            .Where(hayvan => hayvan.SahipId == sahipId && hayvan.Ad == aranan)
            .OrderBy(hayvan => hayvan.DogumTarihi)
            .ToListAsync();
    }

    public async Task HayvanEkleAsync(EvcilHayvan hayvan)
    {
        _veriTabani.EvcilHayvanlar.Add(hayvan);
        await _veriTabani.SaveChangesAsync();
    }

    public async Task<bool> HayvanGuncelleAsync(EvcilHayvan guncel, string sahipId)
    {
        var mevcut = await _veriTabani.EvcilHayvanlar
            .FirstOrDefaultAsync(hayvan => hayvan.Id == guncel.Id && hayvan.SahipId == sahipId);
        if (mevcut == null)
        {
            return false;
        }

        // Sahibi formdan gelmez, kayıttaki hâliyle kalır
        mevcut.Ad = guncel.Ad;
        mevcut.Tur = guncel.Tur;
        mevcut.Irk = guncel.Irk;
        mevcut.DogumTarihi = guncel.DogumTarihi;
        mevcut.Kilo = guncel.Kilo;

        // Yeni fotoğraf yüklendiyse adı değişir; boşsa mevcut fotoğraf kalır
        if (guncel.FotografAdi != null)
        {
            mevcut.FotografAdi = guncel.FotografAdi;
        }

        await _veriTabani.SaveChangesAsync();
        return true;
    }

    public async Task<string?> SilmeEngeliAsync(int id)
    {
        var randevuSayisi = await _veriTabani.Randevular.CountAsync(randevu => randevu.EvcilHayvanId == id);
        if (randevuSayisi > 0)
        {
            return $"Bu hayvanın {randevuSayisi} randevu kaydı var; randevusu olan hayvan silinemez.";
        }

        return null;
    }

    public async Task<string?> SilmeUyarisiAsync(int id)
    {
        var asiSayisi = await _veriTabani.AsiKayitlari.CountAsync(asi => asi.EvcilHayvanId == id);
        if (asiSayisi == 0)
        {
            return null;
        }

        return $"Hayvanın {asiSayisi} aşı kaydı da silinecek.";
    }

    public async Task<string?> HayvanSilAsync(int id, string sahipId)
    {
        var silinecek = await _veriTabani.EvcilHayvanlar
            .FirstOrDefaultAsync(hayvan => hayvan.Id == id && hayvan.SahipId == sahipId);
        if (silinecek == null)
        {
            return "Hayvan bulunamadı.";
        }

        var engel = await SilmeEngeliAsync(id);
        if (engel != null)
        {
            return engel;
        }

        // Aşı kayıtları veritabanında hayvanla birlikte silinir
        _veriTabani.EvcilHayvanlar.Remove(silinecek);
        await _veriTabani.SaveChangesAsync();
        return null;
    }
}
