# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci numarası:** b241210074
- **Ad soyad:** İlhan Dalçek
- **Ders grubu:** 1. Öğretim A Grubu
- **GitHub:** https://github.com/ilhan-dalcek/veteriner-klinik

## Proje hakkında

Web Programlama dersi için ASP.NET Core MVC (.NET 10) ile geliştirilen bir veteriner kliniği randevu ve hasta takip sistemi.

Sistemde birden fazla klinik, bu kliniklerin hizmetleri ve veteriner hekimler tanımlanır. Hayvan sahipleri üye olup evcil hayvanlarını kaydeder, aşı geçmişlerini takip eder ve hekimlerin müsait saatlerine randevu alır. Hekimler randevuları onaylar ya da reddeder, tamamlanan randevular için muayene notu girer.

Uygulama bazı işlevlerini bir MCP (Model Context Protocol) sunucusu üzerinden yapay zeka asistanlarına da açar. Böylece bir hayvan sahibi asistanına "Pamuk'un bir sonraki aşısı ne zaman?" diye sorduğunda cevap doğrudan bu uygulamadan gelir.

## Roller

| Rol | Yapabildikleri |
|---|---|
| Ziyaretçi | Klinikleri, çalışma saatlerini, hizmetleri ve hekimleri görür. Üye olur. |
| Üye (hayvan sahibi) | Hayvanlarını ekler, düzenler, siler ve fotoğrafını yükler. Aşı kayıtlarını girer. Randevu alır, bekleyen randevusunu değiştirir ya da iptal eder. Muayene geçmişini görür. Favori hekimlerini kaydeder. MCP anahtarını oluşturur. |
| Veteriner | Kendi müsaitlik saatlerini girer. Kendi randevularını onaylar ya da reddeder, saati gelince tamamlar. Tamamlanan randevuya muayene notu ve aşı kaydı girer. |
| Admin | Klinikleri (çalışma saatleriyle), hizmetleri, hekimleri, hekimlerin müsaitlik saatlerini ve uzmanlık alanlarını yönetir. Bütün randevuları onaylar, reddeder ve siler. Hizmet raporunu görür. |

Bir üye, adres çubuğundaki numarayı değiştirerek başka bir üyenin hayvanını ya da randevusunu açamaz. Kayıt her zaman giriş yapan hesapla birlikte aranır ve bulunamazsa 404 döner. Hekim de yalnızca kendi randevularını görür.

## Temel varlıklar ve işlemler

| Varlık | Ekleme | Listeleme | Düzenleme | Silme | Kim |
|---|---|---|---|---|---|
| Klinik (çalışma saatleriyle) | Var | Var | Var | Var | Admin |
| Hizmet | Var | Var | Var | Var | Admin |
| Veteriner (giriş hesabıyla) | Var | Var | Var | Var | Admin |
| Uzmanlık alanı | Var | Var | Var | Var | Admin |
| Evcil hayvan | Var | Var | Var | Var | Üye, kendi hayvanları |
| Aşı kaydı | Var | Var | Var | Var | Üye, kendi girdiği kayıtlar. Hekim de ekler. |
| Randevu | Var | Var | Var | Var | Üye alır, değiştirir ve iptal eder. Admin siler. |

- Klinikler, hizmetler ve hekimler ziyaretçiye de listelenir.
- Randevu yalnızca "Bekliyor" durumundayken ve saati gelmeden değiştirilir. Üye randevuyu silmez, iptal eder. Kayıt "İptal edildi" olarak kalır.
- Hekimin müsaitlik saatlerini hekimin kendisi ve admin ekleyip siler. Muayene notunu hekim girer ve günceller, üye hayvan sayfasında görür.
- Başka kayıtlarda kullanılan bir kayıt silinemiyorsa nedeni silme onay sayfasında yazar. Örneğin randevusu olan bir hizmet silinmez.

## Kullanılan teknolojiler

- ASP.NET Core MVC (.NET 10), C#
- Entity Framework Core (Code First, migration), LINQ, SQL Server LocalDB
- ASP.NET Core Identity (roller, giriş çerezi, hesap kilitleme)
- ModelContextProtocol.AspNetCore (MCP sunucusu)
- Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery Validation

## Mimari

Uygulamaya üç yoldan ulaşılır: web sayfaları, REST API ve MCP sunucusu. Üçü de aynı servisleri kullanır, iş kuralları tek yerde yazılıdır. Örneğin randevu web formundan, API'den ya da MCP aracından alınsa da kurallar `RandevuServisi` içindeki aynı metotta denenir.

```mermaid
flowchart TD
    Tarayici["Tarayıcı<br>Razor sayfaları"] --> Sayfalar["Controllers"]
    RaporJs["rapor.js<br>fetch"] --> Api["Controllers/Api"]
    Istemci["MCP istemcisi<br>asistan ya da Inspector"] --> Denetim["McpAnahtarDenetimi"]
    Denetim --> Araclar["Mcp/McpAraclari"]
    Sayfalar --> Servisler["Servisler"]
    Api --> Servisler
    Araclar --> Servisler
    Servisler --> VeriTabani["Veri/VeriTabani<br>EF Core"]
    VeriTabani --> Sql[("SQL Server LocalDB")]
```

| Klasör | İçinde |
|---|---|
| `Controllers` | Sayfaların controller'ları. Yönetim paneli `Controllers/Yonetim`, REST API `Controllers/Api` altında. |
| `Mcp` | MCP araçları |
| `Servisler` | İş kuralları ve veritabanı işlemleri. Her servisin bir arayüzü var. |
| `Models` | Veritabanı tabloları |
| `ViewModels` | Formların modelleri ve doğrulama kuralları |
| `Dtos` | API'nin ve MCP araçlarının döndürdüğü nesneler |
| `Veri` | Veritabanı bağlamı, migration'lar ve başlangıç verisi |
| `AraKatmanlar` | `/mcp` isteklerinde anahtarı denetleyen ara katman |
| `Dogrulama` | Projeye özel doğrulama öznitelikleri |
| `TagHelpers`, `ViewComponents` | `<durum-rozeti>` ve hekimin onay bekleyen randevu sayısı |
| `Kimlik` | Rol adları ve Identity'nin Türkçe hata mesajları |
| `Yardimcilar` | Saat listesi, hafta günleri, Session ve yaş hesabı yardımcıları |

## Kurulum ve çalıştırma

1. .NET 10 SDK ve SQL Server LocalDB gerekir. İkisi de Visual Studio ile birlikte kurulabilir.
2. Depo klonlanır ve `VeterinerKlinik.slnx` Visual Studio'da açılır.
3. Uygulama `http` profiliyle çalıştırılır (`http://localhost:5174`). Komut satırından: `dotnet run --launch-profile http`
4. İlk açılışta veritabanı kendiliğinden oluşur. `Program.cs` bekleyen migration'ları uygular (`Database.MigrateAsync`), ardından roller ve admin hesabı eklenir.
5. Admin girişi: `b241210074@sakarya.edu.tr`, şifre `sau`

Bağlantı dizesi `appsettings.json` içindedir. LocalDB'ye Windows hesabıyla bağlanılır, dizede parola yoktur.

## Ekran görüntüleri

**Ana sayfa:** klinikler ve randevu adımları

![Ana sayfa](ekran-goruntuleri/ana-sayfa.jpg)

**Klinik sayfası:** çalışma saatleri, hizmetler ve hekim kartları

![Klinik sayfası](ekran-goruntuleri/klinik-detay.jpg)

**Üye, hayvan sayfası:** aşı kayıtları ve muayene geçmişi

![Hayvan sayfası](ekran-goruntuleri/hayvan-detay.jpg)

**Üye, randevu alma:** seçilen saat hekimin başka bir randevusuyla çakışınca sistem nedeniyle birlikte uyarır

![Randevu çakışma uyarısı](ekran-goruntuleri/randevu-cakisma.jpg)

**Üye, Randevularım:** randevular durumlarıyla, bekleyen randevu değiştirilebilir ya da iptal edilebilir

![Randevularım](ekran-goruntuleri/randevularim.jpg)

**Hekim, onay bekleyen randevular:** menüdeki sayı View Component ile gelir

![Hekimin onay bekleyen randevuları](ekran-goruntuleri/hekim-onay.jpg)

**Hekim, muayene notu:** tamamlanan randevu için

![Muayene notu](ekran-goruntuleri/muayene-notu.jpg)

**Admin, randevular:** bütün hekimlerin randevuları

![Yönetimde randevular](ekran-goruntuleri/yonetim-randevular.jpg)

**Admin, hizmet raporu:** tablo REST API'den doldurulur

![Hizmet raporu](ekran-goruntuleri/hizmet-raporu.jpg)

## Veritabanı modeli

Veritabanı EF Core Code First ile oluşturulur. Tablolar `Models` klasöründeki sınıflardan migration'larla üretilir. Kullanıcılar ASP.NET Core Identity'nin `AspNetUsers` tablosunda tutulur, bu tablo ad ve soyad alanlarıyla genişletildi (`Kullanici`).

```mermaid
erDiagram
    Klinik ||--o{ CalismaSaati : "çalışma saatleri"
    Klinik ||--o{ Hizmet : "sunar"
    Klinik ||--o{ Veteriner : "çalışır"
    Veteriner }o--o{ UzmanlikAlani : "uzmanlıkları"
    Veteriner }o--o{ Hizmet : "verdiği hizmetler"
    Veteriner ||--o{ MusaitlikSaati : "müsait saatleri"
    Kullanici ||--o| Veteriner : "giriş hesabı"
    Kullanici ||--o{ EvcilHayvan : "sahibi"
    EvcilHayvan ||--o{ AsiKaydi : "aşıları"
    EvcilHayvan ||--o{ Randevu : "randevuları"
    Veteriner ||--o{ Randevu : "randevuları"
    Hizmet ||--o{ Randevu : "randevuları"
    Randevu ||--o| Muayene : "muayene notu"

    Klinik {
        int Id PK
        string Ad
        string Adres
        string Telefon
    }
    CalismaSaati {
        int Id PK
        int KlinikId FK
        int Gun "haftanın günü"
        time AcilisSaati
        time KapanisSaati
    }
    Hizmet {
        int Id PK
        int KlinikId FK
        string Ad
        int SureDakika
        decimal Ucret
    }
    UzmanlikAlani {
        int Id PK
        string Ad
    }
    Veteriner {
        int Id PK
        int KlinikId FK
        string KullaniciId FK
        string Ad
        string Soyad
        string Telefon
    }
    MusaitlikSaati {
        int Id PK
        int VeterinerId FK
        int Gun "haftanın günü"
        time BaslangicSaati
        time BitisSaati
    }
    Kullanici {
        string Id PK
        string Email
        string Ad
        string Soyad
        string McpAnahtarOzeti "MCP anahtarının SHA-256 özeti"
    }
    EvcilHayvan {
        int Id PK
        string SahipId FK
        string Ad
        int Tur
        string Irk
        date DogumTarihi
        decimal Kilo
        string FotografAdi
    }
    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
        int Kaynak "Klinik ya da sahip beyanı"
    }
    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime BaslangicZamani
        int SureDakika
        decimal Ucret
        int Durum
        datetime OlusturmaZamani
    }
    Muayene {
        int Id PK
        int RandevuId FK
        string Sikayet
        string Tani
        string Tedavi
        datetime KayitZamani
    }
```

- Hekim ile uzmanlık alanı ve hekim ile hizmet arasındaki çoka çok ilişkiler `UzmanlikAlaniVeteriner` ve `HizmetVeteriner` ara tablolarında tutulur.
- Randevunun süresi ve ücreti, randevu alındığı andaki hizmet bilgisinden kopyalanır. Hizmetin ücreti sonradan değişse de eski randevular etkilenmez.
- Randevusu olan hayvan, hekim ve hizmet silinemez (`DeleteBehavior.Restrict`). Bir kliniğin çalışma saatleri ve bir hekimin müsaitlik saatleri, kliniği ya da hekimi silinince birlikte silinir.
- Bir kliniğin her gün için tek çalışma saati satırı, her randevunun da en fazla bir muayene notu olur (benzersiz indeks).
- Örnek veriler (iki klinik, çalışma saatleri, ödevdeki hizmet türleri ve uzmanlık alanları) `VeriTabani.OnModelCreating` içinde `HasData` ile yazılıdır ve `OrnekVeri` migration'ıyla gelir. Hesaplar şifre gerektirdiği için migration'a yazılmaz. Roller ve admin hesabı açılışta `BaslangicVerisi` ile eklenir.

## Randevu kuralları

Randevu alınırken ve değiştirilirken kurallar `RandevuServisi` içinde sırayla denenir. Tutmayan ilk kuralın nedeni kullanıcıya yazılır, hepsi tutarsa randevu "Bekliyor" durumunda kaydedilir:

1. Seçilen hekim bu hizmeti veriyor mu
2. Saat geçmişte mi
3. Hekim o gün çalışıyor mu
4. Randevu, hizmet süresiyle birlikte hekimin müsait aralıklarından birine baştan sona sığıyor mu. Sığmazsa hekimin o günkü aralıkları yazılır.
5. Hekimin o günkü başka bir randevusuyla çakışıyor mu. Çakışırsa o randevunun saatleri yazılır.
6. Hayvan giriş yapan üyenin mi

- Randevunun bitişi, başlangıç artı hizmet süresidir. İki randevu, her biri ötekinin bitişinden önce başlıyorsa çakışır. Uç uca gelen randevular çakışmaz.
- Bekliyor, Onaylandı ve Tamamlandı durumundaki randevular hekimin saatini doldurur. Reddedilen ve iptal edilen randevular saati boşaltır.
- Hekim yalnızca kendi randevularını, admin bütün randevuları onaylar ya da reddeder. Tamamlanan randevuya hekim muayene notu ve aşı kaydı girer.

```mermaid
stateDiagram-v2
    state "Bekliyor" as Bekliyor
    state "Onaylandı" as Onaylandi
    state "Reddedildi" as Reddedildi
    state "Tamamlandı" as Tamamlandi
    state "İptal edildi" as Iptal
    [*] --> Bekliyor: üye randevu alır
    Bekliyor --> Onaylandi: hekim ya da admin onaylar
    Bekliyor --> Reddedildi: hekim ya da admin reddeder
    Bekliyor --> Iptal: üye iptal eder
    Onaylandi --> Iptal: üye iptal eder
    Onaylandi --> Tamamlandi: hekim, saati gelince
```

## Doğrulama ve güvenlik

- Formlar hem tarayıcıda (jQuery Validation ve `wwwroot/js/dogrulama-tr.js`) hem sunucuda (`ModelState.IsValid`) denetlenir. Hata mesajları Türkçedir.
- Projeye özel kurallar `Dogrulama` klasöründedir. Doğum tarihi ve aşı tarihi bugünden sonra olamaz (`[GelecekTarihOlamaz]`). Fotoğraf yalnızca .jpg ya da .png olabilir ve en fazla 2 MB olur (`[IzinliResim]`). İkisi tarayıcıda da çalışır.
- İki alana birlikte bakan kurallar `IValidatableObject` ile yazılır. Örneğin kapanış saati açılıştan, sonraki doz tarihi aşının yapıldığı tarihten sonra olmalıdır.
- Sayfalar `[Authorize(Roles = ...)]` ile korunur. Hayvan, aşı ve randevu kayıtları giriş yapan hesapla birlikte aranır, başkasının kaydı 404 döner.
- Bütün POST formlarında sahte istek koruması vardır (`[ValidateAntiForgeryToken]`). Çıkış da POST formuyla yapılır.
- Hesap 5 hatalı girişten sonra 5 dakika kilitlenir.
- Hayvan fotoğrafları `wwwroot` dışında rastgele adla saklanır ve yalnızca hayvanın sahibine gönderilir.
- MCP anahtarının kendisi değil SHA-256 özeti saklanır. Anahtar yalnızca `/mcp` adresini açar.

## REST API

API controller'ları (`Controllers/Api`) HTML yerine JSON döndürür ve entity yerine DTO (`Dtos/`) kullanır. İş kuralları web sayfalarıyla aynı servislerdedir. Örneğin randevu kuralları web formu, API ve MCP için tek bir `RandevuServisi` metodunda yazılıdır. API, tarayıcının giriş çereziyle çalışır. Giriş yapılmamışsa 401, rol yetmiyorsa 403 döner, giriş sayfasına yönlendirmez.

| Metot | Adres | Ne yapar | Kim | Durum kodları |
|---|---|---|---|---|
| GET | `/api/raporlar/hizmetler?klinikId=1&baslangic=2026-12-01&bitis=2026-12-31` | Hizmete göre randevu sayısı ve ciro. Süzgeçlerin üçü de isteğe bağlıdır. LINQ: `Where`, `GroupBy`, `Count`, `Sum` | Admin | 200, 400, 401, 403, 404 |
| POST | `/api/randevular` | Gövdedeki JSON'dan "Bekliyor" durumunda randevu oluşturur | Üye | 201, 400, 401, 403, 404 |
| GET | `/api/randevular/{id}` | Üyenin kendi randevusu. 201 cevabındaki adres burayı gösterir | Üye | 200, 401, 403, 404 |

- Raporda reddedilen ve iptal edilen randevular sayılmaz. Ciro yalnızca tamamlanan randevuların ücretinden hesaplanır.
- Yönetim panelindeki **Hizmet raporu** sayfası rapor API'sini JavaScript `fetch` ile çağırır ve gelen satırları tabloya yazar (`wwwroot/js/rapor.js`).
- Randevu API'si yalnızca JSON gövde kabul eder, form olarak gönderilen istek 415 alır. Başka bir üyenin hayvanı ya da randevusu 404 döner.
- `baslangicZamani` yerel saattir: `2026-12-18T09:30`.

### Örnek istek ve cevaplar

Rapor, 1 numaralı klinik, aralık ayı:

```http
GET /api/raporlar/hizmetler?klinikId=1&baslangic=2026-12-01&bitis=2026-12-31

200 OK
[
  { "hizmetAdi": "Aşı uygulaması", "randevuSayisi": 2, "ciro": 450.00 },
  { "hizmetAdi": "Genel muayene", "randevuSayisi": 1, "ciro": 0.00 },
  { "hizmetAdi": "Kısırlaştırma", "randevuSayisi": 1, "ciro": 0.00 }
]
```

Bitiş tarihi başlangıçtan önce ya da klinik yok:

```http
GET /api/raporlar/hizmetler?baslangic=2026-12-31&bitis=2026-12-01

400 Bad Request
{ "hata": "Bitiş tarihi başlangıçtan önce olamaz." }

GET /api/raporlar/hizmetler?klinikId=999

404 Not Found
{ "hata": "Seçilen klinik bulunamadı." }
```

Randevu oluşturma:

```http
POST /api/randevular
Content-Type: application/json

{ "evcilHayvanId": 2, "veterinerId": 1, "hizmetId": 1, "baslangicZamani": "2026-12-18T09:30" }

201 Created
Location: /api/randevular/11
{ "id": 11, "durum": "Bekliyor", "baslangic": "2026-12-18T09:30:00", "sureDakika": 30, "ucret": 750.00, "hayvan": "Pamuk", "hekim": "Ayşe Kaya", "hizmet": "Genel muayene" }
```

Aynı hekime çakışan saat ya da hekimin müsait olmadığı saat:

```http
POST /api/randevular
Content-Type: application/json

{ "evcilHayvanId": 1, "veterinerId": 1, "hizmetId": 1, "baslangicZamani": "2026-12-18T09:45" }

400 Bad Request
{ "hata": "Bu saat, hekimin 09.30-10.00 arasındaki randevusuyla çakışıyor." }
```

## MCP sunucusu

Uygulama `/mcp` adresinde bir MCP (Model Context Protocol) sunucusu çalıştırır. Bunun için resmi `ModelContextProtocol.AspNetCore` paketi kullanılır. MCP destekleyen bir yapay zeka asistanı bu adrese bağlanır, araç listesini görür ve soruya göre bir aracı çağırır. Araçlar (`Mcp/McpAraclari.cs`) iş kuralı içermez. Web sayfaları ve REST API'nin kullandığı servisleri çağırır ve sonucu DTO olarak döndürür.

### Kişisel anahtar

1. Üye, hesap menüsündeki **MCP anahtarım** sayfasında anahtar oluşturur. Anahtar yalnızca bir kez gösterilir. Veritabanında anahtarın kendisi değil SHA-256 özeti tutulur. Yeni anahtar oluşturulunca eskisi geçersiz olur.
2. Asistan her isteği `Authorization: Bearer <anahtar>` başlığıyla gönderir.
3. `McpAnahtarDenetimi` ara katmanı (`AraKatmanlar/`) anahtarın özetini veritabanında arar. Bulursa istek o üye adına çalışır, bulamazsa 401 döner. Anahtar yalnızca `/mcp` adresini açar, sayfalar ve REST API anahtarla açılmaz.
4. Araçlar üyenin kimliğini bu istekten alır ve yalnızca onun hayvanlarına bakar. Başka bir üyenin hayvanı adıyla sorulsa da bulunamaz.

### Araçlar

| Araç | Parametreler | Ne yapar |
|---|---|---|
| `klinik_hizmetleri` | `klinikAdi` (isteğe bağlı) | Klinikleri, hizmetlerini (numara, süre, ücret) ve her hizmeti veren hekimleri numaralarıyla listeler. Asistan `hizmetId` ve `veterinerId` değerlerini buradan öğrenir. |
| `asi_takvimi` | `hayvanAdi` | Üyenin bu adlı hayvanının yapılan ve yaklaşan aşılarını döndürür. Aynı adda birden çok hayvan varsa hepsi türü ve doğum tarihiyle döner. |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `baslangic` | "Bekliyor" durumunda randevu oluşturur (veri yazan araç). Kurallar web formundaki ve REST API'deki aynı `RandevuServisi` metodunda denenir. Saat uygun değilse nedenini yazar. |

Kural tutmazsa araç hata sonucu döner ve mesajda nedeni yazar. Asistan bunu kullanıcıya iletir.

Örnek: `asi_takvimi`, `{ "hayvanAdi": "Pamuk" }`

```json
[
  {
    "hayvan": "Pamuk",
    "tur": "Kedi",
    "dogumTarihi": "2023-03-12",
    "yapilanAsilar": [
      { "asiAdi": "İç parazit", "yapildigiTarih": "2026-10-01", "sonrakiDozTarihi": null, "kaynak": "SahipBeyani" },
      { "asiAdi": "Kuduz", "yapildigiTarih": "2026-02-10", "sonrakiDozTarihi": "2027-02-10", "kaynak": "SahipBeyani" },
      { "asiAdi": "Karma aşı", "yapildigiTarih": "2025-12-20", "sonrakiDozTarihi": "2026-12-20", "kaynak": "Klinik" }
    ],
    "yaklasanAsilar": [
      { "asiAdi": "Karma aşı", "yapildigiTarih": "2025-12-20", "sonrakiDozTarihi": "2026-12-20", "kaynak": "Klinik" },
      { "asiAdi": "Kuduz", "yapildigiTarih": "2026-02-10", "sonrakiDozTarihi": "2027-02-10", "kaynak": "SahipBeyani" }
    ]
  }
]
```

Örnek: `randevu_olustur`, hekimin dolu saatine:

```text
{ "hayvanAdi": "Karabaş", "hizmetId": 2, "veterinerId": 1, "baslangic": "2026-12-15T10:00" }

Hata: Bu saat, hekimin 10.00-10.15 arasındaki randevusuyla çakışıyor.
```

### MCP Inspector ile deneme

1. Uygulama Visual Studio'da `http` profiliyle çalıştırılır (`http://localhost:5174`).
2. Üye girişi yapılır ve **MCP anahtarım** sayfasından anahtar alınır.
3. `npx @modelcontextprotocol/inspector` komutu Inspector'ı tarayıcıda açar.
4. **Add Servers** ile bağlantı türü **Streamable HTTP**, adres `http://localhost:5174/mcp` olan bir sunucu eklenir. Sunucunun **Settings** penceresinde başlık olarak `Authorization` ve değeri `Bearer <anahtar>` yazılır, ardından bağlanılır.
5. Araç listesinde üç araç görünür. Biri seçilip parametreleri yazılarak çalıştırılır.

![MCP Inspector'da asi_takvimi aracının çağrılması](ekran-goruntuleri/mcp-inspector.jpg)
