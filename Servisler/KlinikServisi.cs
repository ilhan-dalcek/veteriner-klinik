using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;
using VeterinerKlinik.Yardimcilar;

namespace VeterinerKlinik.Servisler;

// IKlinikServisi'nin veritabanıyla çalışan hâli
public class KlinikServisi : IKlinikServisi
{
    private readonly VeriTabani _veriTabani;

    public KlinikServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<List<Klinik>> KlinikleriListeleAsync()
    {
        // Yalnızca okunacağı için değişiklik takibi kapatılır
        return await _veriTabani.Klinikler
            .AsNoTracking()
            .OrderBy(klinik => klinik.Ad)
            .ToListAsync();
    }

    public async Task<List<KlinikOzeti>> KlinikOzetleriniGetirAsync()
    {
        // Select ile yalnızca gereken sütunlar alınır; hizmetler ve hekimler yüklenmeden veritabanında sayılır
        return await _veriTabani.Klinikler
            .OrderBy(klinik => klinik.Ad)
            .Select(klinik => new KlinikOzeti(
                klinik.Id, klinik.Ad, klinik.Adres, klinik.Telefon, klinik.Hizmetler.Count, klinik.Veterinerler.Count))
            .ToListAsync();
    }

    public async Task<Klinik?> KlinikGetirAsync(int id)
    {
        return await _veriTabani.Klinikler
            .AsNoTracking()
            .Include(klinik => klinik.CalismaSaatleri)
            .Include(klinik => klinik.Hizmetler.OrderBy(hizmet => hizmet.Ad))
            // Hekimler uzmanlıkları ve verdikleri hizmetlerle gelir; sıralama yalnızca ilk Include'da yazılır
            .Include(klinik => klinik.Veterinerler.OrderBy(hekim => hekim.Ad).ThenBy(hekim => hekim.Soyad))
                .ThenInclude(hekim => hekim.UzmanlikAlanlari.OrderBy(uzmanlik => uzmanlik.Ad))
            .Include(klinik => klinik.Veterinerler)
                .ThenInclude(hekim => hekim.Hizmetler.OrderBy(hizmet => hizmet.Ad))
            // Hekim kartındaki çalıştığı günler müsaitlik saatlerinden çıkarılır
            .Include(klinik => klinik.Veterinerler)
                .ThenInclude(hekim => hekim.MusaitlikSaatleri)
            .FirstOrDefaultAsync(klinik => klinik.Id == id);
    }

    public async Task<List<Klinik>> HizmetleriyleListeleAsync(string? klinikAdi)
    {
        IQueryable<Klinik> sorgu = _veriTabani.Klinikler
            .AsNoTracking()
            .Include(klinik => klinik.Hizmetler.OrderBy(hizmet => hizmet.Ad))
                .ThenInclude(hizmet => hizmet.Veterinerler.OrderBy(hekim => hekim.Ad).ThenBy(hekim => hekim.Soyad));

        // Ad verildiyse süzülür: "Serdivan" yazınca "VetKlinik Serdivan" bulunur
        if (!string.IsNullOrWhiteSpace(klinikAdi))
        {
            var aranan = klinikAdi.Trim();
            sorgu = sorgu.Where(klinik => klinik.Ad.Contains(aranan));
        }

        return await sorgu
            .OrderBy(klinik => klinik.Ad)
            .ToListAsync();
    }

    public async Task<string?> KlinikEkleAsync(Klinik klinik)
    {
        if (await AdKullaniliyorMuAsync(klinik.Ad, klinik.Id))
        {
            return "Bu adla kayıtlı bir klinik zaten var.";
        }

        // Çalışma saatleri klinikle birlikte eklenir
        _veriTabani.Klinikler.Add(klinik);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> KlinikGuncelleAsync(Klinik guncel)
    {
        var mevcut = await _veriTabani.Klinikler
            .Include(klinik => klinik.CalismaSaatleri)
            .FirstOrDefaultAsync(klinik => klinik.Id == guncel.Id);
        if (mevcut == null)
        {
            return "Klinik bulunamadı.";
        }

        if (await AdKullaniliyorMuAsync(guncel.Ad, guncel.Id))
        {
            return "Bu adla kayıtlı başka bir klinik var.";
        }

        // Yeni saatler bir hekimin müsaitlik aralığını dışarıda bırakıyorsa kayıt yapılmaz
        var disaridaKalan = await DisaridaKalanAralikAsync(guncel);
        if (disaridaKalan != null)
        {
            return disaridaKalan;
        }

        mevcut.Ad = guncel.Ad;
        mevcut.Adres = guncel.Adres;
        mevcut.Telefon = guncel.Telefon;

        // Saatler gün gün eşlenir: kapatılan günün kaydı silinir, açık gün güncellenir ya da eklenir
        foreach (var gun in HaftaGunleri.Sirali)
        {
            var eski = mevcut.CalismaSaatleri.FirstOrDefault(saat => saat.Gun == gun);
            var yeni = guncel.CalismaSaatleri.FirstOrDefault(saat => saat.Gun == gun);

            if (yeni == null)
            {
                if (eski != null)
                {
                    _veriTabani.CalismaSaatleri.Remove(eski);
                }
            }
            else if (eski == null)
            {
                mevcut.CalismaSaatleri.Add(yeni);
            }
            else
            {
                eski.AcilisSaati = yeni.AcilisSaati;
                eski.KapanisSaati = yeni.KapanisSaati;
            }
        }

        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SilmeEngeliAsync(int id)
    {
        var hizmetSayisi = await _veriTabani.Hizmetler.CountAsync(hizmet => hizmet.KlinikId == id);
        if (hizmetSayisi > 0)
        {
            return $"Bu kliniğe bağlı {hizmetSayisi} hizmet var; hizmeti olan klinik silinemez.";
        }

        var hekimSayisi = await _veriTabani.Veterinerler.CountAsync(hekim => hekim.KlinikId == id);
        if (hekimSayisi > 0)
        {
            return $"Bu klinikte {hekimSayisi} hekim çalışıyor; hekimi olan klinik silinemez.";
        }

        return null;
    }

    public async Task<string?> KlinikSilAsync(int id)
    {
        var engel = await SilmeEngeliAsync(id);
        if (engel != null)
        {
            return engel;
        }

        var klinik = await _veriTabani.Klinikler.FindAsync(id);
        if (klinik == null)
        {
            return "Klinik bulunamadı.";
        }

        // Çalışma saatleri veritabanında klinikle birlikte silinir (Cascade)
        _veriTabani.Klinikler.Remove(klinik);
        await _veriTabani.SaveChangesAsync();
        return null;
    }

    // Aynı adda başka bir klinik var mı; düzenlenen klinik kendisiyle karşılaştırılmaz
    private async Task<bool> AdKullaniliyorMuAsync(string ad, int haricTutulanId)
    {
        return await _veriTabani.Klinikler.AnyAsync(klinik => klinik.Ad == ad && klinik.Id != haricTutulanId);
    }

    // Kliniğin hekimlerine ait aralıklar yeni çalışma saatlerine sığıyor mu; sığmayan ilk aralığın mesajı döner
    private async Task<string?> DisaridaKalanAralikAsync(Klinik guncel)
    {
        var araliklar = await _veriTabani.MusaitlikSaatleri
            .AsNoTracking()
            .Include(aralik => aralik.Veteriner)
            .Where(aralik => aralik.Veteriner!.KlinikId == guncel.Id)
            .ToListAsync();

        foreach (var aralik in araliklar)
        {
            // Kapatılan günün yeni saati yoktur; o güne girilmiş her aralık dışarıda kalır
            var yeniSaat = guncel.CalismaSaatleri.FirstOrDefault(saat => saat.Gun == aralik.Gun);
            if (yeniSaat == null || !yeniSaat.Kapsar(aralik.BaslangicSaati, aralik.BitisSaati))
            {
                return $"Vet. Hek. {aralik.Veteriner!.Ad} {aralik.Veteriner.Soyad}: {HaftaGunleri.KucukHarfliAd(aralik.Gun)} "
                    + $"{aralik.BaslangicSaati:HH.mm}–{aralik.BitisSaati:HH.mm} aralığı yeni saatlerin dışında kalıyor. Önce bu aralığı silin.";
            }
        }

        return null;
    }
}
