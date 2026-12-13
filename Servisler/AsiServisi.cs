using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// Aşı kayıtlarını veritabanına ekler, günceller ve siler
public class AsiServisi : IAsiServisi
{
    private readonly VeriTabani _veriTabani;

    public AsiServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<AsiKaydi?> SahipKaydiGetirAsync(int id, string sahipId)
    {
        // Hayvanın adı form sayfasında, numarası geri dönülecek adreste kullanılır
        return await SahipKayitlari(sahipId)
            .AsNoTracking()
            .Include(asi => asi.EvcilHayvan)
            .FirstOrDefaultAsync(asi => asi.Id == id);
    }

    public async Task AsiEkleAsync(AsiKaydi asi)
    {
        _veriTabani.AsiKayitlari.Add(asi);
        await _veriTabani.SaveChangesAsync();
    }

    public async Task<bool> AsiGuncelleAsync(AsiKaydi guncel, string sahipId)
    {
        var mevcut = await SahipKayitlari(sahipId).FirstOrDefaultAsync(asi => asi.Id == guncel.Id);
        if (mevcut == null)
        {
            return false;
        }

        // Hayvan ve kaynak formdan gelmez, kayıttaki haliyle kalır
        mevcut.AsiAdi = guncel.AsiAdi;
        mevcut.YapildigiTarih = guncel.YapildigiTarih;
        mevcut.SonrakiDozTarihi = guncel.SonrakiDozTarihi;

        await _veriTabani.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AsiSilAsync(int id, string sahipId)
    {
        var silinecek = await SahipKayitlari(sahipId).FirstOrDefaultAsync(asi => asi.Id == id);
        if (silinecek == null)
        {
            return false;
        }

        _veriTabani.AsiKayitlari.Remove(silinecek);
        await _veriTabani.SaveChangesAsync();
        return true;
    }

    // Üyenin değiştirebileceği kayıtlar: kendi hayvanlarına kendisinin girdiği aşılar
    private IQueryable<AsiKaydi> SahipKayitlari(string sahipId)
    {
        return _veriTabani.AsiKayitlari
            .Where(asi => asi.Kaynak == AsiKaynagi.SahipBeyani && asi.EvcilHayvan!.SahipId == sahipId);
    }
}
