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

    // Her DbSet bir tablo, tablolar Veri/Migrations'taki migration'larla oluşur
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

    // Örnek veriler: iki klinik, çalışma saatleri, ödevdeki hizmet türleri ve uzmanlık alanları
    // HasData'daki satırlar migration'a yazılır, veritabanı ilk kurulurken eklenir
    // Id'leri burada elle verilir
    // Hekim ve üye hesabı şifre ister, onlar arayüzden eklenir
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity tablolarının ayarları temel sınıftadır, önce o çalışır
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Klinik>().HasData(
            new Klinik { Id = 1, Ad = "VetKlinik Serdivan", Adres = "Kemalpaşa Mah. Üniversite Cad. No: 24, Serdivan / Sakarya", Telefon = "0264 555 10 20" },
            new Klinik { Id = 2, Ad = "VetKlinik Adapazarı", Adres = "Tığcılar Mah. Atatürk Bulvarı No: 112, Adapazarı / Sakarya", Telefon = "0264 555 30 40" });

        // Serdivan hafta içi 09.00-18.00, cumartesi 10.00-14.00 açık
        // Adapazarı hafta içi 08.30-17.30, cumartesi 09.00-13.00 açık
        modelBuilder.Entity<CalismaSaati>().HasData(
            new CalismaSaati { Id = 1, KlinikId = 1, Gun = DayOfWeek.Monday, AcilisSaati = new TimeOnly(9, 0), KapanisSaati = new TimeOnly(18, 0) },
            new CalismaSaati { Id = 2, KlinikId = 1, Gun = DayOfWeek.Tuesday, AcilisSaati = new TimeOnly(9, 0), KapanisSaati = new TimeOnly(18, 0) },
            new CalismaSaati { Id = 3, KlinikId = 1, Gun = DayOfWeek.Wednesday, AcilisSaati = new TimeOnly(9, 0), KapanisSaati = new TimeOnly(18, 0) },
            new CalismaSaati { Id = 4, KlinikId = 1, Gun = DayOfWeek.Thursday, AcilisSaati = new TimeOnly(9, 0), KapanisSaati = new TimeOnly(18, 0) },
            new CalismaSaati { Id = 5, KlinikId = 1, Gun = DayOfWeek.Friday, AcilisSaati = new TimeOnly(9, 0), KapanisSaati = new TimeOnly(18, 0) },
            new CalismaSaati { Id = 6, KlinikId = 1, Gun = DayOfWeek.Saturday, AcilisSaati = new TimeOnly(10, 0), KapanisSaati = new TimeOnly(14, 0) },
            new CalismaSaati { Id = 7, KlinikId = 2, Gun = DayOfWeek.Monday, AcilisSaati = new TimeOnly(8, 30), KapanisSaati = new TimeOnly(17, 30) },
            new CalismaSaati { Id = 8, KlinikId = 2, Gun = DayOfWeek.Tuesday, AcilisSaati = new TimeOnly(8, 30), KapanisSaati = new TimeOnly(17, 30) },
            new CalismaSaati { Id = 9, KlinikId = 2, Gun = DayOfWeek.Wednesday, AcilisSaati = new TimeOnly(8, 30), KapanisSaati = new TimeOnly(17, 30) },
            new CalismaSaati { Id = 10, KlinikId = 2, Gun = DayOfWeek.Thursday, AcilisSaati = new TimeOnly(8, 30), KapanisSaati = new TimeOnly(17, 30) },
            new CalismaSaati { Id = 11, KlinikId = 2, Gun = DayOfWeek.Friday, AcilisSaati = new TimeOnly(8, 30), KapanisSaati = new TimeOnly(17, 30) },
            new CalismaSaati { Id = 12, KlinikId = 2, Gun = DayOfWeek.Saturday, AcilisSaati = new TimeOnly(9, 0), KapanisSaati = new TimeOnly(13, 0) });

        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, KlinikId = 1, Ad = "Genel muayene", SureDakika = 30, Ucret = 750 },
            new Hizmet { Id = 2, KlinikId = 1, Ad = "Aşı uygulaması", SureDakika = 15, Ucret = 450 },
            new Hizmet { Id = 3, KlinikId = 1, Ad = "Kısırlaştırma", SureDakika = 120, Ucret = 6500 },
            new Hizmet { Id = 4, KlinikId = 1, Ad = "Diş temizliği", SureDakika = 60, Ucret = 2400 },
            new Hizmet { Id = 5, KlinikId = 1, Ad = "Tıraş ve bakım", SureDakika = 60, Ucret = 1200 },
            new Hizmet { Id = 6, KlinikId = 2, Ad = "Genel muayene", SureDakika = 30, Ucret = 700 },
            new Hizmet { Id = 7, KlinikId = 2, Ad = "Aşı uygulaması", SureDakika = 15, Ucret = 400 },
            new Hizmet { Id = 8, KlinikId = 2, Ad = "Kısırlaştırma", SureDakika = 90, Ucret = 6000 },
            new Hizmet { Id = 9, KlinikId = 2, Ad = "Diş temizliği", SureDakika = 45, Ucret = 2200 },
            new Hizmet { Id = 10, KlinikId = 2, Ad = "Tıraş ve bakım", SureDakika = 45, Ucret = 1000 });

        modelBuilder.Entity<UzmanlikAlani>().HasData(
            new UzmanlikAlani { Id = 1, Ad = "Küçük hayvan" },
            new UzmanlikAlani { Id = 2, Ad = "Egzotik hayvan" },
            new UzmanlikAlani { Id = 3, Ad = "Cerrahi" },
            new UzmanlikAlani { Id = 4, Ad = "Dermatoloji" });
    }
}
