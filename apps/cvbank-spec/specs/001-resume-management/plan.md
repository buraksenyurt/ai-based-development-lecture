# Uygulama Planı: CV Yönetimi

**Spec:** [spec.md](spec.md)

## Teknik Bağlam

| **Konu** | **Karar** |
| --- | --- |
| Dil ve çatı | C# ve .NET 10, ASP.NET Core Web API |
| Veritabanı | MongoDB |
| Veri erişimi | MongoDB .NET sürücüsü |
| Testler | xUnit, entegrasyon testleri için Testcontainers ile MongoDB |
| API dokümantasyonu | OpenAPI ve Swagger arayüzü |

## Constitution Kontrolü

| **İlke** | **Plandaki Karşılığı** | **Durum** |
| --- | --- | --- |
| I. Katmanlı Mimari | Dört proje, Domain projesinin dış bağımlılığı yok | Uygun |
| II. Korunan Domain Modeli | `Resume.Load` ve `Contact.Load` yükleme metotları, reflection yok | Uygun |
| III. Önce Test | Her iş kuralı için birim testi, repository için entegrasyon testi | Uygun |
| IV. Tutarlı API Sözleşmesi | Aşağıdaki endpoint tablosu, `ProblemDetails` dönen hata filtresi | Uygun |
| V. Güvenli Varsayılanlar | Bağlantı cümlesi `CVBANK_MONGO_CONNECTION` ortam değişkeninden okunur | Uygun |
| VI. Basitlik | Generic repository, unit of work veya mediator katmanı eklenmez | Uygun |

## Proje Yapısı

```text
src/
├── CvBank.Domain/           # Resume, Contact, ContactType, domain istisnaları
├── CvBank.Application/      # Servisler, istek ve yanıt modelleri, sayfalama modeli
├── CvBank.Infrastructure/   # MongoDB repository, doküman sınıfları, DI kayıtları
└── CvBank.Api/              # Controller'lar, hata filtresi, Program.cs
tests/
├── CvBank.Domain.Tests/
├── CvBank.Application.Tests/
└── CvBank.Infrastructure.IntegrationTests/
```

## Tasarım Kararları

- **Kalıcılık:** Domain nesneleri MongoDB doküman sınıflarından ayrı tutulur. Veritabanından okunan kayıtlar `Resume.Load(...)` ve `Contact.Load(...)` metotlarıyla oluşturulur. Bu metotlar doğrulama kurallarını yeniden çalıştırmaz *(SC-003)*.
- **MongoDB istemcisi:** `IMongoClient` uygulama boyunca tek bir örnek *(singleton)* olarak kaydedilir. Repository'ler bu örneği paylaşır.
- **Sahiplik:** İletişim bilgisi ekleme isteği aday kimliği içermez. Kimlik, CV'nin sahibinden alınır *(FR-010)*.
- **Sayfalama:** Listeleme `page` ve `pageSize` sorgu parametreleriyle yapılır ve yanıt `items`, `page`, `pageSize`, `totalCount` alanlarını içerir *(FR-011)*.
- **Hata yönetimi:** Domain doğrulama hataları 400, `NotFoundException` 404, kopya iletişim bilgisi 409 olarak döner.

## API Sözleşmesi

| **Metot** | **Adres** | **Açıklama** | **Gereksinim** |
| --- | --- | --- | --- |
| `POST` | `/api/resumes` | CV oluşturur | FR-001, FR-002 |
| `GET` | `/api/resumes?page=1&pageSize=20` | CV'leri sayfalı listeler | FR-011 |
| `GET` | `/api/resumes/{resumeId}` | CV'yi getirir | FR-003 |
| `PUT` | `/api/resumes/{resumeId}` | Ad soyad bilgisini günceller | FR-012 |
| `DELETE` | `/api/resumes/{resumeId}` | CV'yi siler | FR-014 |
| `POST` | `/api/resumes/{resumeId}/contacts` | İletişim bilgisi ekler | FR-004 ile FR-010 arası |
| `PUT` | `/api/resumes/{resumeId}/contacts/{contactId}` | İletişim bilgisini günceller | FR-013 |
| `DELETE` | `/api/resumes/{resumeId}/contacts/{contactId}` | İletişim bilgisini siler | FR-014 |
