<a id="top"></a>

# Bölüm 02: CV Bank Projesi için Prototip Geliştirme

<!-- nav:top:start -->
[← Bölüm 01](chapter-01.md#top) · [İçindekiler](README.md#top) · [Bölüm 03 →](chapter-03.md#top)
<!-- nav:top:end -->

> **Örnek uygulama:** [`lesson01`](apps/lesson01/) *(CV Bank / İK Portalı prototipi ve spec dokümanları)*

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- Mimari özet ve domain tasarım dokümanlarını yapay zeka oturumuna bağlam olarak vererek bir prototip **oluşturabilmeli**,
- Üretilen solution'ı **Clean Architecture** katmanları ve **DDD** kavramları *(entity, aggregate, value object)* açısından **inceleyebilmeli**,
- Tasarım dokümanlarının kalitesi ile üretilen kodun kalitesi arasındaki ilişkiyi **açıklayabilmeli**,
- Üretilen kodun dokümanlarda tanımlanan kurallara uyup uymadığını **doğrulayabilmeliyiz**.

**Ön koşullar:** [Bölüm 01](chapter-01.md#top) *(CV Bank diyagramı ve ilk uygulama)*. Uygulama için .NET 10 SDK, MongoDB *(yerel kurulum veya Docker)* ve bir kodlama ajanı.

İkinci dersimizde en temel seviyede mimari özet ve domain bilgileri içeren temel dokümanlar hazırlayarak ilerledik. [Lesson01](./apps/lesson01/docs/) klasöründen bu dokümanlara erişebilirsiniz.

YZ modeli olarak Claude Sonnet 4.6'yı kullandık. Prompt oturumuna [00-architecture-overiview](./apps/lesson01/docs/00-architecture-overiview.md) ve [01-domain-design](./apps/lesson01/docs/01-domain-design.md) dokümanlarını ekledik. Ardından aşağıdaki prompt'u işlettik.

```text
Bu dokümanları analiz et ve sadece backend tarafı için gerekli Solution'ı oluştur.
```

Beklediğimiz gibi **.NET 10** tabanlı bir solution oluşturuldu. Klasör bazlı bir ayrım olmasa da projeler **Clean Architecture** yaklaşımında belirtildiği gibi **Domain**, **Application**, **Infrastructure** ve **Presentation** katmanlarına ayrıldı. Domain katmanında User, Contact gibi entity'ler ve Resume gibi aggregate'ler tanımlandı. **API** katmanında ise **REST API** standartlarına uygun ve Resume aggregate'ine yönelik **CRUD *(Create, Read, Update, Delete)*** operasyonlarını içeren bir **Controller** oluşturulduğu görüldü.

Ayrıca veritabanı tarafı için MongoDB tercih edildiği ve bağlantı ayarlarının `appsettings.json` dosyasına eklendiği görüldü. Domain tasarımında **ContactType** adında bir enum tanımlanarak iletişim türlerinin sınırlı bir küme ile ifade edildiği gözlemlendi.

Solution ilk seferde derlenmedi; zira eksik NuGet paketleri vardı. Ancak ajan sorunları kendisi düzelterek projeyi derlenebilir hale getirdi. Projeyi çalıştırdığımızda **Swagger** arayüzünde tanımlı endpoint'lerin beklendiği gibi göründüğü ve çalıştığı görüldü.

![Swagger Runtime](./images/day01_00.png)

Ancak;

- Daha zengin ve kaliteli bir mimari tasarım dokümanı hazırlamanın daha iyi sonuçlar vereceği anlaşılıyor. Örneğin **API** standartlarının detaylı bir şekilde tanımlanması, API katmanında daha eksiksiz ve standartlara uygun bir **Controller** oluşturulmasını sağlayabilir. Listeleme endpoint'lerinin sayfalama desteği içermesi, veri oluşturma/güncelleme/silme endpoint'lerinin **HTTP** metodlarına uygun şekilde tasarlanması gibi detaylar mimari dokümanında ne kadar iyi tanımlanırsa, üretilen kodun kalitesi ve mimari uyumu o kadar artabilir.
- **Domain** tasarımının detaylı ve iyi tanımlanmış olması, üretilen kodun kalitesini ve mimari uyumunu artırabilir. Bu da ilgili domain hakkında yetkin bilgiye sahip olmayı ve **DDD *(Domain Driven Design)*** prensiplerini iyi bilmeyi gerektirmektedir. Domain tasarımında entity'lerin, aggregate'lerin ve value object'lerin doğru şekilde tanımlanması, kodun okunabilirliğini, bakımını ve genişletilebilirliğini artırır.

## Bu Bölümden Çıkarılacak Dersler

- Yapay zekaya verdiğimiz dokümanlar ne kadar net ve eksiksizse, üretilen kod da mimariye o kadar uyumlu olur. Belirsiz bıraktığımız her konuda karar ajana kalır.
- Ajanın kendi derleme hatalarını düzeltebilmesi, ürettiği kodun doğru olduğu anlamına gelmez. Çalışan bir Swagger ekranı sadece ilk kontrolü sağlar. İş sahada farklılaşabilir ve gerçek kullanım senaryolarında ek hatalar ortaya çıkabilir.
- Üretilen kod, dokümanlarda yazan kurallarla madde madde karşılaştırılmalıdır. Dokümanda yazan bir kuralın kodda karşılığı olmayabilir.
- İyi bir domain tasarımı yazabilmek alan bilgisi ve DDD *(Domain Driven Design)* prensiplerine hakimiyet gerektirir. Bu sorumluluk yapay zekaya devredilemez.

## Alıştırmalar

**Alıştırma 1 - Doküman ile kodu karşılaştırmak:** [00-architecture-overiview](./apps/lesson01/docs/00-architecture-overiview.md) dokümanındaki **API Tasarım Standartları** maddelerini [`ResumesController`](./apps/lesson01/src/CvApp.Api/Controllers/ResumesController.cs) ile tek tek karşılaştırın. Listeleme endpoint'i sayfalama fonksiyonelliğini destekliyor mu? Güncelleme işlemleri için bir `PUT` endpoint'i var mı? Karşılığı olmayan her kural için sebebin ne olabileceğini tartışın. Kural dokümana sonradan mı eklendi, prompt'ta mı belirsiz kaldı, yoksa ajan mı atladı?

**Alıştırma 2 - Dokümanı zenginleştirip yeniden üretmek:** Alıştırma 1'de bulduğunuz eksikleri giderecek şekilde mimari dokümanı zenginleştirin *(sayfalama parametreleri, hata yanıt formatı, versiyonlama vb.)*. Aynı prompt'u yeni bir oturumda tekrar çalıştırın ve iki çıktıyı birbiriyle kıyaslayın.

```text
Bu dokümanları analiz et ve sadece backend tarafı için gerekli Solution'ı oluştur. Kodu üretmeden önce dokümanlarda belirsiz kalan ya da birbiriyle çelişen noktaları listele.
```

**Alıştırma 3 - Domain modelini sorgulamak:** [01-domain-design](./apps/lesson01/docs/01-domain-design.md) dokümanını ve üretilen Domain projesini inceleyin. Hangi sınıflar entity, hangileri value object olmalı? Örneğin bir e-posta adresi ya da telefon numarası kendi kimliği olan bir entity mi, yoksa bir value object mi olmalı? Ajanın tercihlerini gerekçeleriyle değerlendirin.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 01: Ders Hakkında, Yapay Zeka Terminolojisi ve İlk Uygulama](chapter-01.md#top) | [İçindekiler](README.md#top) | [Bölüm 03: Exception Handling, Debugging ve Docker Kullanımı](chapter-03.md#top) |
<!-- nav:bottom:end -->
