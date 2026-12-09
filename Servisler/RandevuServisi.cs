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
        var hata = await KurallariDeneAsync(randevu, sahipId);
        if (hata != null)
        {
            return hata;
        }

        randevu.Durum = RandevuDurumu.Bekliyor;
        randevu.OlusturmaZamani = DateTime.Now;
        _veriTabani.Randevular.Add(randevu);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<List<Randevu>> RandevulariListeleAsync(string sahipId)
    {
        return await UyeninRandevulari(sahipId)
            .AsNoTracking()
            .Include(randevu => randevu.EvcilHayvan)
            .Include(randevu => randevu.Veteriner)
            .Include(randevu => randevu.Hizmet!)
                .ThenInclude(hizmet => hizmet.Klinik)
            .OrderByDescending(randevu => randevu.BaslangicZamani)
            .ToListAsync();
    }

    public async Task<Randevu?> UyeninRandevusunuGetirAsync(int id, string sahipId)
    {
        return await UyeninRandevulari(sahipId)
            .AsNoTracking()
            .Include(randevu => randevu.EvcilHayvan)
            .Include(randevu => randevu.Veteriner)
            .Include(randevu => randevu.Hizmet)
            .FirstOrDefaultAsync(randevu => randevu.Id == id);
    }

    public async Task<Randevu?> BekleyenRandevuGetirAsync(int id, string sahipId)
    {
        return await BekleyenRandevular(sahipId)
            .AsNoTracking()
            .FirstOrDefaultAsync(randevu => randevu.Id == id);
    }

    public async Task<string?> RandevuGuncelleAsync(Randevu guncel, string sahipId)
    {
        var mevcut = await BekleyenRandevular(sahipId).FirstOrDefaultAsync(randevu => randevu.Id == guncel.Id);
        if (mevcut == null)
        {
            return "Randevu bulunamadı ya da artık değiştirilemez.";
        }

        // Hizmet değişmez; randevu henüz kesinleşmediği için süre ve ücret hizmetten yeniden okunur
        guncel.HizmetId = mevcut.HizmetId;
        var hata = await KurallariDeneAsync(guncel, sahipId);
        if (hata != null)
        {
            return hata;
        }

        mevcut.VeterinerId = guncel.VeterinerId;
        mevcut.EvcilHayvanId = guncel.EvcilHayvanId;
        mevcut.BaslangicZamani = guncel.BaslangicZamani;
        mevcut.SureDakika = guncel.SureDakika;
        mevcut.Ucret = guncel.Ucret;
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<bool> RandevuIptalEtAsync(int id, string sahipId)
    {
        var simdi = DateTime.Now;
        var randevu = await UyeninRandevulari(sahipId)
            .FirstOrDefaultAsync(kayit => kayit.Id == id
                && (kayit.Durum == RandevuDurumu.Bekliyor || kayit.Durum == RandevuDurumu.Onaylandi)
                && kayit.BaslangicZamani > simdi);
        if (randevu == null)
        {
            return false;
        }

        // Kayıt silinmez; İptal edildi durumu hekimin saatini boşaltır
        randevu.Durum = RandevuDurumu.IptalEdildi;
        await _veriTabani.SaveChangesAsync();
        return true;
    }

    public async Task<List<Randevu>> HekiminRandevulariniListeleAsync(int hekimId, RandevuSuzgeci suzgec)
    {
        var sorgu = AyrintiliRandevular().Where(randevu => randevu.VeterinerId == hekimId);

        // Onay bekleyenlerde ve bugünkülerde en yakın saat, bütün randevularda en yeni tarih üstte durur
        switch (suzgec)
        {
            case RandevuSuzgeci.Bekleyen:
                sorgu = sorgu
                    .Where(randevu => randevu.Durum == RandevuDurumu.Bekliyor)
                    .OrderBy(randevu => randevu.BaslangicZamani);
                break;
            case RandevuSuzgeci.Bugun:
                sorgu = sorgu
                    .Where(randevu => randevu.BaslangicZamani.Date == DateTime.Today)
                    .OrderBy(randevu => randevu.BaslangicZamani);
                break;
            default:
                sorgu = sorgu.OrderByDescending(randevu => randevu.BaslangicZamani);
                break;
        }

        return await sorgu.ToListAsync();
    }

    public async Task<int> OnayBekleyenSayisiAsync(string kullaniciId)
    {
        return await _veriTabani.Randevular.CountAsync(randevu =>
            randevu.Veteriner!.KullaniciId == kullaniciId && randevu.Durum == RandevuDurumu.Bekliyor);
    }

    public async Task<List<Randevu>> TumRandevulariListeleAsync()
    {
        return await AyrintiliRandevular()
            .OrderByDescending(randevu => randevu.BaslangicZamani)
            .ToListAsync();
    }

    public async Task<Randevu?> RandevuGetirAsync(int id)
    {
        return await AyrintiliRandevular().FirstOrDefaultAsync(randevu => randevu.Id == id);
    }

    public async Task<bool> RandevuOnaylaAsync(int id, int? hekimId)
    {
        return await YanitlaAsync(id, hekimId, RandevuDurumu.Onaylandi);
    }

    public async Task<bool> RandevuReddetAsync(int id, int? hekimId)
    {
        return await YanitlaAsync(id, hekimId, RandevuDurumu.Reddedildi);
    }

    public async Task<bool> RandevuTamamlaAsync(int id, int hekimId)
    {
        var simdi = DateTime.Now;
        var randevu = await _veriTabani.Randevular.FirstOrDefaultAsync(kayit => kayit.Id == id
            && kayit.VeterinerId == hekimId
            && kayit.Durum == RandevuDurumu.Onaylandi
            && kayit.BaslangicZamani <= simdi);
        if (randevu == null)
        {
            return false;
        }

        randevu.Durum = RandevuDurumu.Tamamlandi;
        await _veriTabani.SaveChangesAsync();
        return true;
    }

    public async Task<string?> SilmeEngeliAsync(int id)
    {
        if (await _veriTabani.Muayeneler.AnyAsync(muayene => muayene.RandevuId == id))
        {
            return "Bu randevunun muayene notu var; muayene notu olan randevu silinemez.";
        }

        return null;
    }

    public async Task<string?> RandevuSilAsync(int id)
    {
        var engel = await SilmeEngeliAsync(id);
        if (engel != null)
        {
            return engel;
        }

        var randevu = await _veriTabani.Randevular.FindAsync(id);
        if (randevu == null)
        {
            return "Randevu bulunamadı.";
        }

        _veriTabani.Randevular.Remove(randevu);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    // Hekimin numarası sorguya yazılır; başka bir hekimin randevusu hiç yokmuş gibi bulunamaz. Admin için numara null gelir.
    private async Task<bool> YanitlaAsync(int id, int? hekimId, RandevuDurumu yanit)
    {
        var randevu = await _veriTabani.Randevular.FirstOrDefaultAsync(kayit => kayit.Id == id
            && kayit.Durum == RandevuDurumu.Bekliyor
            && (hekimId == null || kayit.VeterinerId == hekimId));
        if (randevu == null)
        {
            return false;
        }

        randevu.Durum = yanit;
        await _veriTabani.SaveChangesAsync();
        return true;
    }

    // Hekimin ve adminin listelerinde gösterilen kayıtlarla birlikte randevular
    private IQueryable<Randevu> AyrintiliRandevular()
    {
        return _veriTabani.Randevular
            .AsNoTracking()
            .Include(randevu => randevu.EvcilHayvan!)
                .ThenInclude(hayvan => hayvan.Sahip)
            .Include(randevu => randevu.Veteriner)
            .Include(randevu => randevu.Hizmet!)
                .ThenInclude(hizmet => hizmet.Klinik);
    }

    // Randevu alırken de değiştirirken de aynı kurallar sırayla denenir. Tutmayan kuralın nedeni döner, hepsi tutarsa null.
    private async Task<string?> KurallariDeneAsync(Randevu randevu, string sahipId)
    {
        var hizmet = await _veriTabani.Hizmetler.FindAsync(randevu.HizmetId);
        if (hizmet == null)
        {
            return "Seçilen hizmet bulunamadı.";
        }

        // Süre ve ücret o anki hizmetten kopyalanır; hizmet sonradan değişse de randevudaki değer kalır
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
        // Değiştirilen randevu kendisiyle çakışmış sayılmaz; yeni randevunun numarası 0 olduğu için ona etkisi yok.
        // Bitiş zamanının veritabanında sütunu olmadığı için çakışma bellekte kontrol edilir.
        var gununBasi = randevu.BaslangicZamani.Date;
        var ertesiGun = gununBasi.AddDays(1);
        var gununRandevulari = await _veriTabani.Randevular
            .AsNoTracking()
            .Where(eski => eski.VeterinerId == hekim.Id && eski.Id != randevu.Id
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

        return null;
    }

    // Randevu, hayvanın sahibi üzerinden üyeye bağlanır; numarayı değiştiren üye başkasının randevusuna ulaşamaz
    private IQueryable<Randevu> UyeninRandevulari(string sahipId)
    {
        return _veriTabani.Randevular.Where(randevu => randevu.EvcilHayvan!.SahipId == sahipId);
    }

    // Üyenin değiştirebileceği randevular: Bekliyor durumunda ve saati gelmemiş
    private IQueryable<Randevu> BekleyenRandevular(string sahipId)
    {
        var simdi = DateTime.Now;
        return UyeninRandevulari(sahipId)
            .Where(randevu => randevu.Durum == RandevuDurumu.Bekliyor && randevu.BaslangicZamani > simdi);
    }
}
