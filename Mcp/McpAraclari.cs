using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VeterinerKlinik.Dtos;
using VeterinerKlinik.Models;
using VeterinerKlinik.Servisler;

namespace VeterinerKlinik.Mcp;

// Yapay zeka asistanının /mcp adresinden çağırdığı üç araç
// Araçlar web sayfaları ve REST API ile aynı servisleri çağırır, sonucu DTO'ya çevirir
[McpServerToolType]
public class McpAraclari
{
    private readonly IKlinikServisi _klinikServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly IRandevuServisi _randevuServisi;

    public McpAraclari(IKlinikServisi klinikServisi, IEvcilHayvanServisi hayvanServisi, IRandevuServisi randevuServisi)
    {
        _klinikServisi = klinikServisi;
        _hayvanServisi = hayvanServisi;
        _randevuServisi = randevuServisi;
    }

    // ReadOnly = true: asistana bu aracın hiçbir veriyi değiştirmediğini bildirir
    [McpServerTool(Name = "klinik_hizmetleri", ReadOnly = true)]
    [Description("Klinikleri, hizmetlerini (numara, süre, ücret) ve her hizmeti veren hekimleri numaralarıyla listeler. randevu_olustur için gereken hizmetId ve veterinerId buradan öğrenilir.")]
    public async Task<List<KlinikDto>> KlinikHizmetleri(
        // Varsayılan boş metin, çünkü null olabilen tür bazı istemcilerde sorun çıkarır
        [Description("Klinik adının bir parçası, ör. Serdivan. Boş bırakılırsa bütün klinikler gelir.")] string klinikAdi = "")
    {
        var klinikler = await _klinikServisi.HizmetleriyleListeleAsync(klinikAdi);

        return klinikler.Select(klinik => new KlinikDto
        {
            Id = klinik.Id,
            Ad = klinik.Ad,
            Adres = klinik.Adres,
            Hizmetler = klinik.Hizmetler.Select(hizmet => new HizmetDto
            {
                Id = hizmet.Id,
                Ad = hizmet.Ad,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Hekimler = hizmet.Veterinerler
                    .Select(hekim => new HekimDto { Id = hekim.Id, AdSoyad = $"{hekim.Ad} {hekim.Soyad}" })
                    .ToList()
            }).ToList()
        }).ToList();
    }

    [McpServerTool(Name = "asi_takvimi", ReadOnly = true)]
    [Description("Anahtarın sahibi olan üyenin bu adlı hayvanının yapılan ve yaklaşan aşılarını döndürür. Aynı adda birden çok hayvan varsa hepsi, türü ve doğum tarihiyle döner.")]
    public async Task<List<AsiTakvimiDto>> AsiTakvimi(
        ClaimsPrincipal? kullanici,
        [Description("Hayvanın adı, ör. Pamuk")] string hayvanAdi)
    {
        var hayvanlar = await _hayvanServisi.AdlaHayvanlariGetirAsync(hayvanAdi, UyeId(kullanici));
        if (hayvanlar.Count == 0)
        {
            throw new McpException($"\"{hayvanAdi.Trim()}\" adında kayıtlı bir hayvanınız yok.");
        }

        var bugun = DateOnly.FromDateTime(DateTime.Today);
        return hayvanlar.Select(hayvan => new AsiTakvimiDto
        {
            Hayvan = hayvan.Ad,
            Tur = hayvan.Tur.ToString(),
            DogumTarihi = hayvan.DogumTarihi,
            YapilanAsilar = hayvan.AsiKayitlari.Select(asi => AsiDto.Olustur(asi)).ToList(),
            YaklasanAsilar = hayvan.AsiKayitlari
                .Where(asi => asi.SonrakiDozTarihi >= bugun)
                .OrderBy(asi => asi.SonrakiDozTarihi)
                .Select(asi => AsiDto.Olustur(asi))
                .ToList()
        }).ToList();
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Üyenin hayvanı için Bekliyor durumunda randevu oluşturur. Saat uygun değilse nedenini söyler: hekimin o günkü müsait aralıkları ya da çakışan randevunun saatleri.")]
    public async Task<RandevuDto> RandevuOlustur(
        ClaimsPrincipal? kullanici,
        [Description("Hayvanın adı, ör. Pamuk")] string hayvanAdi,
        [Description("Hizmetin numarası (klinik_hizmetleri'nden)")] int hizmetId,
        [Description("Hekimin numarası (klinik_hizmetleri'nden)")] int veterinerId,
        [Description("Randevunun başlangıcı, yerel saatle: 2026-12-14T10:30")] DateTime baslangic)
    {
        var uyeId = UyeId(kullanici);

        var hayvanlar = await _hayvanServisi.AdlaHayvanlariGetirAsync(hayvanAdi, uyeId);
        if (hayvanlar.Count == 0)
        {
            throw new McpException($"\"{hayvanAdi.Trim()}\" adında kayıtlı bir hayvanınız yok.");
        }
        // Hangi hayvan için olduğu bilinemezse randevu açılmaz
        if (hayvanlar.Count > 1)
        {
            var liste = string.Join("; ", hayvanlar.Select(hayvan => $"{hayvan.Tur}, doğum {hayvan.DogumTarihi:dd.MM.yyyy}"));
            throw new McpException($"Bu adda {hayvanlar.Count} hayvanınız var ({liste}). Randevuyu web sitesinden alın.");
        }

        // Asistan saati UTC gönderirse (sonunda Z) yerel saate çevrilir
        // Uygulama her yerde yerel saat kullanır
        if (baslangic.Kind == DateTimeKind.Utc)
        {
            baslangic = baslangic.ToLocalTime();
        }

        // Kurallar form ve API ile aynı metotta denenir, hatanın nedeni asistana döner
        var randevu = new Randevu
        {
            EvcilHayvanId = hayvanlar[0].Id,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            BaslangicZamani = baslangic
        };
        var hata = await _randevuServisi.RandevuOlusturAsync(randevu, uyeId);
        if (hata != null)
        {
            throw new McpException(hata);
        }

        var kayit = await _randevuServisi.UyeninRandevusunuGetirAsync(randevu.Id, uyeId);
        if (kayit == null)
        {
            throw new McpException("Randevu bulunamadı.");
        }
        return RandevuDto.Olustur(kayit);
    }

    // McpAnahtarDenetimi isteğe anahtarın sahibi olan üyenin Id'sini koyar
    private static string UyeId(ClaimsPrincipal? kullanici)
    {
        var id = kullanici?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == null)
        {
            throw new McpException("Geçerli bir MCP anahtarı gerekli.");
        }
        return id;
    }
}
