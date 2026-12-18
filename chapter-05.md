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
- **SonarQube** ile bir projeyi analiz edip teknik borç bulgularını **yorumlayabilmeliyiz**.

**Ön koşullar:** [Bölüm 02](chapter-02.md#top) *(katmanlı solution yapısı)* ve [Bölüm 03](chapter-03.md#top) *(Docker)*. Uygulama için .NET SDK, `dotnet-sonarscanner` aracı ve docker-compose ile çalışan bir **SonarQube** servisi.

Bir yazılım projesinin kalitesi birçok kritere bağlıdır. Kod kalitesi, mimari uyum, test edilebilirlik, okunabilirlik *(readability)*, bakım kolaylığı *(maintainability)*, izlenebilirlik *(monitoring)* gibi kriterler bu faktörlerden sadece birkaçıdır. Zaman içerisinde projelerin kalitesini korumak için birçok yazılım prensibi ve tasarım kalıbı ortaya çıkmıştır. **SOLID** ilkeleri, **Clean Code** prensipleri, **Design Patterns** gibi kavramlar bu alanda önemli yer tutar. Hatta yanlış bilinen doğruları temsil etmek için **Anti-pattern** kavramları da tanımlanmıştır. Tüm bu prensipler, kalitesi yüksek, sürdürülebilir ve genişletilebilir yazılımlar geliştirmek için birer rehber niteliğindedir. Ancak bunları benimsemek ve uygulamak her zaman kolay değildir. Projeye yeni başlayan bir geliştirici için bu kavramların hepsini aynı anda uygulamak oldukça güçtür. Bu nedenle, bu derste daha çok bağımlılık yönetimi ve kod kalitesini ölçmek için kullanılan araçlar üzerinde durulmaya çalışılmıştır.

Dilden ve platformdan bağımsız olarak kod tarafında bileşenler arasındaki bağımlılıkları yönetmek için farklı teknikler kullanılabilir. Örneğin `C#` ve `Java` gibi dilleri göz önüne aldığımızda **Dependency Inversion** prensibini uygulamak için çoğunlukla arayüzlerden *(interface)* yararlanılır. Bu sayede bir bileşenin diğerine olan bağımlılığı soyutlanır *(abstraction)* ve test edilebilirlik, bakım kolaylığı *(maintainability)* gibi avantajlar kazanılır. **Inversion of Control (IoC)** konteynerleri arayüz gibi enstrümanların tanımladığı soyutlamaları ele alarak çalışır. **.NET** bir süredir dahili DI mekanizmaları ile çalışmakta ve bileşen bağımlılıklarının yönetimini oldukça kolaylaştırmaktadır. Tabii bu konuların teferruatı ders müfredatımızın kapsamı dışındadır. Bu derste daha çok bir interface türünün nasıl tanımlandığı, implementasyonu ve çok ilkel bir *dependency inversion* örneğinde ele alınışı üzerinde, örnek bir senaryo üzerinden durulmaya çalışılmıştır.

**Gamepedia** olarak tanımlanan projeye eklenen kodlar yine **docker-compose** üzerinden ayağa kaldırılmış **SonarQube** servisi ile analiz edilmiş ve kod kalitesi ile ilgili geri bildirimler alınmıştır. Tüm bunlarla ilgili olarak teknik borç *(Technical Debt)* kavramı üzerinde durulmuştur.

Kullanılan **SonarQube** komutları ise şöyle; *(token bilgisini kendi sisteminizdeki ile değiştirmeniz gerekecektir)*

```bash
dotnet sonarscanner begin /k:"ai-gamepedia" /d:sonar.host.url="http://localhost:9005"  /d:sonar.token="sqp_TOKEN_BİLGİSİ"

dotnet build

dotnet sonarscanner end /d:sonar.token="sqp_TOKEN_BİLGİSİ"
```

> Derste işlenen kodlar tekrar gözden geçirilmiş ve aralara gerekli yorumlar eklenmiştir. *Lütfen yorum satırlarını dikkatlice okuyunuz* ve bahsedilen kavramları araştırınız.

## Bu Bölümden Çıkarılacak Dersler

- Prensipler ve tasarım kalıpları birer rehberdir. Hepsini aynı anda ve her yerde uygulamaya çalışmak da ayrı bir karmaşıklık yaratır.
- Somut sınıflar yerine soyutlamalara bağımlı olmak, kodu hem genişletilebilir hem de test edilebilir hale getirir.
- Teknik borç ölçülebilir bir kavramdır. SonarQube gibi araçlar borcun nerede biriktiğini gösterir ama hangisinin önce ödeneceğine biz karar veririz.
- Yapay zeka araçları kodu hızla üretir. Bu hız prensiplere uyulmadığında teknik borcun da aynı hızla birikmesi anlamına gelir.

## Alıştırmalar

**Alıştırma 1 - Anti-pattern'i düzeltmek:** [`BadGameRepository`](apps/lesson03/Gamepedia.Data/BadGameRepository.cs) sınıfı kasıtlı olarak kötü tasarlanmıştır. Önce yorum satırlarını okumadan sınıftaki sorunları kendiniz listelemeyi deneyin. Ardından bir kodlama ajanından sınıfı yeniden düzenlemesini *(refactoring)* isteyin ve sonucu `Postgres` ile `MongoDb` klasörlerindeki `GameRepository` uygulamalarıyla karşılaştırın. Ajan aynı çözüme mi ulaştı, yoksa gereğinden fazla soyutlama mı ekledi?

**Alıştırma 2 - Önce ve sonra ölçmek:** Gamepedia çözümünü bölümdeki komutlarla **SonarQube** servisinde analiz edin ve bulguları kayıt altına alın. Alıştırma 1'deki değişikliği uyguladıktan sonra analizi tekrarlayın. Hangi bulgular kayboldu, yeni bir bulgu ortaya çıktı mı? Teknik borç süresindeki değişimi yorumlamaya çalışın.

```text
SonarQube analiz sonucunda aşağıdaki bulgular var. Her birinin neden sorun olduğunu açıkla, önem sırasına koy ve hangisini önce düzeltmemiz gerektiğini gerekçelendir. Kodu değiştirme.

<SonarQube bulguları>
```

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 04: Hata Yönetimi, Loglama ve İzleme](chapter-04.md#top) | [İçindekiler](README.md#top) | [Bölüm 06: Yazılım Çözümlerinde Testin Önemi](chapter-06.md#top) |
<!-- nav:bottom:end -->
