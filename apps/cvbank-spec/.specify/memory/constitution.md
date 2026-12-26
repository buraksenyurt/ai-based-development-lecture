# CV Bank Constitution

Bu doküman, proje boyunca tüm özelliklerin uyması gereken ilkeleri tanımlar. Plan ve görev listeleri bu ilkelere göre değerlendirilir.

## İlkeler

### I. Katmanlı Mimari

Çözüm **Clean Architecture** yaklaşımına göre Domain, Application, Infrastructure ve API katmanlarından oluşur. Domain katmanı hiçbir dış katmana ve hiçbir altyapı kütüphanesine bağımlı değildir.

### II. Korunan Domain Modeli

Domain nesneleri yalnızca kendi fabrika metotlarıyla oluşturulur ve durumlarını yalnızca kendi metotlarıyla değiştirir. Kalıcılık katmanı bu kuralları reflection ile aşamaz. Veritabanından yüklenen nesneler, doğrulama kurallarını yeniden çalıştırmayan açık bir yükleme metoduyla oluşturulur.

### III. Önce Test

Her iş kuralı için önce başarısız olan bir birim testi yazılır. Veritabanına özgü davranışlar gerçek bir veritabanı üzerinde çalışan entegrasyon testleriyle doğrulanır.

### IV. Tutarlı API Sözleşmesi

- RESTful prensiplere uyulur. Oluşturma `POST`, güncelleme `PUT`, silme `DELETE` ile yapılır.
- Listeleme yapan her endpoint sayfalama destekler.
- Hatalar `ProblemDetails` formatında döner. Doğrulama hataları 400, bulunamayan kayıtlar 404, iş kuralı çakışmaları 409 ile karşılanır.

### V. Güvenli Varsayılanlar

Gizli bilgiler repoda yer almaz ve ortam değişkenlerinden okunur. İstemciden gelen her değer doğrulanır. İstemcinin değiştirmemesi gereken değerler *(kimlikler, sahiplik bilgileri)* istemciden alınmaz.

### VI. Basitlik

Bugünkü gereksinim için gerekmeyen soyutlamalar eklenmez *(YAGNI)*. Her yeni soyutlama plan dokümanında gerekçelendirilir.

## Yönetim

Bu ilkelerde yapılacak her değişiklik bir pull request ile önerilir ve ilkelerden etkilenen spec ve planlar aynı PR'da güncellenir.

**Sürüm:** 1.0.0
