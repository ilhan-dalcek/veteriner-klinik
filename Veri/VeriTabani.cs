using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Veri;

// Uygulamanın veritabanı bağlamı
// IdentityDbContext'ten türediği için kullanıcı ve rol tabloları da buradan gelir
public class VeriTabani : IdentityDbContext<Kullanici>
{
    // Bağlantı ayarı Program.cs'teki AddDbContext'ten gelir
    public VeriTabani(DbContextOptions<VeriTabani> secenekler) : base(secenekler)
    {
    }

    // Her DbSet bir tablo; tablolar Veri/Migrations içindeki migration'larla oluşturulur
    public DbSet<Klinik> Klinikler { get; set; } = null!;
    public DbSet<CalismaSaati> CalismaSaatleri { get; set; } = null!;
    public DbSet<Hizmet> Hizmetler { get; set; } = null!;
    public DbSet<UzmanlikAlani> UzmanlikAlanlari { get; set; } = null!;
    public DbSet<Veteriner> Veterinerler { get; set; } = null!;
    public DbSet<MusaitlikSaati> MusaitlikSaatleri { get; set; } = null!;
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; } = null!;
    public DbSet<AsiKaydi> AsiKayitlari { get; set; } = null!;
    public DbSet<Randevu> Randevular { get; set; } = null!;
    public DbSet<Muayene> Muayeneler { get; set; } = null!;
}
