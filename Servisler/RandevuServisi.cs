using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Servisler;

// IRandevuServisi'nin veritabanıyla çalışan hâli
public class RandevuServisi : IRandevuServisi
{
    private readonly VeriTabani _veriTabani;

    public RandevuServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<Hizmet?> HizmetVeHekimleriGetirAsync(int hizmetId)
    {
        return await _veriTabani.Hizmetler
            .AsNoTracking()
            .Include(hizmet => hizmet.Klinik!)
                .ThenInclude(klinik => klinik.CalismaSaatleri)
            .Include(hizmet => hizmet.Veterinerler.OrderBy(hekim => hekim.Ad).ThenBy(hekim => hekim.Soyad))
            .FirstOrDefaultAsync(hizmet => hizmet.Id == hizmetId);
    }

    public async Task<string?> RandevuOlusturAsync(Randevu randevu, string sahipId)
    {
        var hizmet = await _veriTabani.Hizmetler.FindAsync(randevu.HizmetId);
        if (hizmet == null)
        {
            return "Seçilen hizmet bulunamadı.";
        }

        // Süre ve ücret, randevunun alındığı andaki hizmetten kopyalanır
        randevu.SureDakika = hizmet.SureDakika;
        randevu.Ucret = hizmet.Ucret;

        // Hekim, verdiği hizmetler arasında bu hizmet varsa bulunur
        var hekim = await _veriTabani.Veterinerler
            .AsNoTracking()
            .Include(kayit => kayit.MusaitlikSaatleri)
            .FirstOrDefaultAsync(kayit => kayit.Id == randevu.VeterinerId
                && kayit.Hizmetler.Any(verilen => verilen.Id == hizmet.Id));
        if (hekim == null)
        {
            return "Seçilen hekim bu hizmeti vermiyor.";
        }

        if (randevu.BaslangicZamani <= DateTime.Now)
        {
            return "Geçmiş bir saate randevu alınamaz.";
        }

        var gun = randevu.BaslangicZamani.DayOfWeek;
        var gununAraliklari = hekim.MusaitlikSaatleri
            .Where(aralik => aralik.Gun == gun)
            .OrderBy(aralik => aralik.BaslangicSaati)
            .ToList();
        if (gununAraliklari.Count == 0)
        {
            return $"Hekim {HaftaGunleri.KucukHarfliAd(gun)} günleri randevu vermiyor.";
        }

        // Randevu, başlangıcına hizmet süresi eklenerek aralıklardan birine baştan sona sığmalı.
        // Gece yarısını geçen randevuda bitiş saati başlangıçtan küçük çıkar; böyle bir randevu hiçbir aralığa sığmaz.
        var baslangicSaati = TimeOnly.FromDateTime(randevu.BaslangicZamani);
        var bitisSaati = baslangicSaati.AddMinutes(randevu.SureDakika);
        var sigiyor = baslangicSaati < bitisSaati
            && gununAraliklari.Any(aralik => aralik.BaslangicSaati <= baslangicSaati && bitisSaati <= aralik.BitisSaati);
        if (!sigiyor)
        {
            var araliklar = string.Join(", ", gununAraliklari
                .Select(aralik => $"{aralik.BaslangicSaati:HH.mm}–{aralik.BitisSaati:HH.mm}"));
            return $"Hekim bu saatte müsait değil. {randevu.SureDakika} dakikalık randevu, hekimin " +
                $"{HaftaGunleri.KucukHarfliAd(gun)} aralıklarından birine sığmalı: {araliklar}.";
        }

        // Hekimin o günkü, saati dolduran randevuları; Reddedildi ve İptal edildi saati boşaltır.
        // Bitiş zamanının veritabanında sütunu olmadığı için çakışma bellekte kontrol edilir.
        var gununBasi = randevu.BaslangicZamani.Date;
        var ertesiGun = gununBasi.AddDays(1);
        var gununRandevulari = await _veriTabani.Randevular
            .AsNoTracking()
            .Where(eski => eski.VeterinerId == hekim.Id
                && eski.BaslangicZamani >= gununBasi && eski.BaslangicZamani < ertesiGun
                && (eski.Durum == RandevuDurumu.Bekliyor || eski.Durum == RandevuDurumu.Onaylandi
                    || eski.Durum == RandevuDurumu.Tamamlandi))
            .ToListAsync();

        // İki randevu, her biri ötekinin bitişinden önce başlıyorsa çakışır; uç uca gelenler çakışmaz
        var cakisan = gununRandevulari.FirstOrDefault(eski =>
            randevu.BaslangicZamani < eski.BitisZamani && eski.BaslangicZamani < randevu.BitisZamani);
        if (cakisan != null)
        {
            return $"Bu saat, hekimin {cakisan.BaslangicZamani:HH.mm}–{cakisan.BitisZamani:HH.mm} arasındaki randevusuyla çakışıyor.";
        }

        var hayvanUyeninMi = await _veriTabani.EvcilHayvanlar
            .AnyAsync(hayvan => hayvan.Id == randevu.EvcilHayvanId && hayvan.SahipId == sahipId);
        if (!hayvanUyeninMi)
        {
            return "Seçilen hayvan bulunamadı.";
        }

        randevu.Durum = RandevuDurumu.Bekliyor;
        randevu.OlusturmaZamani = DateTime.Now;
        _veriTabani.Randevular.Add(randevu);
        await _veriTabani.SaveChangesAsync();
        return null;
    }
}
