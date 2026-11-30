using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Kimlik;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IVeterinerServisi'nin veritabanı ve Identity ile çalışan hâli
public class VeterinerServisi : IVeterinerServisi
{
    private readonly VeriTabani _veriTabani;
    private readonly UserManager<Kullanici> _kullaniciYoneticisi;

    public VeterinerServisi(VeriTabani veriTabani, UserManager<Kullanici> kullaniciYoneticisi)
    {
        _veriTabani = veriTabani;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    public async Task<List<VeterinerOzeti>> VeterinerleriListeleAsync(int? klinikId, int? uzmanlikId)
    {
        IQueryable<Veteriner> sorgu = _veriTabani.Veterinerler;

        if (klinikId.HasValue)
        {
            sorgu = sorgu.Where(hekim => hekim.KlinikId == klinikId.Value);
        }

        // Çoka-çok ilişkide süzme: hekimin uzmanlıklarından biri seçilen uzmanlık mı
        if (uzmanlikId.HasValue)
        {
            sorgu = sorgu.Where(hekim => hekim.UzmanlikAlanlari.Any(uzmanlik => uzmanlik.Id == uzmanlikId.Value));
        }

        // Select ile yalnızca listede gösterilenler alınır; uzmanlık adları her hekim için ayrı bir liste olur
        return await sorgu
            .OrderBy(hekim => hekim.Klinik!.Ad)
            .ThenBy(hekim => hekim.Ad)
            .ThenBy(hekim => hekim.Soyad)
            .Select(hekim => new VeterinerOzeti(
                hekim.Id,
                hekim.Ad,
                hekim.Soyad,
                hekim.Kullanici!.Email ?? string.Empty,
                hekim.Klinik!.Ad,
                hekim.UzmanlikAlanlari.OrderBy(uzmanlik => uzmanlik.Ad).Select(uzmanlik => uzmanlik.Ad).ToList(),
                hekim.Hizmetler.Count,
                // Haftalık müsaitlik dakika olarak veritabanında toplanır; Hour ve Minute SQL'de DATEPART olur
                hekim.MusaitlikSaatleri.Sum(aralik =>
                    aralik.BitisSaati.Hour * 60 + aralik.BitisSaati.Minute
                    - aralik.BaslangicSaati.Hour * 60 - aralik.BaslangicSaati.Minute)))
            .ToListAsync();
    }

    public async Task<Veteriner?> VeterinerGetirAsync(int id)
    {
        return await _veriTabani.Veterinerler
            .AsNoTracking()
            .Include(hekim => hekim.Klinik)
            .Include(hekim => hekim.Kullanici)
            .Include(hekim => hekim.UzmanlikAlanlari.OrderBy(uzmanlik => uzmanlik.Ad))
            .Include(hekim => hekim.Hizmetler.OrderBy(hizmet => hizmet.Ad))
            .AsSplitQuery()
            .FirstOrDefaultAsync(hekim => hekim.Id == id);
    }

    public async Task<Veteriner?> KullanicininHekiminiGetirAsync(string kullaniciId)
    {
        // Müsaitlik saatleri, paneldeki hekim kartında çalıştığı günleri göstermek için gelir
        return await _veriTabani.Veterinerler
            .AsNoTracking()
            .Include(hekim => hekim.Klinik)
            .Include(hekim => hekim.UzmanlikAlanlari.OrderBy(uzmanlik => uzmanlik.Ad))
            .Include(hekim => hekim.Hizmetler.OrderBy(hizmet => hizmet.Ad))
            .Include(hekim => hekim.MusaitlikSaatleri)
            .AsSplitQuery()
            .FirstOrDefaultAsync(hekim => hekim.KullaniciId == kullaniciId);
    }

    public async Task<List<Veteriner>> FavoriHekimleriGetirAsync(List<int> idler)
    {
        // Contains SQL'de IN olur; müsaitlik saatleri kartta çalıştığı günleri göstermek için gelir
        return await _veriTabani.Veterinerler
            .AsNoTracking()
            .Where(hekim => idler.Contains(hekim.Id))
            .Include(hekim => hekim.Klinik)
            .Include(hekim => hekim.UzmanlikAlanlari.OrderBy(uzmanlik => uzmanlik.Ad))
            .Include(hekim => hekim.Hizmetler.OrderBy(hizmet => hizmet.Ad))
            .Include(hekim => hekim.MusaitlikSaatleri)
            .AsSplitQuery()
            .OrderBy(hekim => hekim.Klinik!.Ad)
            .ThenBy(hekim => hekim.Ad)
            .ThenBy(hekim => hekim.Soyad)
            .ToListAsync();
    }

    public async Task<string?> VeterinerEkleAsync(Veteriner hekim, string eposta, string sifre,
        List<int> uzmanlikIdleri, List<int> hizmetIdleri)
    {
        if (!await _veriTabani.Klinikler.AnyAsync(klinik => klinik.Id == hekim.KlinikId))
        {
            return "Seçilen klinik bulunamadı.";
        }

        var secimHatasi = await SecimleriYukleAsync(hekim, uzmanlikIdleri, hizmetIdleri);
        if (secimHatasi != null)
        {
            return secimHatasi;
        }

        // Hesap, rol ve hekim kaydı tek işlemde yazılır; CommitAsync'e ulaşılmazsa hepsi geri alınır
        await using var islem = await _veriTabani.Database.BeginTransactionAsync();

        // Kullanıcı adı olarak e-posta kullanılır; ad soyad menüde görünsün diye hesaba da yazılır
        var kullanici = new Kullanici
        {
            UserName = eposta,
            Email = eposta,
            Ad = hekim.Ad,
            Soyad = hekim.Soyad
        };

        var sonuc = await _kullaniciYoneticisi.CreateAsync(kullanici, sifre);
        if (sonuc.Succeeded)
        {
            sonuc = await _kullaniciYoneticisi.AddToRoleAsync(kullanici, Roller.Veteriner);
        }
        if (!sonuc.Succeeded)
        {
            return string.Join(" ", sonuc.Errors.Select(hata => hata.Description));
        }

        hekim.KullaniciId = kullanici.Id;
        _veriTabani.Veterinerler.Add(hekim);
        await _veriTabani.SaveChangesAsync();

        await islem.CommitAsync();
        return null;
    }

    public async Task<string?> VeterinerGuncelleAsync(Veteriner guncel, List<int> uzmanlikIdleri, List<int> hizmetIdleri)
    {
        var mevcut = await _veriTabani.Veterinerler
            .Include(hekim => hekim.Kullanici)
            .Include(hekim => hekim.UzmanlikAlanlari)
            .Include(hekim => hekim.Hizmetler)
            .AsSplitQuery()
            .FirstOrDefaultAsync(hekim => hekim.Id == guncel.Id);
        if (mevcut == null)
        {
            return "Hekim bulunamadı.";
        }

        // Hizmetler hekimin kayıtlı kliniğine göre süzülür; formdan gelen klinik kullanılmaz
        var secimHatasi = await SecimleriYukleAsync(mevcut, uzmanlikIdleri, hizmetIdleri);
        if (secimHatasi != null)
        {
            return secimHatasi;
        }

        mevcut.Ad = guncel.Ad;
        mevcut.Soyad = guncel.Soyad;
        mevcut.Telefon = guncel.Telefon;

        // Hesaptaki ad soyad da değişir; hekimin menüdeki adı bir sonraki girişte yenilenir
        if (mevcut.Kullanici != null)
        {
            mevcut.Kullanici.Ad = guncel.Ad;
            mevcut.Kullanici.Soyad = guncel.Soyad;
        }

        await _veriTabani.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SilmeEngeliAsync(int id)
    {
        var randevuSayisi = await _veriTabani.Randevular.CountAsync(randevu => randevu.VeterinerId == id);
        if (randevuSayisi > 0)
        {
            return $"Bu hekimin {randevuSayisi} randevusu var; randevusu olan hekim silinemez.";
        }

        return null;
    }

    public async Task<string?> VeterinerSilAsync(int id)
    {
        var engel = await SilmeEngeliAsync(id);
        if (engel != null)
        {
            return engel;
        }

        var hekim = await _veriTabani.Veterinerler
            .Include(kayit => kayit.Kullanici)
            .FirstOrDefaultAsync(kayit => kayit.Id == id);
        if (hekim == null)
        {
            return null;
        }

        await using var islem = await _veriTabani.Database.BeginTransactionAsync();

        // Hesap hekim kaydına bağlı (Restrict) olduğu için önce hekim kaydı silinir.
        // Müsaitlik saatleri ile uzmanlık ve hizmet bağlantıları veritabanında birlikte gider (Cascade).
        _veriTabani.Veterinerler.Remove(hekim);
        await _veriTabani.SaveChangesAsync();

        if (hekim.Kullanici != null)
        {
            var sonuc = await _kullaniciYoneticisi.DeleteAsync(hekim.Kullanici);
            if (!sonuc.Succeeded)
            {
                return string.Join(" ", sonuc.Errors.Select(hata => hata.Description));
            }
        }

        await islem.CommitAsync();
        return null;
    }

    // Seçilen uzmanlıklar ve hekimin kliniğindeki hizmetler veritabanından alınıp hekime bağlanır.
    // Olmayan numaralar ve başka kliniğin hizmetleri sorguda elendiği için hekime eklenmez.
    private async Task<string?> SecimleriYukleAsync(Veteriner hekim, List<int> uzmanlikIdleri, List<int> hizmetIdleri)
    {
        var uzmanliklar = await _veriTabani.UzmanlikAlanlari
            .Where(uzmanlik => uzmanlikIdleri.Contains(uzmanlik.Id))
            .ToListAsync();
        if (uzmanliklar.Count == 0)
        {
            return "En az bir uzmanlık alanı seçin.";
        }

        var hizmetler = await _veriTabani.Hizmetler
            .Where(hizmet => hizmetIdleri.Contains(hizmet.Id) && hizmet.KlinikId == hekim.KlinikId)
            .ToListAsync();

        // Eski seçimler boşaltılıp yenileri eklenir; EF Core ara tabloya yalnızca farkı yazar
        hekim.UzmanlikAlanlari.Clear();
        foreach (var uzmanlik in uzmanliklar)
        {
            hekim.UzmanlikAlanlari.Add(uzmanlik);
        }

        hekim.Hizmetler.Clear();
        foreach (var hizmet in hizmetler)
        {
            hekim.Hizmetler.Add(hizmet);
        }

        return null;
    }
}
