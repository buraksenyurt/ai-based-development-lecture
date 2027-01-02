<a id="top"></a>

# Bölüm 06: Yazılım Çözümlerinde Testin Önemi

<!-- nav:top:start -->
[← Bölüm 05](chapter-05.md#top) · [İçindekiler](README.md#top) · [Bölüm 07 →](chapter-07.md#top)
<!-- nav:top:end -->

> **Örnek uygulama:** [`lesson04`](apps/lesson04/) *(DeppoApp ve test projeleri)*

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- Test piramidindeki katmanları ve her katmanın amacını **açıklayabilmeli**,
- Birim test ile entegrasyon testi arasındaki farkı **ayırt edebilmeli**,
- **xUnit** ve **Moq** ile bir .NET projesi için test **yazabilmeli**,
- Dummy, stub, fake, spy ve mock gibi **test dublörlerini** birbirinden **ayırt edebilmeli** ve hangisinin ne zaman kullanılacağına **karar verebilmeli**,
- **Testcontainers** ile gerçek bir veritabanı üzerinde çalışan entegrasyon testi **yazabilmeli**,
- **Kod kapsamı** *(code coverage)* raporlarını sınırlarını bilerek **yorumlayabilmeli**,
- **TDD *(Test Driven Development)*** döngüsünün temel adımlarını **uygulayabilmeli**,
- Yapay zeka araçlarının ürettiği testlerin gerçekten anlamlı olup olmadığını **değerlendirebilmeliyiz**.

**Ön koşullar:** [Bölüm 03](chapter-03.md#top) *(Docker)* ve [Bölüm 05](chapter-05.md#top) *(arayüzler ve dependency inversion)*. Uygulama için .NET SDK, entegrasyon testleri için çalışır durumda bir Docker ortamı.

![Day 04](./images/day04_00.png)

Yazılım geliştirme süreçlerinde testin önemli bir yeri vardır. Yazılan kodun beklentiler doğrultusunda çalıştığından emin olmak, hataları erken aşamada tespit etmek ve düzeltmek, kodun bakımını kolaylaştırmak gibi birçok avantaj sunar. Kodun kalitesinin artırılması açısından da biçilmiş kaftandır. Özellikle yapay zeka araçlarını veya metodolojilerini kullanarak kod üretirken, çıktıların beklediğimiz şekilde olduğundan emin olmak için de testlere başvurabiliriz. Günümüz yapay zeka asistanları koda bakarak eksik testleri yazabilmekte, var olan testleri analiz ederek kodun hangi bölümlerinin yeterince test edilmediğini tespit edebilmektedir. Ancak bu şekilde ilerliyor olsak da mutlaka yazılan testlerin anlamlı olup olmadığını gözden geçirmeliyiz.

Pek tabii kodun belli standartlar üzerinde olmasını sağlamak, sorunlarını azaltmak için test metodolojileri tek başına bir ölçüt değildir. **Sonarqube** gibi araçlar ile teknik borcu ölçmek, **Code Review/Pull Request** süreçlerini işletmek veya **pair programming** gibi pratiklerle ilerlemek de kod kalitesini artırmak için başvurulabilecek diğer yöntemlerdir.

Bu dersimizde diyagramda görülen bazı temel kavramlara değinmeye çalıştık. Bu anlamda klasik test piramidinin başlıca katmanlarını konuştuk. [Şu klasörde yer alan örnek projede](./apps/lesson04) birim test *(Unit Test)* ve entegrasyon testlerini *(Integration Test)* basit birkaç örnekle deneyimledik. Referans olarak uçtan uca bir deneyim için **Hexagonal Architecture** yaklaşımını benimseyen şu örneği de inceleyebilirsiniz: [Hexagonal Architecture Example](https://github.com/buraksenyurt/HexagonalArchitecture_101)

Ayrıca **Test Driven Development *(TDD)*** ya da *Red-Green-Blue* yaklaşımının temel prensiplerine baktık.

**.NET** tabanlı çözümümüzde solution oluşturmak ve proje eklemek için kullanabileceğimiz komutlar:

```bash
dotnet new sln -n DeppoApp
dotnet new classlib -n DeppoApp.Domain
dotnet new classlib -n DeppoApp.Application
dotnet sln add DeppoApp.Domain/DeppoApp.Domain.csproj
dotnet sln add DeppoApp.Application/DeppoApp.Application.csproj

# test projelerini oluşturup eklemek için
dotnet new xunit -n DeppoApp.Domain.Tests
dotnet new xunit -n DeppoApp.Application.Tests
dotnet sln add DeppoApp.Domain.Tests/DeppoApp.Domain.Tests.csproj
dotnet sln add DeppoApp.Application.Tests/DeppoApp.Application.Tests.csproj

# Solution içerisindeki tüm testleri koşmak için
dotnet test
```

Eksik birim testlerin tamamlanması ve entegrasyon testleri için kullandığımız prompt'lar:

**VS Code Copilot Tarafı (Model Claude Sonnet 4.6):**

```text
`Product` sınıfı için olası tüm birim testleri `ProductTests` bileşenine ekle.

`DecreaseStock` metodundaki son değişikliğe göre testleri düzelt. Gerekli görüyorsan `Product` sınıfına yeni iş kuralları ekle.
```

**Visual Studio Copilot Tarafı(Model Claude Sonnet 4.6):**

```text
Write an integration tests for `CreateProduct(Guid, string, decimal, int)` method into new xUnit test project. Use `Moq` framework for mocking real database.
```

## Test Dublörleri *(Test Doubles)*

Bir birimi izole ederek test etmek istediğimizde, onun bağımlı olduğu bileşenlerin *(veritabanı, notification servisi, ödeme sağlayıcısı vb)* yerine geçen sahte nesneler kullanırız. **Gerard Meszaros**'un *xUnit Test Patterns* kitabında **test dublörü** *(test double)* olarak adlandırdığı bu nesneler, film setlerinde tehlikeli sahnelerde oyuncunun yerine geçen dublörlere benzetilir. Günlük kullanımda genellikle hepsine **mock** desek de aslında farklı amaçlara hizmet eden beş türü vardır. *(Fowler'da bu kitaba [şurada](https://martinfowler.com/bliki/TestDouble.html) atıfta bulunur.)*

| **Tür** | **Ne Yapar?** | **DeppoApp Örneği** |
| --- | --- | --- |
| **Dummy** | Yalnızca parametre listesini doldurmak için gönderilir, hiç kullanılmaz. | Testte hiç çağrılmayan bir metoda geçilen boş bir `IProductRepository` |
| **Stub** | Önceden belirlenmiş sabit cevaplar döner. | `Save` çağrıldığında her zaman aynı `Guid` değerini dönen repository |
| **Fake** | Gerçeğe yakın ama basitleştirilmiş, çalışan bir implementasyondur. | Ürünleri bellekte bir `Dictionary` içinde tutan repository |
| **Spy** | Çalışırken kendisine yapılan çağrıları kaydeder. | Kaç kez `Save` çağrıldığını sayan bir repository |
| **Mock** | Belirli çağrıların beklenen şekilde yapıldığını doğrular. | `Save` metodunun tam bir kez ve doğru stok değeriyle çağrıldığını doğrulayan `Moq` nesnesi |

[`ProductServiceTests`](apps/lesson04/DeppoApp.Application.Tests/ProductServiceTests.cs) sınıfında `Moq` ile kurulan `Setup(...).Returns(...)` ifadesi bir **stub**, `Verify(..., Times.Once)` ifadesi ise bir **mock** kullanımıdır. Aynı ihtiyacı bir **fake** ile de karşılayabiliriz.

```csharp
public class InMemoryProductRepository : IProductRepository
{
    private readonly Dictionary<Guid, Product> _products = new();

    public Guid Save(Product product)
    {
        _products[product.ProductId] = product;
        return product.ProductId;
    }

    public Product? Find(Guid productId) => _products.GetValueOrDefault(productId);
}
```

Fake nesne kullanan bir test, servisin repository'yi nasıl çağırdığına değil, işlem sonunda hangi durumun oluştuğuna bakar *(state-based testing)*. Mock kullanan bir test ise çağrının kendisini doğrular *(interaction-based testing)*. Mock nesneler bir dış sisteme gerçekten doğru isteğin gönderildiğini doğrulamak için oldukça değerlidir fakat her bağımlılığı mock'layıp her çağrıyı doğrulayan testler, kodun iç yapısına sıkı sıkıya bağlı *(tightly coupled)* hale gelir. Davranış aynı kalsa bile kodu yeniden düzenlediğimizde *(refactoring)* bu testler kırılabilir. Yapay zeka asistanlarının ürettiği testlerde bu tür `Verify` ağırlıklı olanlara sıklıkla rastlarız.

## Testcontainers ile Gerçek Bir Entegrasyon Testi

Mock'lanmış bir repository'yle yazılan test, servisin repository'yi çağırdığını doğrular ama verinin veritabanına gerçekten doğru şekilde yazıldığını doğrulamaz. [`ProductRepository`](apps/lesson04/DeppoApp.Data/ProductRepository.cs) sınıfındaki `Save` metodu, aynı ürün tekrar kaydedildiğinde yeni bir satır eklemek yerine mevcut satırı güncelleyen PostgreSQL'e özgü bir `ON CONFLICT ... DO UPDATE` ifadesi kullanır. Bu davranışı ancak gerçek bir PostgreSQL üzerinde işleterek doğrulayabiliriz. Zira bellek içi veritabanı sağlayıcıları genellikle bu tür veritabanına özgü davranışları birebir taklit etmezler.

**[Testcontainers](https://dotnet.testcontainers.org/)**, testler sırasında ihtiyaç duyulan servisleri *(veritabanı, mesaj kuyruğu, önbellek vb)* Docker container'ları olarak başlatıp testler bittiğinde silen bir yardımcı kütüphanedir. Java'dan Go'ya, Ruby'den Rust'a birçok geliştirme dilini destekler. Her test koşusu temiz bir ortamla başlar. Ayrıca koşu başladığında başka bir test sunucusuna ya da geliştirici makinesindeki verilere bağımlılık oluşmaz. Bu amaçla örnek uygulamaya [`DeppoApp.Data.IntegrationTests`](apps/lesson04/DeppoApp.Data.IntegrationTests/) isimli bir test projesi daha ekledik. Projedeki fixture nesnesi birim testler başlamadan önce bir PostgreSQL container'ını ayağa kaldırır ve `products` tablosunu oluşturur.

```csharp
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.ExecuteAsync(CreateProductsTable);
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();
}
```

Testler ise bu container'a bağlanan gerçek bir `ProductRepository` kullanır. Aşağıdaki test, aynı ürün iki defa kaydedildiğinde tabloda tek bir satır kaldığını ve bu satırın güncellendiğini doğrulamaktadır.

```csharp
[Fact]
public void Save_ExistingProduct_ShouldUpdateRowInsteadOfInsertingDuplicate()
{
    var productId = Guid.NewGuid();
    var original = new Product(productId, "Oyuncu Faresi", 899.00M);
    original.IncreaseStock(5);
    _sut.Save(original);

    var updated = new Product(productId, "Kablosuz Oyuncu Faresi", 1099.00M);
    updated.IncreaseStock(8);
    _sut.Save(updated);

    Assert.Equal(1L, CountRows(productId));
    Assert.Equal("Kablosuz Oyuncu Faresi", GetRow(productId)!.Title);
}
```

Entegrasyon testleri birim testlerine göre daha yavaştır ve Docker gerektirir. Bu nedenle test sınıfını `[Trait("Category", "Integration")]` niteliğiyle işaretledik. Böylece iki test grubunu ayrı ayrı çalıştırabiliriz.

```bash
cd apps/lesson04

# Yalnızca birim testleri (Docker gerekmez)
dotnet test --filter "Category!=Integration"

# Yalnızca entegrasyon testleri (Docker çalışıyor olmalı)
dotnet test --filter "Category=Integration"
```

## Kod Kapsamı ve Sınırları

**Kod kapsamı** *(code coverage)*, testler çalışırken kodun hangi kısımlarının işletildiğini ölçer. En sık kullanılan iki türünü *line coverage* ve *branch coverage* olarak ifade edebiliriz. Satır kapsamı çalıştırılan satırların oranını, dal kapsamı ise `if`, `switch` gibi karar noktalarındaki her yolun denenip denenmediğini gösterir. Test projelerimizde yer alan `coverlet.collector` paketi sayesinde kapsam raporunu doğrudan üretebiliriz.

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Komut her test projesi için `TestResults` klasörü altında bir `coverage.cobertura.xml` dosyası üretir. Bu dosyayı **ReportGenerator** aracıyla okunabilir bir **HTML** raporuna dönüştürmek de mümkündür.

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
```

Kapsam oranı, hangi kodun hiç test edilmediğini göstermekte oldukça etkilidir. Ancak test edilen kodun doğru bir şekilde test edildiğini göstermez. Aşağıdaki test `DecreaseStock` metodunun satırlarını çalıştırdığı için kapsam oranını artırır ama hiçbir şeyi doğrulamaz.

```csharp
[Fact]
public void DecreaseStock_Runs()
{
    var product = new Product(Guid.NewGuid(), "Test Ürünü", 10M);
    product.IncreaseStock(5);
    product.DecreaseStock(3);
}
```

Metottaki stok hesabı tamamen yanlış olsa bile bu test yeşil bayrak kaldırır. Üstelik negatif miktar ve stoğun sıfırın altına düşmesi gibi koşullar da hiç denenmez. Bu durumu satır kapsamı göstermez, dal kapsamı ise kısmen gösterir. Bu nedenle kapsam oranını *(code coverage rate)* bir hedef değil, eksik testleri bulmak için kullanılan bir gösterge olarak ele almakta yarar vardır *(Bknz: [Bölüm 00](chapter-00.md#top) - Goodhart Yasası)*.

> Testlerin gerçekten bir şeyi doğrulayıp doğrulamadığını ölçmenin daha güçlü bir yolu **mutation testing** yaklaşımıdır. Bu yaklaşımda araç koda bilinçli olarak küçük hatalar ekler ve testlerin bu hataları yakalayıp yakalamadığına bakar. Yapay zekanın ürettiği testlerin gücünü ölçerken bu yöntemi [Bölüm 24](chapter-24.md#mutation-testing)'te daha ayrıntılı ele alacağız.

Kod kapsamı, test dublörleri ve entegrasyon testleri, yapay zeka ile test yazarken de temel ölçütlerimiz olmaya devam eder. [Bölüm 16](chapter-16.md#top)'daki döngü mühendisliği örneğinde ajanın hedefi kapsam oranını artırmaktır. Döngünün içindeki doğrulayıcı alt ajanın görevi de tam olarak bu bölümde bahsettiğimiz sorunu yakalamaktır, yani kapsamı artıran ama hiçbir şeyi doğrulamayan testleri reddetmek.

> todo@buraksenyurt: UI testlerinde kullanılan araçlara bir örnek yapalım. Sisteme ürün ekleme senaryosunda **Playwright** ile bir arayüz testi eklenebilir.

Araştırılabilecek diğer kavramlar:

- Behavior Driven Development (BDD)
- User Acceptance Testing (UAT)

## Bu Bölümden Çıkarılacak Dersler

- Testler kodun beklendiği gibi çalıştığını gösterdiği gibi yapay zekanın ürettiği çıktıyı doğrulamanın da en güvenilir yollarından birisidir.
- Bir testin adı değil, neyi doğruladığı önemlidir. Gerçek bağımlılıklar mock'landığında yazılan test bir birim testidir.
- Yapay zekanın yazdığı testler sayıca çok olabilir ama her biri gerçekten bir iş kuralını mı doğruluyor, yoksa uygulamayı mı tekrar ediyor diye bakmak gerekir.
- Test tek başına yazılımın kalitesini ölçemez. Statik kod analizi, code review ve pair programming gibi pratiklerle birlikte anlam kazanır.
- Her bağımlılığı mock'lamak testleri kodun iç yapısına daha çok bağlayabilir. Davranışı doğrulamak için çoğu zaman bir fake nesne yeterlidir.
- Veritabanına özgü davranışlar ancak gerçek bir veritabanıyla test edilebilir. Testcontainers gibi enstrümanlar bu testleri her çalıştırmada temiz bir ortamla tekrarlanabilir hale getirir.
- Yüksek kod kapsamı oranı testlerin doğru olduğunu değil, yalnızca kodun çalıştırıldığını gösterir.

## Alıştırmalar

**Alıştırma 1 - Bu gerçekten bir entegrasyon testi mi?:** Bölümdeki ikinci prompt ajandan bir entegrasyon testi yazmasını ama gerçek veritabanını **Moq** paketi ile taklit etmesini istiyor. Üretilen [`ProductServiceTests`](apps/lesson04/DeppoApp.Application.Tests/ProductServiceTests.cs) sınıfını inceleyin. Bu testler hangi katmanı doğruluyor? Gerçek bir entegrasyon testi için neyin değişmesi gerekir? Prompt'u testin türüyle tutarlı olacak şekilde yeniden yazın.

**Alıştırma 2 - TDD ile yeni bir iş kuralı:** `Product` sınıfına *"Stok sayısı 5'in altına düştüğünde ürün kritik stok olarak işaretlenir"* kuralını TDD tekniği ile eklemeyi deneyin. Önce başarısız olan birim testi yazın, ardından testi geçiren en basit kodu ekleyin ve son olarak kodu iyileştirin. Aynı kuralı bir de doğrudan ajana yazdırın ve iki sonucu birbiriyle karşılaştırıp değerlendirin.

**Alıştırma 3 - Testleri bozarak sınamak:** [`Product`](apps/lesson04/DeppoApp.Domain/Product.cs) sınıfındaki `DecreaseStock` metodunda kasıtlı olarak küçük bir hata yapın *(örneğin `<` yerine `<=` kullanmak ya da negatif miktar kontrolünü kaldırmak gibi)*. Mevcut testlerden hangileri bu hatayı yakaladı? Hiçbiri yakalamadıysa eksik olan testi veya testleri yazıp tekrar çalıştırın.

**Alıştırma 4 - Servisi gerçek veritabanıyla test etmek:** [`ProductService`](apps/lesson04/DeppoApp.Application/ProductService.cs) sınıfındaki `CreateProduct` metodunun üstünde *"CreateProduct için bir entegrasyon testi nasıl yazılır?"* sorusu duruyor. `PostgresFixture` sınıfını kullanarak `ProductService` ile gerçek `ProductRepository`'yi birlikte test eden bir entegrasyon testi yazmadı deneyin. Bu testi Alıştırma 1'deki `ProductServiceTests` ile karşılaştırın. Hangi hata türlerini yalnızca bu test yakalayabilir?

**Alıştırma 5 - Kapsamı yanıltmak:** Bölümdeki doğrulama içermeyen `DecreaseStock_Runs` testini `ProductTests` sınıfına geçici olarak ekleyin ve kapsam raporu üretin. Ardından `DecreaseStock` metoduna kasıtlı bir hata ekleyip testleri tekrar çalıştırın. Kapsam oranı değişiyor mu, test hatayı yakaladı mı kontrol edin. Bir yapay zeka asistanından *"kapsamı %100'e çıkar"* isteğiyle test yazdırırmayı deneyin ve benzer testler üretip üretmediğini inceleyin.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 05: Bağımlılıkları Yönetmek ve Kod Kalitesini Ölçmek](chapter-05.md#top) | [İçindekiler](README.md#top) | [Bölüm 07: Yazılım Mimarileri ve Temel Seviyede Bir Örnek](chapter-07.md#top) |
<!-- nav:bottom:end -->
