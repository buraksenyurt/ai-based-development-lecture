<a id="top"></a>

# Bölüm 05: Bağımlılıkları Yönetmek ve Kod Kalitesini Ölçmek

<!-- nav:top:start -->
[← Bölüm 04](chapter-04.md#top) · [İçindekiler](README.md#top) · [Bölüm 06 →](chapter-06.md#top)
<!-- nav:top:end -->

> **Örnek uygulama:** [`lesson03`](apps/lesson03/) *(Gamepedia, SonarQube analizi)*

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- **SOLID**, **Clean Code** ve tasarım kalıplarının kod kalitesine katkısını **açıklayabilmeli**,
- **Dependency Inversion** prensibini arayüzler ve **DI** mekanizmasıyla **uygulayabilmeli**,
- Bir kod parçasındaki `anti-pattern` izlerini ve prensip ihlallerini **tespit edebilmeli**,
- **SonarQube** ile bir projeyi analiz edip teknik borç bulgularını **yorumlayabilmeli**,
- Bir **kalite kapısının** *(quality gate)* neyi garanti ettiğini ve neyi garanti etmediğini **açıklayabilmeli**,
- Yapay zekanın ürettiği kodda sık görülen teknik borç türlerini **tanıyabilmeliyiz**.

**Ön koşullar:** [Bölüm 02](chapter-02.md#top) *(katmanlı solution yapısı)* ve [Bölüm 03](chapter-03.md#top) *(Docker)*. Uygulama için .NET SDK, `dotnet-sonarscanner` aracı ve docker-compose ile çalışan bir **SonarQube** servisi.

Bir yazılım projesinin kalitesi birçok kritere bağlıdır. Kod kalitesi, mimari uyum, test edilebilirlik, okunabilirlik *(readability)*, bakım kolaylığı *(maintainability)*, izlenebilirlik *(monitoring)* gibi kriterler bu faktörlerden sadece birkaçıdır. Zaman içerisinde projelerin kalitesini korumak için birçok yazılım prensibi ve tasarım kalıbı ortaya çıkmıştır. **SOLID** ilkeleri, **Clean Code** prensipleri, **Design Patterns** gibi kavramlar bu alanda önemli yer tutar. Hatta yanlış bilinen doğruları temsil etmek için **Anti-pattern** kavramları da tanımlanmıştır. Tüm bu prensipler, kalitesi yüksek, sürdürülebilir ve genişletilebilir yazılımlar geliştirmek için birer rehber niteliğindedir. Ancak bunları benimsemek ve uygulamak her zaman kolay değildir. Projeye yeni başlayan bir geliştirici için bu kavramların hepsini aynı anda uygulamak oldukça güçtür. Bu nedenle, bu derste daha çok bağımlılık yönetimi ve kod kalitesini ölçmek için kullanılan araçlar üzerinde durulmaya çalışılmıştır.

Dilden ve platformdan bağımsız olarak kod tarafında bileşenler arasındaki bağımlılıkları yönetmek için farklı teknikler kullanılabilir. Örneğin `C#` ve `Java` gibi dilleri göz önüne aldığımızda **Dependency Inversion** prensibini uygulamak için çoğunlukla arayüzlerden *(interface)* yararlanılır. Bu sayede bir bileşenin diğerine olan bağımlılığı soyutlanır *(abstraction)* ve test edilebilirlik, bakım kolaylığı *(maintainability)* gibi avantajlar kazanılır. **Inversion of Control (IoC)** konteynerleri arayüz gibi enstrümanların tanımladığı soyutlamaları ele alarak çalışır. **.NET** bir süredir dahili DI mekanizmaları ile çalışmakta ve bileşen bağımlılıklarının yönetimini oldukça kolaylaştırmaktadır. Tabii bu konuların teferruatı ders müfredatımızın kapsamı dışındadır. Bu derste daha çok bir interface türünün nasıl tanımlandığı, implementasyonu ve çok ilkel bir *dependency inversion* örneğinde ele alınışı üzerinde, örnek bir senaryo üzerinden durulmaya çalışılmıştır.

**Gamepedia** olarak tanımlanan projeye eklenen kodlar yine **docker-compose** üzerinden ayağa kaldırılmış **SonarQube** servisi ile analiz edilmiş ve kod kalitesi ile ilgili geri bildirimler alınmıştır. Tüm bunlarla ilgili olarak teknik borç *(Technical Debt)* kavramı üzerinde durulmuştur.

Kurulum ve analiz adımlarını [SonarQube ile Kod Kalitesini Ölçmek](#sonarqube-ile-kod-kalitesini-ölçmek) kısmında ayrıntılı olarak ele alacağız.

> Derste işlenen kodlar tekrar gözden geçirilmiş ve aralara gerekli yorumlar eklenmiştir. *Lütfen yorum satırlarını dikkatlice okuyunuz* ve bahsedilen kavramları araştırınız.

## SOLID Prensipleri

**SOLID**, nesne yönelimli tasarımda bakımı kolay ve genişletilebilir kod yazmak için **Robert C. Martin** tarafından kaleme alınmış beş prensibin baş harflerinden oluşan bir akronimdir. Bu prensipler bir kural listesinden çok, kodun hangi noktada değişime direnç göstereceğini önceden fark etmemizi sağlayan birer uyarı işareti olarak değerlendirilebilir. **Gamepedia** projesinde bu prensiplerin bir kısmının ihlal edilmiş ve düzeltilmiş hallerini bilerek bir arada tuttuk.

| **Prensip** | **Özü** | **İhlalin Belirtisi** | **Gamepedia'da** |
| --- | --- | --- | --- |
| **S**ingle Responsibility | Bir sınıfın değişmek için yalnızca bir nedeni olmalıdır. | Ne yaptığını anlatırken "ve" bağlacını sıkça kullandığımız sınıflar. | Aşağıdaki `GameCatalogService` örneği |
| **O**pen/Closed | Kod, değişikliğe kapalı ama genişlemeye açık olmalıdır. | Her yeni tür için bir `switch` ifadesine yeni bir `case` eklemek. | [`BadGameRepository`](apps/lesson03/Gamepedia.Data/BadGameRepository.cs) |
| **L**iskov Substitution | Alt tür, üst türün beklendiği her yerde sorunsuz kullanılabilmelidir. | Arayüzdeki bir metodu `NotSupportedException` fırlatarak uygulamak. | Aşağıdaki `ReadOnlyGameRepository` örneği |
| **I**nterface Segregation | Bir istemci, kullanmadığı metotlara bağımlı olmaya zorlanmamalıdır. | Her şeyi bir arada barındıran şişman arayüzler *(Interface)*. | [`IDatabase`](apps/lesson03/Gamepedia.Data/Interfaces/IDatabase.cs) |
| **D**ependency Inversion | Üst seviye modüller somut sınıflara değil, soyutlamalara bağımlı olmalıdır. | İş mantığının içinde `new` ile somut bağımlılıklar oluşturmak. | [`GameService`](apps/lesson03/Gamepedia.Application/Services/GameService.cs) ve [`Program.cs`](apps/lesson03/Gamepedia.ConsoleApp/Program.cs) *(doğru kullanım)* |

### Tek Sorumluluk İhlali

Aşağıdaki sınıf ilk bakışta tek bir iş yapıyor gibi görünür ki o da kataloğa oyun eklemektir. Ancak metodun içinde doğrulama *(validation)*, veritabanı erişimi, e-posta bildirimi ve kontrol kaydı *(audit log)* olmak üzere dört farklı aksiyon bir başka deyişle sorumluluk vardır. Veritabanı değiştiğinde, bildirim kanalı e-postadan başka bir sisteme taşındığında ya da log formatı farklılaştığında bu sınıfa dokunmak yani kodunu değiştirmek zorunda kalırız.

```csharp
public class GameCatalogService
{
    public void AddGame(Game game)
    {
        if (string.IsNullOrWhiteSpace(game.Title))
            throw new ArgumentException("Oyun başlığı boş olamaz.");

        using var connection = new NpgsqlConnection("Host=localhost;Database=gamepedia;Username=admin;Password=admin");
        connection.Execute("INSERT INTO games (title, rating) VALUES (@Title, @Rating)", game);

        var smtp = new SmtpClient("smtp.gamepedia.local");
        smtp.Send("noreply@gamepedia.local", "editor@gamepedia.local", "Yeni oyun eklendi", game.Title);

        File.AppendAllText("audit.log", $"{DateTime.Now}: {game.Title} eklendi{Environment.NewLine}");
    }
}
```

> Bu sınıfın tek sorunu çok fazla sorumluluk almış olması değildir. Bağlantı cümlesinin koda gömülmesi bir güvenlik zafiyeti, somut sınıfların metot içinde oluşturulması ise bir **Dependency Inversion** ihlalidir. Prensip ihlallerinin çoğu birlikte görülebilir.

Sorumlulukları ayırdığımızda servis yalnızca olağan iş akışını yönetir hale gelir. Her bağımlılık tek bir nedenle değişir ve testlerde kolayca taklit edilebilir.

```csharp
public class GameService(IGameRepository repository, INotifier notifier, IAuditLog auditLog)
{
    public void RegisterGame(Game game)
    {
        GameValidator.EnsureValid(game);
        repository.Save(game);
        notifier.NotifyNewGame(game);
        auditLog.Write($"{game.Title} eklendi");
    }
}
```

### Liskov Yerine Geçme İhlali

Yalnızca okuma yapan bir repository ihtiyacı doğduğunda, mevcut `IGameRepository` arayüzünü uygulayıp yazma metotlarını boş bırakmak kolay bir çözüm gibi görünür. Kodlama ajanlarına *"bu arayüzü uygulayan bir sınıf yaz"* dediğimizde de benzer çıktılar alabiliriz.

```csharp
public class ReadOnlyGameRepository : IGameRepository
{
    public Game Get(int gameId) => _cache[gameId];

    public void Save(Game game) => throw new NotSupportedException();
    public void Delete(int gameId) => throw new NotSupportedException();
    public Game Update(Game game) => throw new NotSupportedException();
}
```

Kod derlenir ama `IGameRepository` bekleyen her yer, örneğin `GameService.UpdateGameRating` metodu, bu sınıfla çalışma zamanında hata verir. Yani sınıf, üst türünün yerine geçemiyor. Çözüm, bu tek arayüz enstrümanını okuma ve yazma sorumluluklarına göre ayırmaktır. Hatta bu değişiklik **Interface Segregation** prensibini de bir nevi sağlamış olur.

```csharp
public interface IGameReader
{
    Game Get(int gameId);
}

public interface IGameWriter
{
    void Save(Game game);
    void Delete(int gameId);
    Game Update(Game game);
}
```

### Yapay Zeka ile SOLID İncelemesi ve Refactoring

Günümüzdeki kodlama ajanları bu tip yazılım prensiplerine ait ihlallerini tespit etmekte oldukça başarılı görünmektedir. Ancak tespit ettikleri her ihlali düzeltmeye çalışırken ters yönde bir hataya düşebilirler. Tek implementasyonu olan sınıflar için arayüzler, kimsenin ihtiyaç duymadığı fabrika nesneleri *(factory objects)* ve soyut taban sınıflar *(abstract base classes)* eklemek. Bu durum **spekülatif genellik** *(speculative generality)* olarak adlandırılır ve en az prensip ihlali kadar teknik borç yaratır *(YAGNI - You Aren't Gonna Need It)*. Bu nedenle incelemeyi ve düzeltmeyi ayrı adımlara bölmek, her değişikliğin gerekçesini istemek iyi bir yöntemdir.

```text
Bu sınıfı SOLID prensipleri açısından incele. Kodu değiştirmeden önce;
- İhlal ettiğini düşündüğün her prensibi ilgili satırlarla birlikte göster.
- Her ihlalin bu projede gerçekten bir sorun yaratıp yaratmadığını değerlendir. Yaratmıyorsa dokunma.
Ardından yalnızca onayladığım maddeler için küçük adımlarla refactoring yap ve her adımdan sonra derle.
Yeni bir arayüz ya da sınıf eklemeden önce neden gerektiğini açıkla.
```

## SonarQube ile Kod Kalitesini Ölçmek

**SonarQube**, kodu statik olarak analiz edip hataları, güvenlik açıklarını ve bakım sorunlarını raporlayan bir platformdur. Ders kapsamında ücretsiz **Community** sürümünü yerel ortamda Docker ile çalıştırıyoruz. *(Alternatif olarak belli bir ölçüde ücretsiz kullanılabilen SonarCloud' da değerlendirilebilir)*

### Kurulum

1. Kök dizindeki [docker-compose](./docker-compose.yml) dosyasında tanımlı servisi başlatalım. *(Servis `9005` portundan yayın yapar. Varsayılan port `9000`'dir. Kendi sistemimde 9000 başka bir ürüne ait olduğu için böyle yapıyorum. Siz zorunlu değilsiniz)*

    ```bash
    docker compose up -d sonarqube
    ```

2. `http://localhost:9005` adresine gidip varsayılan `admin / admin` bilgileriyle giriş yapalım ve istenen şifre değişikliğini tamamlayalım.
3. **Create a local project** seçeneğiyle `ai-gamepedia` anahtarına sahip bir proje oluşturalım. Analiz yöntemi olarak **Locally** seçip bir token üretelim.
4. .NET projeleri için tarayıcıyı *(scanner)* global bir araç olarak kurmakta fayda var. Güncel scanner sürümleri ihtiyaç duyduğu Java çalışma ortamını sunucudan kendisi indirdiği için ayrıca Java kurmamız gerekmeyebilir.

    ```bash
    dotnet tool install --global dotnet-sonarscanner
    ```

### Analizi Çalıştırmak

Token bilgisini komutlara, betiklere ya da repoya yazmak yerine bir ortam değişkeninde tutmak güvenlik açısından iyi bir tercih olacaktır. Aşağıdaki komutlar `SONAR_TOKEN` ortam değişkeninin önceden tanımlandığını varsayar.

```powershell
cd apps/lesson03
dotnet sonarscanner begin /k:"ai-gamepedia" /d:sonar.host.url="http://localhost:9005" /d:sonar.token="$env:SONAR_TOKEN"
dotnet build
dotnet sonarscanner end /d:sonar.token="$env:SONAR_TOKEN"
```

Linux ve macOS ortamlarında ortam değişkeni `$SONAR_TOKEN` şeklinde kullanılır. Test projesi olan çözümlerde *(örneğin [`lesson04`](apps/lesson04/))* kod kapsamını *(code coverage)* da analize dahil edebiliriz. Bunun için `begin` adımına kapsam raporunun yolunu ekleyip, `build` ile `end` adımları arasında testleri çalıştırırız.

```powershell
dotnet sonarscanner begin /k:"ai-deppoapp" /d:sonar.host.url="http://localhost:9005" /d:sonar.token="$env:SONAR_TOKEN" /d:sonar.cs.opencover.reportsPaths="**/coverage.opencover.xml"
dotnet build
dotnet test --collect:"XPlat Code Coverage;Format=opencover"
dotnet sonarscanner end /d:sonar.token="$env:SONAR_TOKEN"
```

### Bulguları Okumak

SonarQube bulguları üç ana başlıkta ele alınabilir. Sürüme ve seçilen moda göre arayüzde bu başlıklar **Reliability**, **Security** ve **Maintainability** olarak da görünebilir.

| **Bulgu Türü** | **Neyi Gösterir?** | **Örnek** |
| --- | --- | --- |
| **Bug** *(Reliability)* | Çalışma zamanında yanlış davranışa yol açabilecek kod | `null` olabilecek bir nesnenin kontrol edilmeden kullanılması |
| **Vulnerability** *(Security)* | Saldırganın istismar edebileceği güvenlik açıkları | String birleştirme ile oluşturulan SQL sorgusu *(SQL Injection)* |
| **Code Smell** *(Maintainability)* | Çalışan ama anlaşılması ve değiştirilmesi zor kod yapıları | Uzun parametre listesi, yüksek bilişsel karmaşıklık *(Cognitive Complexity)*, kullanılmayan değişkenler |

Her bulgu bir önem derecesine *(severity)* sahiptir ve proje her başlık için **A** ile **E** arasında bir not *(rating)* alır. **Teknik borç** *(technical debt)* ise tüm bakım sorunlarını gidermek için gereken tahmini süre olarak hesaplanır. Bu süre mutlak bir gerçek değil, önceliklendirme için kullanılan bir göstergedir.

### Kalite Kapısı *(Quality Gate)*

Kalite kapısı, bir analizin geçip geçmediğine karar veren koşullar kümesidir. SonarQube'un varsayılan kalite kapısı **Sonar way**, eski kodun tamamını temizlemeye çalışmak yerine yeni yazılan kodlara odaklanır. Yeni kodda yeni bir sorun bulunmaması, test kapsamının en az `%80` ve kod tekrarının en fazla `%3` olması gibi koşullar içerir. Koşullar şirket politikasına göre değiştirilebilir de. Örneğin bizdeki bazı projelerde Code Coverage kabul değeri `%95` üstü olmaktır. İzlenen bu tip yaklaşımlar, büyük ve eski bir kod tabanında dahi her değişiklik sonrası kod kalitesinin artmasını sağlar.

Kalite kapısını CI *(Continuous Integration)* hattında bir kontrol noktası olarak kullanmak için `begin` adımına aşağıdaki parametreyi ekleyebiliriz. Bu durumda tarayıcı analiz sonucunu bekler ve kalite kapısı geçilemezse hata vererek hattı durdurur.

```text
/d:sonar.qualitygate.wait=true
```

> Kalite kapısı [Bölüm 16](chapter-16.md#top)'daki döngü mühendisliği örneklerinde ajanın durma koşulu olarak, [Ders Rehberi](course-guide.md)'ndeki proje rubriğinde ise kod kalitesi kriterinin ölçütü olarak karşımıza çıkar.

## Yapay Zekanın Ürettiği Kodun Teknik Borç Profili

Yapay zeka araçlarıyla üretilen kod, insan eliyle yazılan koddan farklı türde bir teknik borç biriktirme eğiliminde olabilir. Ajan çok hızlı kod üretir, çoğu zaman projenin tamamını görmez ve her zaman kendisine verilen görevi bitirmeye odaklanır. Aşağıdaki tablo sık karşılaşılan borç türlerini ve bunların SonarQube'da nasıl göründüğünü özetlemektedir.

| **Borç Türü** | **Nasıl Oluşur?** | **SonarQube'da** | **Ne Yapmalı?** |
| --- | --- | --- | --- |
| **Kod tekrarı** | Ajan, projede zaten var olan bir yardımcı metodu değerlendirmeden aynı işi yeniden yazar. | Duplications | Ajana önce benzer kodu aramasını söylemek, ilgili dosyaları bağlama eklemek |
| **Gereksiz karmaşıklık** | Tek bir metotta çok fazla koşul ve iç içe döngü üretilir. | Cognitive Complexity | Ajandan metodu küçük parçalara bölmesini istemek |
| **Kullanılmayan kod** | Denemeler sırasında eklenen değişkenler, `using` ifadeleri ve dallar temizlenmez. | Code Smell | Her ajan turundan sonra diff'i okumak |
| **Sessizce yutulan hatalar** | *"Hata vermesin"* isteğine boş `catch` bloklarıyla cevap verilir. | Code Smell | [Bölüm 04](chapter-04.md#top)'teki hata kategorilerini talimat dosyasına yazmak |
| **Gömülü gizli bilgiler** | Örnek veritabanı bağlantı cümleleri ve anahtarlar kodun içinde bırakılır. | Vulnerability | Gizli bilgileri ortam değişkenlerine taşımak, gizli bilgi taraması yapmak |
| **Gereksiz soyutlama** | Tek implementasyonu olan sınıflar için arayüzler ve fabrikalar eklenir. | Çoğu zaman görünmez | Kod incelemesinde her yeni soyutlamanın gerekçesini sorgulamak |
| **Uydurma ya da eski API'ler** | Var olmayan bir metot ya da eski bir paket sürümü kullanılır. | Görünmez *(derleme hatası verebilir)* | Paket kaynağını ve dokümantasyonu kontrol etmek |
| **Uygulamayı tekrar eden testler** | Testler kodun ne yapması gerektiğini değil, şu an ne yaptığını doğrular. | Kapsam *(Code Coverage)* yüksek görünür | Testleri iş kurallarıyla karşılaştırmak, mutation testing kullanmak |

Tablonun son üç satırı önemli bir gerçeği göstermektedir. Statik analiz araçları kodun biçimine bakar, amacına bakmaz. Mimari uyum, gereksiz soyutlama ya da ekibin kodu gerçekten anlayıp anlamadığı gibi konular yine insan incelemesi gerektirir.

> Yeşil bayrak kaldırmış bir kalite kapısı, kodun teknik borçtan arındığını değil, yalnızca ölçtüğümüz kriterlerde yeni bir sorun eklenmediğini gösterir.

## Bu Bölümden Çıkarılacak Dersler

- Prensipler ve tasarım kalıpları birer rehberdir. Hepsini aynı anda ve her yerde uygulamaya çalışmak da ayrı bir karmaşıklık yaratır.
- Somut sınıflar yerine soyutlamalara bağımlı olmak, kodu hem genişletilebilir hem de test edilebilir hale getirir.
- Teknik borç ölçülebilir bir kavramdır. SonarQube gibi araçlar borcun nerede biriktiğini gösterir ama hangisinin önce ödeneceğine biz karar veririz.
- Yapay zeka araçları kodu hızla üretir. Bu hız prensiplere uyulmadığında teknik borcun da aynı hızla birikmesi anlamına gelir.
- Prensip ihlallerini düzeltirken ters yöne savrulmamak gerekir. Gerekçesi olmayan her soyutlama da bir teknik borçtur.
- Kalite kapısı yeni kodun kalitesini korumak için güçlü bir araçtır ama statik analizin göremediği mimari ve anlama sorunları için insan kontrolünün yerini tutmaz.

## Alıştırmalar

**Alıştırma 1 - Anti-pattern'i düzeltmek:** [`BadGameRepository`](apps/lesson03/Gamepedia.Data/BadGameRepository.cs) sınıfı kasıtlı olarak kötü tasarlanmıştır. Önce yorum satırlarını okumadan sınıftaki sorunları kendiniz listelemeyi deneyin. Ardından bir kodlama ajanından sınıfı yeniden düzenlemesini *(refactoring)* isteyin ve sonucu `Postgres` ile `MongoDb` klasörlerindeki `GameRepository` uygulamalarıyla karşılaştırın. Ajan aynı çözüme mi ulaştı, yoksa gereğinden fazla soyutlama mı ekledi?

**Alıştırma 2 - Önce ve sonra ölçmek:** Gamepedia çözümünü bölümdeki komutlarla **SonarQube** servisinde analiz edin ve bulguları kayıt altına alın. Alıştırma 1'deki değişikliği uyguladıktan sonra analizi tekrarlayın. Hangi bulgular kayboldu, yeni bir bulgu ortaya çıktı mı? Teknik borç süresindeki değişimi yorumlamaya çalışın.

```text
SonarQube analiz sonucunda aşağıdaki bulgular var. Her birinin neden sorun olduğunu açıkla, önem sırasına koy ve hangisini önce düzeltmemiz gerektiğini gerekçelendir. Kodu değiştirme.

<SonarQube bulguları>
```

**Alıştırma 3 - İhlali ajanla birlikte bulmak:** Bölümdeki `GameCatalogService` sınıfını bölümde verilen inceleme prompt'uyla bir kodlama ajanına inceletin. Ajanın tespit ettiği ihlalleri tablodaki prensiplerle karşılaştırın. Gözden kaçırdığı bir sorun oldu mu? Ajan refactoring sırasında gereksiz bir soyutlama ekledi mi?

**Alıştırma 4 - Kalite kapısını kırmak:** Gamepedia çözümünü `sonar.qualitygate.wait=true` parametresiyle analiz edin. Ardından ayrı bir branch'te koda kasıtlı olarak bir sorun ekleyin *(örneğin boş bir `catch` bloğu ya da koda gömülü bir şifre)* ve analizi tekrarlayın. Kalite kapısı bu değişikliği yakaladı mı? Hangi tür sorunları yakalayamayacağını tartışın.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 04: Hata Yönetimi, Loglama ve İzleme](chapter-04.md#top) | [İçindekiler](README.md#top) | [Bölüm 06: Yazılım Çözümlerinde Testin Önemi](chapter-06.md#top) |
<!-- nav:bottom:end -->
