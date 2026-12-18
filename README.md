# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci numarası:** B241210074
- **Ad soyad:** İlhan Dalçek
- **Ders grubu:** 1. Öğretim A Grubu
- **GitHub:** https://github.com/ilhan-dalcek/veteriner-klinik

## 1. Proje tanıtımı

Web Programlama dersi için ASP.NET Core MVC (.NET 10) ile yaptığım dönem projesi. Uygulama, veteriner kliniklerinin randevu ve hasta kayıtlarını tek yerden yönetmek için yazıldı. Sistemde birden fazla klinik tanımlanabiliyor.

Her kliniğin haftalık çalışma saatleri ve verdiği hizmetler (örneğin genel muayene, aşı uygulaması, kısırlaştırma, diş temizliği, tıraş ve bakım) süresi ve ücretiyle kayıtlı. Hekimler bir kliniğe bağlı çalışıyor. Her hekimin uzmanlık alanları, verebildiği hizmetler ve müsait olduğu saatler ayrı ayrı giriliyor.

Hayvan sahipleri üye olup hayvanlarını kaydediyor, aşı geçmişlerini tutuyor ve hekimin müsait olduğu bir saate randevu alıyor. Randevu önce "Bekliyor" durumunda oluşuyor, hekim ya da admin onaylayınca kesinleşiyor. Randevu tamamlanınca hekim muayene notunu yazıyor, hayvan sahibi bu notu hayvanın sayfasında görüyor.

Uygulamada bir de MCP (Model Context Protocol) sunucusu var. Üye kendi MCP anahtarını bir yapay zeka asistanına tanıtırsa, asistan "Pamuk'un bir sonraki aşısı ne zaman?" sorusunun cevabını bu uygulamadan alıyor. Aynı yoldan randevu da oluşturabiliyor.

### Roller

| Rol | Neler yapabilir |
|---|---|
| Ziyaretçi | Klinikleri, çalışma saatlerini, hizmetleri ve hekimleri görür. Üye olur. |
| Üye (hayvan sahibi) | Hayvanlarını ekler, düzenler, siler ve fotoğraf yükler. Aşı kayıtlarını girer. Randevu alır, bekleyen randevusunu değiştirir, bekleyen ya da onaylanmış randevusunu iptal eder. Muayene geçmişini görür. Favori hekimlerini oturum boyunca (Session) tutar. MCP anahtarı oluşturur. |
| Veteriner | Kendi müsaitlik saatlerini girer. Kendi randevularını onaylar ya da reddeder, saati gelince tamamlar. Tamamlanan randevuya muayene notu girer, notu sonradan güncelleyebilir ve aşı kaydı ekler. |
| Admin | Klinikleri çalışma saatleriyle birlikte, hizmetleri, hekimleri, hekimlerin müsaitlik saatlerini ve uzmanlık alanlarını yönetir. Bütün randevuları onaylar, reddeder ve siler. Hizmet raporunu görür. |

Bir üye adres çubuğundaki numarayı değiştirerek başka bir üyenin hayvanını ya da randevusunu açamaz. Kayıt her zaman giriş yapan hesapla birlikte aranır, bulunamazsa 404 döner. Hekim de yalnızca kendi randevularını görür.

### Bir randevu nasıl ilerler

1. Hayvan sahibi üye olur ve hayvanını ekler: türü, ırkı, doğum tarihi, kilosu ve isteğe bağlı olarak fotoğrafı.
2. Randevu al sayfasında hizmeti seçer. Sayfa yalnızca bu hizmeti veren hekimleri getirir. Sonra hekim, tarih, saat ve hayvan seçilir.
3. Saat uygun değilse randevu kaydedilmez ve nedeni yazılır. Uygunsa randevu "Bekliyor" durumunda kaydedilir ve hekimin menüsünde onay bekleyen randevu sayısı artar.
4. Hekim ya da admin randevuyu onaylar veya reddeder.
5. Randevu saati gelince hekim randevuyu tamamlar, muayene notunu ve yapılan aşıyı girer. Hayvan sahibi bunları hayvanın sayfasında görür.

Randevu formunu JavaScript kullanmadan, iki adımlı normal bir form olarak yaptım. Hizmet seçilip Değiştir düğmesine basılınca sayfa yeniden yüklenir ve hekimler o hizmete göre listelenir.

### Kayıtlar ve işlemler

| Kayıt | Kim ekler, düzenler, siler | Notlar |
|---|---|---|
| Klinik | Admin | Çalışma saatleriyle birlikte kaydedilir. Hizmeti ya da hekimi olan klinik silinmez. |
| Hizmet | Admin | Süresi ve ücretiyle birlikte. Randevusu olan hizmet silinmez. |
| Veteriner | Admin | Giriş hesabıyla birlikte oluşturulur, silinince hesabı da silinir. Randevusu olan hekim silinmez. |
| Uzmanlık alanı | Admin | Hekim formunda en az bir uzmanlık seçilmesi gerekir. |
| Evcil hayvan | Üye, yalnızca kendi hayvanları | Randevusu olan hayvan silinmez. Hayvan silinince fotoğrafı da silinir. |
| Aşı kaydı | Üye kendi girdiği kayıtları yönetir, hekim muayenede aşı ekler | Kaynağı "Sahip beyanı" ya da "Klinik" olarak görünür. |
| Randevu | Üye alır, değiştirir ve iptal eder. Admin siler. | Üye yalnızca bekleyen ve saati gelmemiş randevuyu değiştirebilir. İptal edilen randevu silinmez, "İptal edildi" olarak kalır. Muayene notu olan randevu silinmez. |

Klinikler, hizmetler ve hekimler ziyaretçiye de listelenir. Hekimin müsaitlik saatlerini hekimin kendisi de admin de ekleyip silebilir. Silinemeyen bir kaydın nedeni silme onay sayfasında yazar.

### Randevu kuralları

Randevu alınırken ve değiştirilirken kurallar `RandevuServisi` içinde sırayla denenir. Tutmayan ilk kuralın nedeni kullanıcıya yazılır, hepsi tutarsa randevu "Bekliyor" durumunda kaydedilir:

1. Seçilen hekim bu hizmeti veriyor mu
2. Saat geçmişte mi
3. Hekim o gün çalışıyor mu
4. Randevu, hizmet süresiyle birlikte hekimin müsait aralıklarından birine baştan sona sığıyor mu. Sığmazsa hekimin o günkü aralıkları yazılır.
5. Hekimin o günkü başka bir randevusuyla çakışıyor mu. Çakışırsa o randevunun saatleri yazılır.
6. Hayvan giriş yapan üyenin mi

- Randevunun bitişi, başlangıç artı hizmet süresidir. İki randevu, her biri ötekinin bitişinden önce başlıyorsa çakışır. Uç uca gelen randevular çakışmaz.
- Bekliyor, Onaylandı ve Tamamlandı durumundaki randevular hekimin saatini doldurur. Reddedilen ve iptal edilen randevular saati boşaltır.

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

### Doğrulama ve güvenlik

- Formlar hem tarayıcıda (jQuery Validation ve `wwwroot/js/dogrulama-tr.js`) hem sunucuda (`ModelState.IsValid`) denetlenir. Hata mesajları Türkçedir. Ondalık sayılar Türkçe biçimde yazılır, örneğin `4,2` kg ya da `1.250,50` TL.
- Projeye özel kurallar `Dogrulama` klasöründedir. Doğum tarihi ve aşı tarihi bugünden sonra olamaz (`[GelecekTarihOlamaz]`). Fotoğraf yalnızca .jpg ya da .png olabilir ve en fazla 2 MB olur (`[IzinliResim]`). İkisi tarayıcıda da çalışır.
- İki alana birlikte bakan kurallar `IValidatableObject` ile yazıldı. Örneğin kapanış saati açılıştan, sonraki doz tarihi aşının yapıldığı tarihten sonra olmalıdır.
- Sayfalar `[Authorize(Roles = ...)]` ile korunur. Hayvan, aşı ve randevu kayıtları giriş yapan hesapla birlikte aranır, başkasının kaydı 404 döner.
- Bütün POST formlarında sahte istek koruması vardır (`[ValidateAntiForgeryToken]`). Çıkış da POST formuyla yapılır.
- Giriş çerezi HttpOnly ve SameSite=Lax olarak gönderilir. Girişten sonra yalnızca sitenin kendi adreslerine dönülür.
- Hesap 5 hatalı girişten sonra 5 dakika kilitlenir.
- Hayvan fotoğrafları `wwwroot` dışında, `Yuklemeler` klasöründe rastgele adla saklanır ve yalnızca hayvanın sahibine gönderilir. Bu klasör depoya eklenmez.
- MCP anahtarının kendisi değil SHA-256 özeti saklanır. Anahtar yalnızca `/mcp` adresini açar.

### Kullanılan teknolojiler

- ASP.NET Core MVC, .NET 10, C#
- Entity Framework Core 10.0.16 (Code First, migration), LINQ
- SQL Server LocalDB
- ASP.NET Core Identity (roller, giriş çerezi, hesap kilitleme)
- ModelContextProtocol.AspNetCore 2.4.1 (MCP sunucusu)
- Bootstrap 5.3.3 ve Bootstrap Icons 1.13.2. Sitenin renk teması (patlıcan moru ve bal sarısı, açık ve koyu) Bootstrap değişkenleriyle `wwwroot/css/site.css` içinde yazıldı.
- HTML5, CSS3, JavaScript, jQuery 3.7.1 ve jQuery Validation 1.21.0

Derste işlenen konulardan Session (favori hekimler), Cookie (tema seçimi), View Component (hekimin onay bekleyen randevu sayısı), Tag Helper (`<durum-rozeti>`) ve middleware (istek günlüğü, MCP anahtar denetimi) de projede kullanıldı.

### Mimari ve klasörler

Uygulamaya üç yoldan ulaşılır: web sayfaları, REST API ve MCP sunucusu. Üçü de aynı servisleri kullandığı için iş kuralları tek yerde duruyor. Örneğin randevu web formundan, API'den ya da MCP aracından alınsa da kurallar `RandevuServisi` içindeki aynı metotta denenir. Controller'lar veritabanına doğrudan erişmez, her işi bir servis üzerinden yapar.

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
| `Dtos` | API'nin ve MCP araçlarının aldığı ve döndürdüğü nesneler |
| `Veri` | Veritabanı bağlamı, migration'lar ve başlangıç verisi |
| `AraKatmanlar` | İstek günlüğü (`IstekGunlugu`) ve `/mcp` isteklerinde anahtarı denetleyen ara katman (`McpAnahtarDenetimi`) |
| `Dogrulama` | Projeye özel doğrulama öznitelikleri |
| `TagHelpers`, `ViewComponents` | `<durum-rozeti>` ve hekimin onay bekleyen randevu sayısı |
| `Kimlik` | Rol adları, Identity'nin Türkçe hata mesajları ve girişte kullanıcının ad soyadını oturuma ekleyen sınıf (`KullaniciTalepFabrikasi`) |
| `Yardimcilar` | Saat listesi, hafta günleri, Session ve yaş hesabı yardımcıları |

### Kurulum ve çalıştırma

1. .NET 10 SDK ve SQL Server LocalDB gerekir. İkisi de Visual Studio ile birlikte kurulabilir.
2. Depo klonlanır ve `VeterinerKlinik.slnx` Visual Studio'da açılır.
3. Uygulama `http` profiliyle çalıştırılır (`http://localhost:5174`). Komut satırından: `dotnet run --launch-profile http`
4. İlk açılışta veritabanı kendiliğinden oluşur. `Program.cs` bekleyen migration'ları uygular (`Database.MigrateAsync`), ardından roller ve admin hesabı eklenir.
5. Admin girişi: `b241210074@sakarya.edu.tr`, şifre `sau`

Bağlantı dizesi `appsettings.json` içindedir. LocalDB'ye Windows hesabıyla bağlanılır, dizede parola yoktur.

Uygulama `https` profiliyle de çalışır (`https://localhost:7081`). Bu durumda MCP istemcisine `https://localhost:7081/mcp` adresi verilmelidir. http adresine gelen istek https'e yönlendirilir ve istemci yönlendirmeden sonra `Authorization` başlığını göndermez.

### İlk kullanım

İlk açılışta veritabanında örnek klinikler, çalışma saatleri, hizmetler ve uzmanlık alanları hazır gelir. Hekim ve üye hesabı gelmez. Sistemi baştan denemek için:

1. Admin olarak girin. Yönetim > Hekimler sayfasında Hekim ekle ile bir hekim oluşturun. Hekimin giriş e-postası ve şifresi bu formda belirlenir.
2. Aynı listede hekimin Müsaitlik düğmesinden haftalık müsait saatlerini girin. Hekim bunu kendi panelinden de yapabilir.
3. Çıkış yapın, Üye ol sayfasından bir hayvan sahibi hesabı açın ve Hayvanlarım sayfasından bir hayvan ekleyin.
4. Randevu al sayfasından müsait bir saate randevu alın.
5. Hekim hesabıyla girip Randevularım sayfasından randevuyu onaylayın. Randevu saati geldikten sonra Tamamla, ardından Muayene notu ve Aşı ekle düğmeleri kullanılır.

## 2. Veritabanı modeli

Veritabanı EF Core Code First ile oluşturulur. Tablolar `Models` klasöründeki sınıflardan migration'larla üretilir. Kullanıcılar ASP.NET Core Identity'nin `AspNetUsers` tablosunda tutulur. Bu tablo ad, soyad ve MCP anahtar özeti alanlarıyla genişletildi (`Kullanici`).

Kısaca: bir klinikte çalışma saatleri, hizmetler ve hekimler bulunur. Üyelerin hayvanları, hayvanların da aşı kayıtları ve randevuları vardır. Randevu bir hayvanı, bir hekimi ve bir hizmeti birbirine bağlar, tamamlanınca en fazla bir muayene notu alır.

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
- Örnek veriler (klinikler, çalışma saatleri, hizmetler ve uzmanlık alanları) `VeriTabani.OnModelCreating` içinde `HasData` ile yazılıdır ve migration'la gelir. Hesaplar şifre gerektirdiği için migration'a yazılmaz. Roller ve admin hesabı açılışta `BaslangicVerisi` ile eklenir.

## 3. Ekran görüntüleri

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

MCP istemcisinden çağrı görüntüsü 5. bölümün sonunda.

## 4. REST API

API controller'ları (`Controllers/Api`) HTML yerine JSON döndürür ve entity yerine DTO (`Dtos/`) kullanır. Cevaplarda yalnızca gereken alanlar bulunur, ilişkili tablolar JSON'a girmez. Kuralları web sayfalarıyla aynı servisler uygular. Örneğin randevu kuralları web formu, API ve MCP için tek bir `RandevuServisi` metodunda yazılıdır. API, tarayıcının giriş çereziyle çalışır. Giriş yapılmamışsa 401, rol yetmiyorsa 403 döner, giriş sayfasına yönlendirmez.

| Metot | Adres | Ne yapar | Kim | Durum kodları |
|---|---|---|---|---|
| GET | `/api/raporlar/hizmetler?klinikId=1&baslangic=2026-12-01&bitis=2026-12-31` | Hizmete göre randevu sayısı ve ciro. Süzgeçlerin üçü de isteğe bağlıdır. LINQ: `Where`, `GroupBy`, `Count`, `Sum` | Admin | 200, 400, 401, 403, 404 |
| POST | `/api/randevular` | Gövdedeki JSON'dan "Bekliyor" durumunda randevu oluşturur | Üye | 201, 400, 401, 403, 404, 415 |
| GET | `/api/randevular/{id}` | Üyenin kendi randevusu. 201 cevabındaki adres burayı gösterir | Üye | 200, 401, 403, 404 |

- Raporda reddedilen ve iptal edilen randevular sayılmaz. Ciro yalnızca tamamlanan randevuların ücretinden hesaplanır.
- Yönetim panelindeki Hizmet raporu sayfası rapor API'sini JavaScript `fetch` ile çağırır ve gelen satırları tabloya yazar (`wwwroot/js/rapor.js`).
- Randevu API'si yalnızca JSON gövde kabul eder. Form ya da düz metin olarak gönderilen istek 415 alır. Bu, çerezle çalışan API'ye başka bir sitenin form göndermesini de engeller.
- Başka bir üyenin hayvanı ya da randevusu 404 döner.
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
Location: http://localhost:5174/api/randevular/11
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

## 5. MCP sunucusu

Uygulama `/mcp` adresinde bir MCP (Model Context Protocol) sunucusu çalıştırır. Bunun için resmi `ModelContextProtocol.AspNetCore` paketini kullandım. MCP destekleyen bir yapay zeka asistanı bu adrese bağlanır, araç listesini görür ve soruya göre bir aracı çağırır. Araçlar (`Mcp/McpAraclari.cs`) iş kuralı içermez. Web sayfalarının ve REST API'nin kullandığı servisleri çağırır, sonucu DTO olarak döndürür.

### Kişisel anahtar

1. Üye, hesap menüsündeki MCP anahtarım sayfasında anahtar oluşturur. Anahtar yalnızca bir kez gösterilir. Veritabanında anahtarın kendisi değil SHA-256 özeti tutulur. Yeni anahtar oluşturulunca eskisi geçersiz olur.
2. Asistan her isteği `Authorization: Bearer <anahtar>` başlığıyla gönderir.
3. `McpAnahtarDenetimi` ara katmanı (`AraKatmanlar/`) anahtarın özetini veritabanında arar. Bulursa istek o üye adına çalışır, bulamazsa 401 döner. Anahtar yalnızca `/mcp` adresini açar, sayfalar ve REST API anahtarla açılmaz.
4. Araçlar üyenin kimliğini bu istekten alır ve yalnızca onun hayvanlarına bakar. Başka bir üyenin hayvanı adıyla sorulsa da bulunamaz.

### Araçlar

| Araç | Parametreler | Ne yapar |
|---|---|---|
| `klinik_hizmetleri` | `klinikAdi` (isteğe bağlı) | Klinikleri, hizmetlerini (numara, süre, ücret) ve her hizmeti veren hekimleri numaralarıyla listeler. Asistan `hizmetId` ve `veterinerId` değerlerini buradan öğrenir. Yalnızca okur. |
| `asi_takvimi` | `hayvanAdi` | Üyenin bu adlı hayvanının yapılan ve yaklaşan aşılarını döndürür. Aynı adda birden çok hayvan varsa hepsi türü ve doğum tarihiyle döner. Yalnızca okur. |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `baslangic` | "Bekliyor" durumunda randevu oluşturur. Veri yazan araç budur. Kurallar web formundaki ve REST API'deki aynı `RandevuServisi` metodunda denenir. Saat uygun değilse nedenini yazar. |

Yalnızca okuyan iki araç `ReadOnly = true` ile işaretli. Asistan araç listesinde bunu `readOnlyHint` olarak görür ve bu araçların veri değiştirmediğini bilir.

Kural tutmazsa araç hata sonucu döner (`isError: true`) ve mesajda nedeni yazar. Asistan bunu kullanıcıya iletir.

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

isError: true
An error occurred invoking 'randevu_olustur': Bu saat, hekimin 10.00-10.15 arasındaki randevusuyla çakışıyor.
```

Baştaki İngilizce kısım MCP paketinden geliyor, nedeni anlatan cümle uygulamanın kendi mesajı.

### MCP Inspector ile deneme

1. Uygulama Visual Studio'da `http` profiliyle çalıştırılır (`http://localhost:5174`).
2. Üye girişi yapılır ve MCP anahtarım sayfasından anahtar alınır.
3. `npx @modelcontextprotocol/inspector` komutu Inspector'ı tarayıcıda açar.
4. Add Servers ile bağlantı türü Streamable HTTP, adres `http://localhost:5174/mcp` olan bir sunucu eklenir. Sunucunun Settings penceresinde başlık olarak `Authorization` ve değeri `Bearer <anahtar>` yazılır, ardından bağlanılır.
5. Araç listesinde üç araç görünür. Biri seçilip parametreleri yazılarak çalıştırılır.

![MCP Inspector'da asi_takvimi aracının çağrılması](ekran-goruntuleri/mcp-inspector.jpg)
