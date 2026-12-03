using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Servisler;

// IMusaitlikServisi'nin veritabanıyla çalışan hâli
public class MusaitlikServisi : IMusaitlikServisi
{
    private readonly VeriTabani _veriTabani;

    public MusaitlikServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<MusaitlikTablosu?> TabloyuGetirAsync(int hekimId)
    {
        var hekim = await HekimiGetirAsync(hekimId);
        if (hekim?.Klinik == null)
        {
            return null;
        }

        // Günler pazartesiden başlar; her günün aralıkları başlangıç saatine göre sıralanır
        var gunler = HaftaGunleri.Sirali
            .Select(gun => new MusaitlikGunu(
                gun,
                hekim.Klinik.CalismaSaatleri.FirstOrDefault(saat => saat.Gun == gun),
                hekim.MusaitlikSaatleri
                    .Where(aralik => aralik.Gun == gun)
                    .OrderBy(aralik => aralik.BaslangicSaati)
                    .ToList()))
            .ToList();

        return new MusaitlikTablosu(hekim.Id, $"{hekim.Ad} {hekim.Soyad}", hekim.Klinik.Ad,
            gunler, SaatSecenekleri(hekim.Klinik.CalismaSaatleri));
    }

    public async Task<string?> AralikEkleAsync(MusaitlikSaati aralik)
    {
        var hekim = await HekimiGetirAsync(aralik.VeterinerId);
        if (hekim?.Klinik == null)
        {
            return "Hekim bulunamadı.";
        }

        if (aralik.BitisSaati <= aralik.BaslangicSaati)
        {
            return "Bitiş saati başlangıçtan sonra olmalı.";
        }

        // Boş saatler çeyrek saatlik adımlarla hesaplanacağı için saatler 15 dakikanın katı olmalı
        if (!CeyrekSaatMi(aralik.BaslangicSaati) || !CeyrekSaatMi(aralik.BitisSaati))
        {
            return "Saatler 15 dakikanın katı olmalı.";
        }

        var gunAdi = HaftaGunleri.KucukHarfliAd(aralik.Gun);
        var klinikSaati = hekim.Klinik.CalismaSaatleri.FirstOrDefault(saat => saat.Gun == aralik.Gun);
        if (klinikSaati == null)
        {
            return $"Klinik {gunAdi} günleri kapalı.";
        }

        if (!klinikSaati.Kapsar(aralik.BaslangicSaati, aralik.BitisSaati))
        {
            return $"Aralık kliniğin {gunAdi} saatlerine ({klinikSaati.AcilisSaati:HH.mm}–{klinikSaati.KapanisSaati:HH.mm}) sığmıyor.";
        }

        // İki aralık, her biri ötekinin bitişinden önce başlıyorsa çakışır; uç uca gelen aralıklar çakışmaz
        var cakisan = hekim.MusaitlikSaatleri.FirstOrDefault(eski => eski.Gun == aralik.Gun
            && aralik.BaslangicSaati < eski.BitisSaati && eski.BaslangicSaati < aralik.BitisSaati);
        if (cakisan != null)
        {
            return $"Bu aralık {gunAdi} {cakisan.BaslangicSaati:HH.mm}–{cakisan.BitisSaati:HH.mm} aralığıyla çakışıyor.";
        }

        _veriTabani.MusaitlikSaatleri.Add(aralik);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> AralikSilAsync(int hekimId, int aralikId)
    {
        // Aralık, hekimin numarasıyla birlikte aranır; başka bir hekimin aralığı bulunamaz
        var aralik = await _veriTabani.MusaitlikSaatleri
            .FirstOrDefaultAsync(kayit => kayit.Id == aralikId && kayit.VeterinerId == hekimId);
        if (aralik == null)
        {
            return "Aralık bulunamadı.";
        }

        // Hekimin ileri tarihli ve saati dolduran randevuları alınır; haftanın günü bellekte karşılaştırılır
        var simdi = DateTime.Now;
        var randevular = await _veriTabani.Randevular
            .AsNoTracking()
            .Where(randevu => randevu.VeterinerId == hekimId
                && randevu.BaslangicZamani > simdi
                && (randevu.Durum == RandevuDurumu.Bekliyor || randevu.Durum == RandevuDurumu.Onaylandi))
            .ToListAsync();

        var araliktakiSayi = randevular.Count(randevu => randevu.BaslangicZamani.DayOfWeek == aralik.Gun
            && TimeOnly.FromDateTime(randevu.BaslangicZamani) < aralik.BitisSaati
            && aralik.BaslangicSaati < TimeOnly.FromDateTime(randevu.BitisZamani));
        if (araliktakiSayi > 0)
        {
            return $"Bu aralıkta ileri tarihli {araliktakiSayi} randevu var; randevusu olan aralık silinemez.";
        }

        _veriTabani.MusaitlikSaatleri.Remove(aralik);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    // Hekim, kliniğinin çalışma saatleri ve kendi aralıklarıyla birlikte
    private Task<Veteriner?> HekimiGetirAsync(int hekimId)
    {
        return _veriTabani.Veterinerler
            .Include(hekim => hekim.Klinik!)
                .ThenInclude(klinik => klinik.CalismaSaatleri)
            .Include(hekim => hekim.MusaitlikSaatleri)
            .FirstOrDefaultAsync(hekim => hekim.Id == hekimId);
    }

    // Formdaki saat listesi: kliniğin en erken açılışından en geç kapanışına 15'er dakika.
    private static List<TimeOnly> SaatSecenekleri(ICollection<CalismaSaati> calismaSaatleri)
    {
        var secenekler = new List<TimeOnly>();
        if (calismaSaatleri.Count == 0)
        {
            return secenekler;
        }

        var ilkDakika = calismaSaatleri.Min(saat => GunIcindekiDakika(saat.AcilisSaati));
        var sonDakika = calismaSaatleri.Max(saat => GunIcindekiDakika(saat.KapanisSaati));

        // Açılış çeyreğe denk gelmiyorsa bir sonraki çeyreğe ilerlenir (08.50 ise 09.00)
        if (ilkDakika % 15 != 0)
        {
            ilkDakika = ilkDakika + (15 - ilkDakika % 15);
        }

        for (var dakika = ilkDakika; dakika <= sonDakika; dakika += 15)
        {
            secenekler.Add(new TimeOnly(dakika / 60, dakika % 60));
        }

        return secenekler;
    }

    private static int GunIcindekiDakika(TimeOnly saat) => saat.Hour * 60 + saat.Minute;

    private static bool CeyrekSaatMi(TimeOnly saat) => saat.Minute % 15 == 0 && saat.Second == 0;
}
