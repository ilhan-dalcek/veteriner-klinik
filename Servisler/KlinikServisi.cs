using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Veri;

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
}
