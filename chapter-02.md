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
- Üretilen kodun dokümanlarda tanımlanan kurallara uyup uymadığını **doğrulayabilmeli**,
- Üretilen koddaki kararların hangilerinin dokümandan, hangilerinin ajanın kendi tercihinden geldiğini **ayırt edebilmeliyiz**.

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

## Prototipin Geliştirme Süreci

Prototipin hangi adımlardan geçtiğini repodaki commit geçmişinden ve [Bölüm 03](chapter-03.md#top)'te ele aldığımız hatalardan takip edebiliriz.

| **Adım** | **Ne Yapıldı?** | **Kim?** | **İz** |
| --- | --- | --- | --- |
| 1 | Mimari özet ve domain tasarım dokümanları yazıldı. | Biz | `3ab6b5f` |
| 2 | Dokümanlar bağlama eklenerek backend solution'ı üretildi. Dört proje, 26 dosya ve yaklaşık 740 satır kod ortaya çıktı. | Ajan | `c7dcd19` |
| 3 | Eksik NuGet paketleri nedeniyle alınan derleme hataları giderildi. | Ajan | Aynı oturum |
| 4 | Mimari dokümana sayfalama ve HTTP metotlarıyla ilgili **API Tasarım Standartları** eklendi. Kod ise bu standartlara göre yeniden üretilmedi. | Biz | `565033f` |
| 5 | Swagger üzerinden yapılan testlerde MongoDB bağlantı hatası alındı. MongoDB bir docker-compose servisi olarak ayağa kaldırıldı. | Biz ve ajan | `ea28d98`, [Bölüm 03](chapter-03.md#top) |
| 6 | Kimlik doğrulama hatası nedeniyle bağlantı cümlesine kullanıcı adı ve şifre eklendi. | Ajan | [Bölüm 03](chapter-03.md#top) |
| 7 | Bulunamayan kayıtların 500 yerine 404 dönmesi için bir `NotFoundException` sınıfı ve controller seviyesinde hata yönetimi eklendi. | Ajan | `44a2ac8`, [Bölüm 03](chapter-03.md#top) |

Bu tablonun en önemli satırı 4 numaralı adımdır. Kodu ürettikten sonra dokümanı zenginleştirdik ama kodu dokümanla yeniden hizalamadık. Gerçek projelerde de sıkça yaşanan bu durumda doküman ve kod zamanla birbirinden uzaklaşır. Dokümanı okuyan kişi API'nin sayfalama özelliğini desteklediğini düşünür, oysa kod desteklemiyordur.

## Dokümanda Ne Vardı, Ajan Ne Yaptı?

Ajanın ürettiği kodu domain tasarım dokümanıyla madde madde karşılaştırdığımızda aşağıdaki özet tablo ortaya çıkar.

| **Doküman** | **Üretilen Kod** | **Değerlendirme** |
| --- | --- | --- |
| `Fullname` en az 10, en fazla 100 karakter olmalı. | `User` sınıfında bu kural uygulanmış. | Doğru |
| E-posta geçerli formatta olmalı. | Yalnızca `@` ve `.` karakterlerinin varlığına bakılıyor. Ajan buraya bir `TODO` notu da bırakmış. | Zayıf. `"@."` gibi bir değer de geçerli sayılıyor. |
| Sosyal ağ bilgisi geçerli bir URL olmalı. | `Uri.TryCreate(..., UriKind.Absolute, ...)` kullanılmış. | Kısmen doğru. `javascript:alert(1)` gibi bir değer de geçerli bir mutlak URI sayılır, şemanın `http` veya `https` ile sınırlanması gerekir. |
| İletişim türleri kendi kurallarını içerir *(yalnızca e-posta ve URL örnek verilmiş)*. | Telefon ve posta adresi için hiçbir doğrulama yok. | Dokümanın belirsizliği. Ajan yalnızca örnek verilen kuralları uygulamış. |
| Resume, `User`, `Contact`, `Skills vb` bilgileri içerir *(tabloda Skills alanı yok)*. | `Resume` sınıfında Skills alanı yok, ama sınıfın yorum satırında *"Skills gibi bilgileri kapsar"* yazıyor. | Dokümanın belirsizliği. Yorum satırı kodla çelişiyor. |
| `Contact` nesnesinin bir `RelatedUser` alanı var. | Yeni iletişim bilgisi eklenirken `RelatedUser` değeri istemciden isteniyor. Değer CV sahibiyle uyuşmazsa istek reddediliyor. | Hataya açık bir API. Aggregate zaten kullanıcısını bildiği için bu değerin istemciden alınması gereksiz. |
| Clean Architecture ve DDD uygulanacak. | Katmanlar ayrılmış, domain nesneleri `private set` ve fabrika metotlarıyla korunmuş, MongoDB'ye özgü nitelikler ayrı doküman sınıflarında tutulmuş. | Doğru |
| *(Kod üretildikten sonra eklendi)* Listeleme sayfalama destekler, güncelleme `PUT` ile yapılır. | Tüm CV'ler tek seferde getiriliyor, güncelleme endpoint'i yok. | Doküman ile kod arasında kayma söz konusu. |

Dokümanda hiç yer almayan konularda ise ajan kendi kararlarını vermiş durumda. Bunlardan ikisi dikkat çekici.

- **Veritabanından okunan verinin domain nesnesine dönüştürülmesi:** Repository, MongoDB'den okuduğu her kayıt için `User.Create` ve `Contact.Create` fabrika metotlarını çağırıyor, ardından üretilen yeni kimlik değerlerini **reflection** ile veritabanındaki değerlerle değiştiriyor. Bu yaklaşım domain nesnelerinin korunmuş alanlarını dışarıdan değiştirerek kapsüllemeyi deler. Ayrıca doğrulama kurallarının okuma sırasında tekrar çalışmasına yol açar. İleride örneğin isim uzunluğu kuralını sıkılaştırdığımızda, eski kurala göre kaydedilmiş CV'ler artık okunamaz hale gelebilir.
- **`MongoClient` nesnesinin yaşam süresi:** Repository her istekte yeniden oluşturulan *(scoped)* bir servis olarak kaydedilmiş ve her örneği kendi `MongoClient` nesnesini oluşturuyor. MongoDB sürücüsünün önerisi ise bu nesnenin uygulama boyunca tek bir örnek olarak paylaşılması.

## Yapay Zeka Nerede Yanıldı?

Yukarıdaki bulguları dört grupta toplayabiliriz.

| **Grup** | **Örnek** | **Kimin Sorumluluğu?** |
| --- | --- | --- |
| **Dokümandaki belirsizliğin sessizce doldurulması** | Telefon ve adres doğrulaması, Skills alanı, `RelatedUser` | Ortak. Doküman belirsizdi, ajan da soru sormak yerine bir yorum seçti. |
| **Ajanın kendi tercihinden doğan teknik borç** | Reflection ile nesne oluşturma, `MongoClient` yaşam süresi, zayıf e-posta kontrolü | Ajan. Kod derleniyor ve çalışıyor ne var ki, bakım maliyeti yüksek. |
| **Doküman ile kod arasındaki kayma** | Sayfalama ve `PUT` endpoint'i | Biz. Doküman değişti, kod yeniden hizalanmadı. |
| **Hata düzeltirken açılan yeni sorunlar** | Kimlik doğrulama hatası çözülürken kullanıcı adı ve şifrenin `appsettings.json` dosyasına yazılması | Ortak. Ajan hatayı çözdü fakat gizli bilgi *(secret)* repoya girdi. |

Ortaya çıkan tablo şunu gösteriyor: Ajanın ürettiği kod, **derleniyor** ve **Swagger üzerinde çalışıyor** kriterlerini geçti. Ancak bu iki kriter kodun dokümana uygun, güvenli ve sürdürülebilir olduğunu göstermez. Ajan, belirsiz bıraktığımız her noktada bir karar verdi ve bu kararların hiçbirini bize sormadı. Bu da dokümanların daha net yazılmasının ve ajandan kodu üretmeden önce belirsizlikleri listelemesinin istenmesinin neden önemli olduğunu gösteriyor. Spesifikasyonları bu şekilde merkeze alan yaklaşımı ilerleyen bölümlerde daha ayrıntılı ele alacağız.

## Bu Bölümden Çıkarılacak Dersler

- Yapay zekaya verdiğimiz dokümanlar ne kadar net ve eksiksizse, üretilen kod da mimariye o kadar uyumlu olur. Belirsiz bıraktığımız her konuda karar ajana kalır.
- Ajanın kendi derleme hatalarını düzeltebilmesi, ürettiği kodun doğru olduğu anlamına gelmez. Çalışan bir Swagger ekranı sadece ilk kontrolü sağlar. İş sahada farklılaşabilir ve gerçek kullanım senaryolarında ek hatalar ortaya çıkabilir.
- Üretilen kod, dokümanlarda yazan kurallarla madde madde karşılaştırılmalıdır. Dokümanda yazan bir kuralın kodda karşılığı olmayabilir.
- İyi bir domain tasarımı yazabilmek alan bilgisi ve DDD *(Domain Driven Design)* prensiplerine hakimiyet gerektirir. Bu sorumluluk yapay zekaya devredilemez.
- Ajan, dokümanda belirsiz bıraktığımız her noktada bizim yerimize sessizce bir karar verir. Bu kararlar ancak kod dokümanla karşılaştırıldığında görünür hale gelir.
- Doküman değiştiğinde kod tabanıyla yeniden hizalanmalıdır. Aksi halde doküman zamanla yanlış bilgi veren bir kaynağa dönüşür.

## Alıştırmalar

**Alıştırma 1 - Doküman ile kodu karşılaştırmak:** [00-architecture-overiview](./apps/lesson01/docs/00-architecture-overiview.md) dokümanındaki **API Tasarım Standartları** maddelerini [`ResumesController`](./apps/lesson01/src/CvApp.Api/Controllers/ResumesController.cs) ile tek tek karşılaştırın. Listeleme endpoint'i sayfalama fonksiyonelliğini destekliyor mu? Güncelleme işlemleri için bir `PUT` endpoint'i var mı? Karşılığı olmayan her kural için sebebin ne olabileceğini tartışın. Kural dokümana sonradan mı eklendi, prompt'ta mı belirsiz kaldı, yoksa ajan mı atladı? Ardından bölümdeki karşılaştırma tablosunda yer almayan en az bir uyuşmazlık daha bulmaya çalışın.

**Alıştırma 2 - Dokümanı zenginleştirip yeniden üretmek:** Alıştırma 1'de bulduğunuz eksikleri giderecek şekilde mimari dokümanı zenginleştirin *(sayfalama parametreleri, hata yanıt formatı, versiyonlama vb.)*. Aynı prompt'u yeni bir oturumda tekrar çalıştırın ve iki çıktıyı birbiriyle kıyaslayın.

```text
Bu dokümanları analiz et ve sadece backend tarafı için gerekli Solution'ı oluştur. Kodu üretmeden önce dokümanlarda belirsiz kalan ya da birbiriyle çelişen noktaları listele.
```

**Alıştırma 3 - Domain modelini sorgulamak:** [01-domain-design](./apps/lesson01/docs/01-domain-design.md) dokümanını ve üretilen Domain projesini inceleyin. Hangi sınıflar entity, hangileri value object olmalı? Örneğin bir e-posta adresi ya da telefon numarası kendi kimliği olan bir entity mi, yoksa bir value object mi olmalı? Ajanın tercihlerini gerekçeleriyle değerlendirin.

**Alıştırma 4 - Reflection'dan kurtulmak:** [`ResumeRepository`](./apps/lesson01/src/CvApp.Infrastructure/Persistence/Repositories/ResumeRepository.cs) sınıfındaki `MapToDomain` metodu domain nesnelerini reflection ile oluşturuyor. Bir kodlama ajanından bu yaklaşımı, domain sınıflarına eklenecek ve doğrulamayı yeniden çalıştırmayan bir yükleme metoduyla *(örneğin `Resume.Load()`)* değiştirmesini isteyin. Ajanın çözümü kapsüllemeyi *(encapsulation)* koruyor mu? Değişiklikten sonra mevcut davranışın bozulmadığını nasıl doğrularsınız?

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 01: Ders Hakkında, Yapay Zeka Terminolojisi ve İlk Uygulama](chapter-01.md#top) | [İçindekiler](README.md#top) | [Bölüm 03: Exception Handling, Debugging ve Docker Kullanımı](chapter-03.md#top) |
<!-- nav:bottom:end -->
