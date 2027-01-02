<a id="top"></a>

# Bölüm 24: Yapay Zeka Destekli Test Geliştirme

<!-- nav:top:start -->
[← Bölüm 23](chapter-23.md#top) · [İçindekiler](README.md#top)
<!-- nav:top:end -->

> **Örnek uygulama:** [`lesson04`](apps/lesson04/) *(DeppoApp ve test projeleri)*

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- Koddan üretilen testlerin neden mevcut hataları da doğrulayabildiğini **açıklayabilmeli**,
- **Mutation testing** ile bir test setinin gücünü **ölçebilmeli** ve hayatta kalan mutantları **yorumlayabilmeliyiz**.

**Ön koşullar:** [Bölüm 06](chapter-06.md#top) *(birim testleri, kod kapsamı ve TDD)*. Uygulama için .NET 10 SDK ve bir kodlama ajanı.

[Bölüm 06](chapter-06.md#top)'daki çalışmada yapay zekaya birim testler yazdırmış ve kod kapsamının *(code coverage)* yüksek olmasının testlerin iyi olduğu anlamına gelmediğine değinmiştik. Bugün kodlama ajanlarına yüzlerce test yazdırmak birkaç saniyelik iş. Dolayısıyla zor olan test yazmak değil, yazılan testlerin bir hatayı gerçekten yakalayıp yakalamadığını bilmek. Bu bölümde bu soruya cevap arayacağız.

## Koddan Test Üretmenin Tuzağı

DeppoApp uygulamasına adet indirimi gibi bir özellik eklediğimizi düşünelim. İş birimi tarafından belirlenen kurallar [`docs/volume-discount.md`](apps/lesson04/docs/volume-discount.md) dosyasındaki gibi olsun. Kabaca aşağıdaki gibi bir kural matrisi söz konusu.

| **Sipariş adedi** | **İndirim oranı** |
| --- | --- |
| 10'dan az | İndirim yok |
| 10 ve üzeri | %5 |
| 50 ve üzeri | %10 |

Bu kuralları uygulayan [`VolumeDiscount`](apps/lesson04/DeppoApp.Domain/VolumeDiscount.cs) sınıfını da aşağıdaki gibi tasarladığımızı düşünelim.

```csharp
public static decimal RateFor(int quantity)
{
    if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
    if (quantity > 50) return 0.10M;
    if (quantity > 10) return 0.05M;

    return 0M;
}
```

Bu noktada kodla tabloya bakarak fark ettiğiniz bir şeyler olabilir. Şimdilik bunu aklınızda tutun. Asıl bakacağımız şey testlerin bunu bulup bulamayacağı olacak. Bu sınıf için yazdığımız ilk birim testler [`VolumeDiscountTests`](apps/lesson04/DeppoApp.Domain.Tests/VolumeDiscountTests.cs) dosyasında yer alıyor.

```csharp
[Theory]
[InlineData(5, 0)]
[InlineData(20, 0.05)]
[InlineData(100, 0.10)]
public void RateFor_WithValidQuantity_ShouldReturnExpectedRate(int quantity, decimal expectedRate)
{
    Assert.Equal(expectedRate, VolumeDiscount.RateFor(quantity));
}

[Fact]
public void RateFor_WithNegativeQuantity_ShouldThrowArgumentException()
{
    Assert.Throws<ArgumentException>(() => VolumeDiscount.RateFor(-1));
}
```

Aslında buradaki testler RateFor metodunun her satırını ve her dalını çalıştırıyor görünüyor ve hepsi de yeşil bayrak kaldıracak durumda.

```bash
# Sadece ilgili testleri koşturalım
dotnet test --filter "VolumeDiscountTests"
```

![chapter 24_00](./images/chapter_24_00.png)

Yalnızca kod kapsamı raporuna baksaydık işimizin bittiğini düşünebilirdik. Peki ajandan testleri tamamlamasını istersek ne olur?

```text
VolumeDiscount sınıfını incele ve eksik birim testlerini VolumeDiscountTests sınıfına ekle.
```

Bu talimatta ajana yalnızca kodu gösterdik. Kod 10 adet için sıfır döndüğüne göre, ajanın yazacağı test de büyük olasılıkla şöyle olacaktır.

```csharp
[InlineData(10, 0)]
```

Testler tekrar çalıştırıldığında yine sorunsuz şekilde yeşil bayrak kaldırıldığını görürüz.

![chapter 24_01](./images/chapter_24_01.png)

Oysa iş kuralına göre 10 adet siparişe %5 indirim uygulanmalıydı. Test iş kuralındaki hatayı yakalamadı, tam tersine onu doğru davranış olarak kayıt altına aldı. İleride birisi kodu düzelttiğinde bu test kırılacak ve düzeltmenin hatalı olduğunu söyleyecek.

Testin beklediği değere literatürde **test oracle** denir. Sorun tam olarak burada, yani beklenen değerin nereden geldiğinde.

| **Beklenen değerin kaynağı** | **Test neyi doğrular?** | **Mevcut hatayı yakalar mı?** |
| --- | --- | --- |
| **Kodun kendisi** | Kodun bugün ne yaptığını | Yakalamaz, üstüne üstlük hatayı da doğrular |
| **İş kuralı, doküman ya da kabul kriteri** | Kodun ne yapması gerektiğini | Evet |

Bu yalnızca bizim örneğimize özgü değil. 2024 yılında 24 açık kaynak Java projesi üzerinde yapılan bir [araştırma](https://arxiv.org/abs/2410.21136), dil modellerinin ürettiği test beklentilerinin de programın olması gereken davranışı yerine mevcut davranışını yakalamaya yatkın olduğunu gösteriyor.

> Koddan test üretmek her zaman yanlış değildir. Davranışını değiştirmeden yeniden düzenlemek istediğimiz eski bir kod için, mevcut davranışı olduğu gibi kaydeden testler işe yarar. Bunlara **karakterizasyon testi** *(characterization test)* denir. Önemli olan hangisini yazdığımızı bilmek.

## Mutation Testing

Testlerimizin zayıf olduğunu kod kapsamı tam olarak söylemez. Bunu ölçmek için [Bölüm 06](chapter-06.md#kod-kapsamı-ve-sınırları)'da kısaca değindiğimiz **mutation testing** yaklaşımını kullanabiliriz. Fikir oldukça basittir. Bir araç kodumuza bilerek küçük hatalar ekler ve testleri tekrar çalıştırır. Testler hatayı fark ederse bu iyiye işarettir, etmezse...

| **Kavram** | **Anlamı** |
| --- | --- |
| **Mutant** | Kodun tek bir küçük değişiklik yapılmış kopyası. Örneğin `>` yerine `>=` yazılmış hali |
| **Öldürüldü** *(killed)* | Testlerden en az birisi kırılmıştır. Bir başka deyişle, testler bu hatayı yakalamıştır. |
| **Hayatta kaldı** *(survived)* | Bütün testler geçmiştir. Kimse hatayı fark etmez. |
| **Mutation skoru** | Yakalanan mutantların toplam mutantlara oranıdır. |

.NET tarafında bu iş için **[Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/)** kullanılabilir. Aracın sürümünü [`dotnet-tools.json`](apps/lesson04/.config/dotnet-tools.json) dosyasında sabitledik. Böylece herkes aynı sürümle çalışabilir. Şimdilik sadece `VolumeDiscount` sınıfı için bir ölçüm yapalım.

```bash
cd apps/lesson04
dotnet tool restore

cd DeppoApp.Domain.Tests
dotnet stryker --mutate "**/VolumeDiscount.cs"
```

![chapter 24_02](images/chapter_24_02.png)

Stryker 11 tane mutant üretti, testlerimiz bunların sekizini yakaladı ve skorumuz `%72.73` oldu. Ölçümü, bir önceki adımda ajanın önerdiği `[InlineData(10, 0)]` testiyle birlikte yaptığımızı da not edelim. Bu birazdan işimize yarayacak.

> Tablodaki `# survi.` sütununda 3 yerine 4 görünmesi kafanızı karıştırmasın. Bu sütun, Stryker'ın denemeden elediği *(ignored)* mutantları da sayıyor. `Product.cs` satırındaki 26 mutant da `--mutate` ile yalnızca `VolumeDiscount` sınıfını seçtiğimiz için denenmedi. Doğru sayılar üst kısımdaki `Killed` ve `Survived` satırlarında yer alıyor.

### Hayatta Kalan Mutantları Okumak

`StrykerOutput` klasöründeki HTML raporunu açtığımızda hayatta kalan üç mutantı görebiliriz. Altı çizili kısımlara tıkladığımızda aracın hangi mutant'ı kullandığını görebiliriz.

![chapter 24 03](images/chapter_24_03.png)

| **Orijinal** | **Mutant** | **Farkı hangi değer ortaya çıkarır?** |
| --- | --- | --- |
| `quantity <= 0` | `quantity < 0` | 0 |
| `quantity > 50` | `quantity >= 50` | 50 |
| `"Quantity must be..."` | `""` | Hata mesajının içeriği |

İlk ikisi aynı şeyi söyler. Testlerimiz 20 ve 100 gibi rahat değerler denerken 0 ve 50 gibi kuralın değiştiği **sınır değerlerine** *(boundary values)* hiç bakmıyor. Mutation testing bize tam olarak nereye bakmamız gerektiğini de gösteriyor.

Üçüncü mutant hata mesajını boş metne çeviriyor. Mesajın içeriği bizim için önemli değilse onu öldürmek için test yazmaya gerek yoktur. Zira hayatta kalan her mutant eksik bir test anlamına da gelmez ve bu yüzden %100 mutation skoru da bir hedef değildir.

### Yanlış Test de Mutant Öldürür

Asıl ilginç olan şey, raporda **öldürülmüş *(killed)*** olarak görünen aşağıdaki mutanttır.

![chapter 24 04](images/chapter_24_04.png)

| **Orijinal** | **Mutant** | **Sonuç** |
| --- | --- | --- |
| `quantity > 10` | `quantity >= 10` | Öldürüldü |

İş kuralı *"10 ve üzeri"* dediğine göre buradaki mutant aslında **kodun doğru hali**. Onu öldüren test ise ajanın koda bakarak yazdığı `[InlineData(10, 0)]` satırı. Yani yanlış bir test, doğru kodu hata sanıp yakaladı ve mutation skorumuzu yükseltti.

> Mutation skoru testlerin ne kadar **hassas** olduğunu ölçer, ne kadar **doğru** olduğunu değil.

Bu raporu ajana verip *"hayatta kalan mutantları öldürecek testleri yaz"* dersek aynı tuzağa bir kez daha düşebiliriz. Yalnızca koda bakan ajan bu sefer de 50 için `0.05` bekleyen bir test yazabilir. Bu durumda sınır mutantları ölür, skor yükselir ama iki hata da yerinde kalır.

### Ajana Doğru Kaynağı Göstermek

Bu yüzden ajana rapor ile birlikte kuralların kaynağını da vermek ve kod ile kural çelişirse ne yapacağını söylemek daha doğru olur. Aşağıdaki gibi bir prompt kullanılabilir.

```text
Stryker raporunda VolumeDiscount sınıfı için hayatta kalan sınır mutantları var.
Bunları yakalayacak testleri VolumeDiscountTests sınıfına ekle.

- Beklenen değerleri koddan değil, docs/volume-discount.md dosyasındaki kurallardan al.
- Mevcut testlerdeki beklenen değerleri de aynı kurallara göre kontrol et.
- Testlerden biri kırılırsa testi koda uydurma. Çelişkiyi bana raporla.
- VolumeDiscount sınıfını değiştirme.
```

Ajanın bu talimatlara göre yazacağı testler sınırların her iki yanını da denemeli, `[InlineData(10, 0)]` satırını ise düzeltmelidir.

```csharp
[InlineData(9, 0)]
[InlineData(10, 0.05)]
[InlineData(49, 0.05)]
[InlineData(50, 0.10)]
```

10 ve 50 için yazılan testler **kırılır** ve baştan beri orada duran hata nihayet ortaya çıkar.

![chapter 24 06](./images/chapter_24_06.png)

Doküman *"10 ve üzeri"* diyor, kod ise `> 10` yazıyor. Düzeltmesi son derece basit bir iş.

```csharp
if (quantity >= 50) return 0.10M;
if (quantity >= 10) return 0.05M;
```

> Repodaki [`VolumeDiscount`](apps/lesson04/DeppoApp.Domain/VolumeDiscount.cs) sınıfında bu hatayı **bilerek bıraktık**. Böylece adımları kendi makinenizde baştan deneyebilir ve testin kırıldığı anı görebilirsiniz.

Kodu düzeltip 0 için de bir test ekledikten sonra ölçümü tekrarlayalım.

```csharp
[Theory]
[InlineData(0)]
[InlineData(-1)]
public void RateFor_WithNonPositiveQuantity_ShouldThrowArgumentException(int quantity)
{
    Assert.Throws<ArgumentException>(() => VolumeDiscount.RateFor(quantity));
}
```

![chapter 24 05](./images/chapter_24_05.png)

Bu kez 11 mutantın 10'u yakalandı ve skor `%72.73`'ten `%90.91`'e çıktı. Hayatta kalan tek mutant, bilerek görmezden geldiğimiz hata mesajı. Yine de asıl kazancımız yükselen skor değil, **düzelen kod**. Yalnızca koda bakarak yazılan testlerle de bu skora ulaşabilirdik ama indirim kuralı hatalı kalırdı.

Burada üç ölçütün birbirini nasıl tamamladığını görmüş oluruz.

| **Ölçüt** | **Neyi söyler?** | **Neyi söylemez?** |
| --- | --- | --- |
| **Kod kapsamı *(Code Coverage)*** | Hangi kod parçası hiç çalıştırılmadı? | Çalışan kod doğrulandı mı? |
| **Mutation skoru** | Testler küçük bir değişikliği fark ediyor mu? | Testin beklediği değer doğru mu? |
| **İş kuralıyla karşılaştırma** | Beklenen değer doğru mu? | Bunu araçtan ziyade kuralı bilen bir insan söyler. |

// DEVAM EDECEK

## Kaynaklar

- [Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/) - Aracın resmi dokümantasyonu.
- [Microsoft Learn - Mutation testing](https://learn.microsoft.com/en-us/dotnet/core/testing/mutation-testing) - .NET projelerinde Stryker.NET kullanımı.
- [Do LLMs generate test oracles that capture the actual or the expected program behaviour?](https://arxiv.org/abs/2410.21136) - Dil modellerinin ürettiği test beklentileri üzerine bir araştırma.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 23: Dil Modeli Uygulamalarını Değerlendirmek (Evals)](chapter-23.md#top) | [İçindekiler](README.md#top) | |
<!-- nav:bottom:end -->
