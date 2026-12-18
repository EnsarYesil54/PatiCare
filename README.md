# PatiCare – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Adı Soyadı:** Ensar Yeşil  
**Öğrenci Numarası:** b241210101  
**Ders Grubu:** B  
**Ders:** Web Programlama – 2026–2027 Güz Dönemi  
**GitHub:** https://github.com/EnsarYesil54/PatiCare

## Proje hakkında

Bu projede veteriner kliniği için bir randevu ve hasta takip sistemi hazırladım. Hayvan sahipleri sisteme kayıt olup hayvanlarını ekleyebiliyor, uygun saatlerden randevu alabiliyor ve aşı kayıtlarını görebiliyor. Veterinerler kendilerine gelen randevuları yönetip muayene notu yazabiliyor. Admin ise kliniğin hizmetlerini, hekimlerini ve çalışma saatlerini düzenleyebiliyor.

Projeyi tek klinik üzerinden yaptım. Randevu işlemlerine ek olarak REST API ve MCP sunucusu da bulunuyor. MCP araçlarıyla uygun saatler sorgulanabiliyor, aşı bilgileri alınabiliyor ve randevu oluşturulabiliyor.

## Kullandığım teknolojiler

- ASP.NET Core MVC ve C# (.NET 10)
- Entity Framework Core, Code First ve Migration
- SQLite
- ASP.NET Core Identity
- LINQ
- ModelContextProtocol.AspNetCore
- Bootstrap 5, HTML, CSS, JavaScript ve jQuery

## Kullanıcı rolleri

| Rol | Yapabildiği işlemler |
| --- | --- |
| Admin | Klinik bilgilerini, hizmetleri, veterinerleri, müsaitlikleri ve aşı kayıtlarını yönetir. Randevuları onaylayabilir veya reddedebilir. Ciro raporunu görebilir. |
| Veteriner | Kendi randevularını görür, bekleyen talepleri onaylar veya reddeder. Başlamış ve onaylanmış muayeneyi not yazarak tamamlar. |
| Üye | Kendi hayvanlarını ekler ve düzenler. Randevu alır, bekleyen randevusunu değiştirir, aşı kayıtlarını ve muayene notlarını görür. Asistan ekranını kullanır. |

Hayvan, aşı ve randevu işlemlerinde kullanıcının kimliği kontrol ediliyor. Başka bir kullanıcıya ait hasta numarasını yazmak, o kayda erişmek için yeterli olmuyor.

## Uygulamada bulunan özellikler

Klinik için ad, adres ve açılış/kapanış saatleri tutuluyor. Hizmetlerin süre ve ücretleri ayrı ayrı tanımlanıyor. Veterinerlere uzmanlık bilgisi, verebildikleri hizmetler ve haftalık müsaitlik saatleri atanıyor.

Bir üye birden fazla hayvan kaydedebiliyor. Hayvanın adı, türü, ırkı, doğum tarihi ve kilosu tutuluyor. Aşı kayıtlarında aşı adı, uygulama tarihi ve varsa sonraki doz tarihi bulunuyor. Aşı kayıtlarını Admin yönetiyor, hayvan sahibi kendi hayvanının kayıtlarını görüntülüyor.

Hizmet, veteriner, evcil hayvan, aşı kaydı ve randevu için ekleme, listeleme, düzenleme ve silme işlemleri var. Geçmiş kayıtların kaybolmaması için bazı işlemlere sınır koydum. Örneğin randevusu bulunan bir hayvan doğrudan silinemiyor. Üye, yalnızca bekleyen randevusunun bilgilerini değiştirebiliyor; bekleyen veya reddedilen randevusunu silebiliyor.

### Randevu nasıl işliyor?

1. Üye, hayvanını ve almak istediği hizmeti seçiyor.
2. Tarih seçildiğinde API üzerinden uygun hekim ve saatler geliyor.
3. Seçilen saat sunucuda tekrar kontrol ediliyor ve randevu **Bekliyor** durumunda kaydediliyor.
4. Admin veya ilgili veteriner talebi onaylıyor ya da reddediyor.
5. Onaylanan muayene başladıktan sonra hekim not yazarak randevuyu **Tamamlandı** durumuna getiriyor.

Çakışma kontrolünde hizmetin süresi de hesaba katılıyor. Örneğin 10.00'da başlayan 60 dakikalık bir randevu varsa, aynı hekime 10.30 için yeni randevu alınamıyor. Randevunun tamamının hem klinik saatlerine hem de hekim müsaitliğine uyması gerekiyor. Onay sırasında da güncel müsaitlik kontrol ediliyor.

Hizmetin süresi ve ücreti randevu oluşturulurken randevuya kaydediliyor. Daha sonra hizmetin fiyatı değişse bile eski randevunun ücreti değişmiyor. Ciro raporu, tamamlanan randevuların kayıtlı ücretlerini topluyor.

Formlarda hem tarayıcı hem de sunucu tarafında doğrulama bulunuyor. Boş zorunlu alanlar, geçersiz kilo, gelecekteki doğum tarihi, yanlış saat aralığı ve hatalı aşı tarihleri kontrol ediliyor.

## Veritabanı modeli

Veritabanını EF Core Code First ile oluşturdum. İlk açılışta migration uygulanarak SQLite veritabanı hazırlanıyor.

| Tablo / model | Tutulan bilgiler |
| --- | --- |
| IdentityUser | Kullanıcı hesapları; roller Identity tablolarında tutulur. |
| Clinic | Klinik adı, adresi ve çalışma saatleri |
| ServiceOffering | Hizmet adı, süresi, ücreti ve bağlı olduğu klinik |
| Veterinarian | Hekim adı, uzmanlığı, kullanıcı hesabı ve kliniği |
| VeterinarianService | Hangi hekimin hangi hizmeti verebildiği |
| Availability | Hekimin günlere göre müsaitlik saatleri |
| Pet | Hayvanın bilgileri ve sahibi |
| VaccineRecord | Hayvana ait aşı kayıtları |
| Appointment | Randevu tarihi, hizmet, hekim, hayvan, süre, ücret, durum ve muayene notu |

### ER diyagramı

```mermaid
erDiagram
    IdentityUser ||--o{ Pet : sahip
    IdentityUser ||--o{ Veterinarian : hesap
    IdentityUser ||--o{ Appointment : talep
    Clinic ||--o{ ServiceOffering : hizmet
    Clinic ||--o{ Veterinarian : hekim
    Veterinarian ||--o{ Availability : musaitlik
    Veterinarian ||--o{ VeterinarianService : atama
    ServiceOffering ||--o{ VeterinarianService : atama
    Pet ||--o{ VaccineRecord : asi
    Pet ||--o{ Appointment : randevu
    Veterinarian ||--o{ Appointment : muayene
    ServiceOffering ||--o{ Appointment : islem
```

Bir hayvanın birden fazla aşı kaydı ve randevusu olabiliyor. Hekimlerle hizmetler arasında çoktan çoğa ilişki olduğu için `VeterinarianService` ara tablosu kullanılıyor.

## Kodların düzeni

| Klasör | İçeriği |
| --- | --- |
| `Controllers` | Sayfaların ve API uçlarının işlemleri |
| `Models` | Veritabanı modelleri ve form modelleri |
| `Data` | Veritabanı bağlantısı, roller ve başlangıç kayıtları |
| `Migrations` | Veritabanı şeması |
| `Services` | Randevu kuralları ve ortak sorgular |
| `Mcp` | MCP araçları |
| `Views` | Razor sayfaları |
| `wwwroot` | CSS, JavaScript ve ön yüz kütüphaneleri |
| `Tests` | Servis kontrolleri |

Randevu kurallarını `AppointmentService` içinde topladım. Hekim, aşı ve ciro sorguları ise `ClinicQueryService` içinde yer alıyor. MVC, REST API ve MCP'nin ortak işlemleri bu servisleri kullanıyor.

## REST API

Randevu ekranındaki uygun saat listesi ve Admin'in ciro raporu REST API üzerinden geliyor. Sorgularda LINQ kullanılıyor. API yanıtlarında doğrudan veritabanı entity'leri yerine DTO'lar veya seçilen alanlardan oluşan nesneler gönderiliyor.

| Yöntem | Adres | Açıklama |
| --- | --- | --- |
| GET | `/api/veterinarians?serviceId=1` | Hizmete göre hekimleri listeler. Oturum gerektirmez. |
| GET | `/api/availability?serviceId=1&date=2026-12-21` | Oturum açan kullanıcı için uygun hekim ve saatleri listeler. |
| GET | `/api/pets/2/vaccines` | Kullanıcının kendi hayvanına ait aşıları getirir. |
| GET | `/api/appointments/1` | Kullanıcının kendi randevusunun detayını getirir. |
| POST | `/api/appointments` | Üye veya Admin'in kendi hayvanı için randevu oluşturur. |
| GET | `/api/reports/revenue?from=2026-12-01&to=2026-12-31` | Admin için tarih aralığına göre hizmet bazında adet ve ciro getirir. |

### Örnek istek ve cevap

Başlangıç kayıtları bulunan bir veritabanında örnek istek:

```http
GET /api/veterinarians?serviceId=1 HTTP/1.1
Host: localhost:5082
```

Örnek cevap (`200 OK`):

```json
[
  {
    "id": 1,
    "fullName": "Deniz Kaya",
    "specialties": "Küçük hayvan ve koruyucu hekimlik",
    "clinic": "PatiCare Sakarya"
  }
]
```

Randevu oluşturmak için örnek JSON gövdesi:

```json
{
  "petId": 2,
  "serviceId": 1,
  "vetId": 1,
  "startsAt": "2026-12-21T09:00:00"
}
```

Bu POST isteğinde oturum çerezi ve `RequestVerificationToken` başlığında geçerli antiforgery belirteci gerekir. Başarılı kayıt `201 Created`, geçersiz talep `400 Bad Request` döndürür. Erişilemeyen hayvan veya randevu `404`, oturumsuz API isteği `401`, rolün yetmediği istek `403` döndürür.

Örneklerdeki numaralar ve tarihler sabit test verisi değildir. Kendi kayıtlarımdaki numaraları ve gelecekteki uygun bir saati kullanmam gerekiyor.

## MCP sunucusu

MCP sunucusunun adresi `http://localhost:5082/mcp`. Üç araç bulunuyor:

| Araç | Parametreler | Yaptığı işlem |
| --- | --- | --- |
| `uygun_saatler` | `hizmetId`, `tarih` | Hizmet için uygun hekim ve saatleri getirir. |
| `asi_takvimi` | `hayvanId` | Üyenin kendi hayvanının aşılarını ve sonraki doz tarihlerini getirir. |
| `randevu_olustur` | `hayvanId`, `hizmetId`, `veterinerId`, `baslangic` | Kontrollerden sonra Bekliyor durumunda randevu oluşturur. |

`randevu_olustur` veri yazan araçtır. MVC ve REST API ile aynı randevu servisini kullanır. MCP bağlantısı üye rolü ve 30 dakika geçerli Bearer belirteciyle korunur. Hayvanın sahibi oturumdan alınır.

### Asistan ekranından çağırma

Üye hesabıyla giriş yaptıktan sonra **Asistan → Bağlan ve araçları getir** seçilir. Bu ekran bir web MCP istemcisidir; sunucuya `initialize`, `tools/list` ve `tools/call` gibi protokol isteklerini gönderir. Araç seçilip JSON parametreleri girildiğinde yanıt sağ tarafta gösterilir.

Örneğin önce `uygun_saatler` aracı şu parametrelerle çağrılabilir:

```json
{"hizmetId": 1, "tarih": "2026-12-21"}
```

Dönen uygun saat ve hekim numarasıyla `randevu_olustur` çağrılır:

```json
{
  "hayvanId": 2,
  "hizmetId": 1,
  "veterinerId": 1,
  "baslangic": "2026-12-21T09:00:00"
}
```

Hayvan numarası, **Hayvanlarım** ekranında görünen hasta numarası olmalı. Admin hesabında eklenen hayvan, farklı bir üyenin hesabıyla kullanılamaz. Asistan menüsü yalnızca Üye rolünde görünür. Bu ekran araç çağırmak içindir; ayrıca bir yapay zekâ modeli aboneliği gerektirmez.

### Harici istemci bağlantısı

Asistan ekranındaki **VS Code veya MCP Inspector ile bağlan** bölümünden belirteç kopyalanabilir. İstemcinin Streamable HTTP bağlantısında `/mcp` adresi ve `Authorization: Bearer <belirteç>` başlığı kullanılır. VS Code için örnek ayar `docs/mcp-vscode.json` dosyasındadır. Belirteç GitHub'a yüklenmemelidir.

## Mac üzerinde çalıştırma

Bilgisayarda .NET 10 SDK kurulu olmalı. Proje klasörü VS Code ile açıldıktan sonra terminalde:

```bash
bash BASLAT.sh
```

Tarayıcıdan `http://localhost:5082` adresine girilir. Terminal uygulama kullanılırken açık kalmalı. Durdurmak için `Control + C` kullanılabilir.

Alternatif olarak proje klasöründe `dotnet run` komutu da kullanılabilir. Projedeki yerel Development profili ilk Admin hesabının oluşturulmasını sağlar.

| Hesap | Giriş bilgisi |
| --- | --- |
| Admin e-posta | `b241210101@sakarya.edu.tr` |
| Admin şifre | `sau` |
| Üye | Üye ol ekranından oluşturulur. |
| Veteriner | Admin panelinden parola belirlenerek oluşturulur. |

İlk çalıştırmada `paticare-final.db` dosyası oluşur. Örnek hekim Deniz Kaya'nın giriş parolası yoktur; veteriner rolünü denemek için Admin panelinden yeni hesap oluşturulmalıdır. Mevcut Admin parolası uygulama tekrar başlatılınca değiştirilmez.

## Ekran görüntüleri

Ekran Görüntüleri Gun-10/docs/ekranlar içinde bulunmaktadır

## 
