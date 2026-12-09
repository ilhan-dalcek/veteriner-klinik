using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Dtos;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

namespace VeterinerKlinik.Servisler;

// IRaporServisi'nin veritabanıyla çalışan hâli
public class RaporServisi : IRaporServisi
{
    private readonly VeriTabani _veriTabani;

    public RaporServisi(VeriTabani veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<List<HizmetRaporuDto>?> HizmetRaporuGetirAsync(int? klinikId, DateOnly? baslangic, DateOnly? bitis)
    {
        // Reddedilen ve iptal edilen randevular sayılmaz
        IQueryable<Randevu> sorgu = _veriTabani.Randevular
            .Where(randevu => randevu.Durum != RandevuDurumu.Reddedildi && randevu.Durum != RandevuDurumu.IptalEdildi);

        if (klinikId.HasValue)
        {
            if (!await _veriTabani.Klinikler.AnyAsync(klinik => klinik.Id == klinikId.Value))
            {
                return null;
            }

            sorgu = sorgu.Where(randevu => randevu.Hizmet!.KlinikId == klinikId.Value);
        }

        // Tarihler gün olarak gelir: başlangıç gününün başından bitiş gününün sonuna kadar
        if (baslangic.HasValue)
        {
            var ilkAn = baslangic.Value.ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(randevu => randevu.BaslangicZamani >= ilkAn);
        }

        if (bitis.HasValue)
        {
            var ertesiGun = bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(randevu => randevu.BaslangicZamani < ertesiGun);
        }

        // Randevular hizmet adına göre gruplanır; ciro yalnızca tamamlanan randevuların ücretinden hesaplanır
        return await sorgu
            .GroupBy(randevu => randevu.Hizmet!.Ad)
            .Select(grup => new HizmetRaporuDto
            {
                HizmetAdi = grup.Key,
                RandevuSayisi = grup.Count(),
                Ciro = grup.Where(randevu => randevu.Durum == RandevuDurumu.Tamamlandi).Sum(randevu => randevu.Ucret)
            })
            .OrderByDescending(satir => satir.RandevuSayisi)
            .ThenBy(satir => satir.HizmetAdi)
            .ToListAsync();
    }
}
