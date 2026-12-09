# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci numarası:** b241210074
- **Ad soyad:** İlhan Dalçek
- **Ders grubu:** 1. Öğretim A Grubu
- **GitHub:** https://github.com/ilhan-dalcek/veteriner-klinik

## Proje hakkında

Web Programlama dersi için ASP.NET Core MVC (.NET 10) ile geliştirilen bir veteriner kliniği randevu ve hasta takip sistemi.

Sistemde birden fazla klinik, bu kliniklerin hizmetleri ve veteriner hekimler tanımlanır. Hayvan sahipleri üye olup evcil hayvanlarını kaydeder, aşı geçmişlerini takip eder ve hekimlerin müsait saatlerine randevu alır. Hekimler randevuları onaylar ya da reddeder, tamamlanan randevular için muayene notu girer.

Uygulama bazı işlevlerini bir MCP (Model Context Protocol) sunucusu üzerinden yapay zekâ asistanlarına da açar. Böylece bir hayvan sahibi asistanına "Pamuk'un bir sonraki aşısı ne zaman?" diye sorduğunda cevap doğrudan bu uygulamadan gelir.

## Veritabanı modeli

Veritabanı EF Core Code First ile oluşturulur; tablolar `Models` klasöründeki sınıflardan migration'larla üretilir. Kullanıcılar ASP.NET Core Identity'nin `AspNetUsers` tablosunda tutulur; bu tablo ad ve soyad alanlarıyla genişletildi (`Kullanici`).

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
- Randevunun süresi ve ücreti, randevu alındığı andaki hizmet bilgisinden kopyalanır; hizmetin ücreti sonradan değişse de eski randevular etkilenmez.
- Randevusu olan hayvan, hekim ve hizmet silinemez (`DeleteBehavior.Restrict`). Bir kliniğin çalışma saatleri ve bir hekimin müsaitlik saatleri, kliniği ya da hekimi silinince birlikte silinir.
- Bir kliniğin her gün için tek çalışma saati satırı, her randevunun da en fazla bir muayene notu olur (benzersiz indeks).

## REST API

API controller'ları (`Controllers/Api`) HTML yerine JSON döndürür ve entity yerine DTO (`Dtos/`) kullanır. İş kuralları web sayfalarıyla aynı servislerdedir; örneğin randevu kuralları web formu ve API için tek bir `RandevuServisi` metodunda yazılıdır. API, tarayıcının giriş çereziyle çalışır: giriş yapılmamışsa 401, rol yetmiyorsa 403 döner, giriş sayfasına yönlendirmez.

| Metot | Adres | Ne yapar | Kim | Durum kodları |
|---|---|---|---|---|
| GET | `/api/raporlar/hizmetler?klinikId=1&baslangic=2026-12-01&bitis=2026-12-31` | Hizmete göre randevu sayısı ve ciro. Süzgeçlerin üçü de isteğe bağlıdır. LINQ: `Where`, `GroupBy`, `Count`, `Sum` | Admin | 200, 400, 401, 403, 404 |
| POST | `/api/randevular` | Gövdedeki JSON'dan "Bekliyor" durumunda randevu oluşturur | Üye | 201, 400, 401, 403, 404 |
| GET | `/api/randevular/{id}` | Üyenin kendi randevusu; 201 cevabındaki adres burayı gösterir | Üye | 200, 401, 403, 404 |

- Raporda reddedilen ve iptal edilen randevular sayılmaz; ciro yalnızca tamamlanan randevuların ücretinden hesaplanır.
- Yönetim panelindeki **Hizmet raporu** sayfası rapor API'sini JavaScript `fetch` ile çağırır ve gelen satırları tabloya yazar (`wwwroot/js/rapor.js`).
- Randevu API'si yalnızca JSON gövde kabul eder; form olarak gönderilen istek 415 alır. Başka bir üyenin hayvanı ya da randevusu 404 döner.
- `baslangicZamani` yerel saattir: `2026-12-10T10:00`.

### Örnek istek ve cevaplar

Rapor, 1 numaralı klinik, aralık ayı:

```http
GET /api/raporlar/hizmetler?klinikId=1&baslangic=2026-12-01&bitis=2026-12-31

200 OK
[
  { "hizmetAdi": "Genel muayene", "randevuSayisi": 4, "ciro": 2501.50 },
  { "hizmetAdi": "Kontrol Muayenesi", "randevuSayisi": 1, "ciro": 0.00 }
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

{ "evcilHayvanId": 7, "veterinerId": 2, "hizmetId": 1, "baslangicZamani": "2026-12-10T10:00" }

201 Created
Location: /api/randevular/41
{ "id": 41, "durum": "Bekliyor", "baslangic": "2026-12-10T10:00:00", "sureDakika": 30, "ucret": 1250.75, "hayvan": "Pamuk", "hekim": "Ayşe Kaya", "hizmet": "Genel muayene" }
```

Aynı hekime çakışan saat ya da hekimin müsait olmadığı saat:

```http
POST /api/randevular
Content-Type: application/json

{ "evcilHayvanId": 7, "veterinerId": 2, "hizmetId": 1, "baslangicZamani": "2026-12-10T10:15" }

400 Bad Request
{ "hata": "Bu saat, hekimin 10.00–10.30 arasındaki randevusuyla çakışıyor." }
```

## Durum

Proje geliştirme aşamasında. Bu dosya proje ilerledikçe güncellenecek.
