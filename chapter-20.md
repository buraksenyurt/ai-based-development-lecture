<a id="top"></a>

# Bölüm 20: Yapay Zeka Destekli Yazılım Geliştirmede Görülen Anti-Pattern'ler

<!-- nav:top:start -->
[← Bölüm 19](chapter-19.md#top) · [İçindekiler](README.md#top) · [Bölüm 21 →](chapter-21.md#top)
<!-- nav:top:end -->

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- Anti-pattern kavramını ve yapay zeka destekli geliştirmede neden yeniden önem kazandığını **açıklayabilmeli**,
- Golden Prompt Hammer, Haystack Prompting, Groundhog Day Prompting, Gold-Plated Inference, Echo Chamber Review ve Laptop Lock-in anti-pattern'lerini **tanıyabilmeli**,
- Hangi işin modele, hangi işin bir betiğe ya da araca bırakılması gerektiğine **karar verebilmeli**,
- Her anti-pattern için uygun alternatif yaklaşımı kendi projemizde **uygulayabilmeliyiz**.

**Ön koşullar:** [Bölüm 14](chapter-14.md#top) *(custom agent ve skill)*, [Bölüm 16](chapter-16.md#top) *(döngü mühendisliği)* ve [Bölüm 17](chapter-17.md#top) *(token izleme)*. Uygulama için Python ve bir kodlama ajanı.

Anti-Patterns kavramı yazılım geliştirme süreçlerinde sıkça karşılaşılan ve genellikle olumsuz sonuçlar doğuran tasarım veya uygulama yaklaşımlarını ifade eder. Terimi 1995’ de Andrew Koenig’ in Journal of Object Oriented Programming'de yayınlanan C++ köşesindeki **Patterns and AntiPatterns** makalesinde şu şekilde tanımlanmıştır;

> AntiPattern is just like pattern, except that instead of solution it gives something that looks superficially like a solution, but isn't one. (Koenig, 1995)

Şöyle Yorumlayabiliriz : AntiPattern görünüşte *(yüzeysel anlamda)* çözüm zannedilen bir kalıp gibidir, ama aslında değildir.

Koenig’ in bu tanımı daha sonra Cambridge Üniversitesi’ nin derlediği **[The Patterns Handbook: Techniques, Strategies, and Applications *(SIGS Reference Library)](https://www.amazon.com/Patterns-Handbook-Techniques-Strategies-Applications/dp/0521648181/)*** isimli kitaba da dahil edilmiştir.

AntiPattern’ ler yazılım geliştirme de kötü çözüm yaklaşımları ve pratikleri olarak da bilinirler. Söz gelimi tasarım desenleri, belli başlı problemlerin çözümünde standart pratikleri önerirken, AntiPattern’ ler tam tersine arzu edilmeyen ve sonrasında daha büyük problemlerin kapısını açan pratiklerin uygulanması olarak düşünülebilir. Aslında AntiPattern’ lerin tehlikeli tarafı ürün geliştirme süreçlerinde ve vakalarda en uygun çözüm yolu olarak düşünülmeleridir.

Yapay zeka çağında bu konu daha da önem kazanmıştır. Çoğu zaman geliştiricisi tarafından kontrol edilmeyen ve kusursuz çalışan kod tabanları farklı bir takım sorunları da beraberinde getirir *(Meat Proxy, Human-in-the-loop theater, AI-driven documentation sprawl, Agent skill cognitive surrender konularını araştırmanızı öneririm)* Bu bölümde ise yapay zeka destekli yazılım geliştirme süreçlerinde sıkça karşılaşılan Anti-Pattern'lere yer verilmektedir.

## Özet

| **Anti-Pattern** | **Lakap** | **Hafıza notu** |
| --- | --- | --- |
| Kodun işini modele yaptırmak | **Golden Prompt Hammer** | Bir betiğin bedavaya yaptığı işe her seferinde token ödemek. |
| Bağlamı gereksiz ayrıntılarla doldurmak | **Haystack Prompting** | Modele iğne yerine samanlığı vermek. |
| Aynı talimatları her oturumda yeniden yazmak | **Groundhog Day Prompting** | Her gün aynı günü yeniden yaşamak. |
| Her iş için en ileri dil modelini seçmek | **Gold-Plated Inference** | Ekmek almak için bakkala kamyonla gitmek. |
| Üretilen işin doğruluğunu aynı modele doğrulatmak | **Echo Chamber Review** | Kendi cevabını kendi doğrulayan bir sistem. |
| Kodlama ajanının bütün işlerinin kişisel bilgisayara bağlanması | **Laptop Lock-in** | Ajanın çalışması için kişisel bilgisayara bağımlı olmak. |

## Kodun işini modele yaptırmak *(Golden Prompt Hammer)*

Otomatize edilebilecek bazı işler için çeşitli araçlar kullanılabilir. Kod tabanının `code-coverage` değerinin belli bir eşiğin üzerine çıkıp çıkmadığını okuyup bir rapor dökümanına referans ettiğimiz bir adım olduğunu var sayalım. Bu tür bir işte kullanılabilecek kod akışı oldukça belirgindir ve her seferinde bu işi bir modele yaptırmak gereksiz ve verimsiz bir yaklaşımdır. Bunun yerine bu tür işleri otomatikleştiren araçlar veya betikler kullanmak daha doğru bir yaklaşımdır. Söz gelimi ilgili değerleri sistemden çekebilen bir endpoint varsa pekala buraya talep gönderip elde edilen verileri rapor dökümanına ekleyecek bir program parçası kullanabiliriz.

Bu anti-pattern'in sinsi tarafı, işin ilk birkaç seferde sorunsuz yürümesidir. Ancak her çalıştırmada aynı girdiyi aynı çıktıya dönüştürmesi gereken bir işi dil modeline bırakmanın birkaç ciddi bedeli vardır.

- **Determinizm kaybı:** Dil modelleri olasılıksal çalışır. Aynı coverage raporu için bir gün %78.4, başka bir gün yanlışlıkla %87.4 okunabilir veya model satır kapsamı *(line coverage)* yerine dal kapsamını *(branch coverage)* raporlayabilir. Bir betik hata yaptığında ise bu hata her seferinde aynı şekilde ve izlenebilir biçimde ortaya çıkar.
- **Sessiz bozulma:** Betik beklenmedik bir formatla karşılaştığında bir istisna fırlatır ve süreç durur. Model ise çoğu zaman makul görünen ama yanlış bir cevap üretmeye devam eder. Aslında hatanın gürültülü olması, mühendislikte istenen bir özelliktir.
- **Maliyet ve hız:** Bir XML dosyasındaki tek bir özniteliği *(attribute)* okumak için binlerce token harcamak, milisaniyeler süren bir işi saniyelere ve her çalıştırmada para ödenen bir işleme dönüştürür.
- **Denetlenebilirlik:** Betik versiyon kontrolünde durur, gözden geçirilir ve test edilir. Bir sohbet penceresinde verilen talimatın nasıl yorumlandığını ise sonradan denetlemek neredeyse imkansızdır.

Doğru yaklaşım, yapay zekayı **otomasyonu bir kez yazdırmak** için kullanmaktır. Model betiği yazar, biz gözden geçirip test ederiz ve betik **CI *(Continuous Integration)*** hattında her seferinde aynı şekilde çalışır. Örneğin;

```python
# coverage_gate.py - Cobertura raporundan line coverage oranını okur ve eşik kontrolü yapar
import sys
import xml.etree.ElementTree as ET

ESIK = float(sys.argv[2]) if len(sys.argv) > 2 else 80.0
kok = ET.parse(sys.argv[1]).getroot()
oran = float(kok.attrib["line-rate"]) * 100

print(f"Line coverage: %{oran:.1f} (eşik: %{ESIK})")
if oran < ESIK:
    sys.exit(1)  # CI adımını başarısız say
```

Aynı durum günlük geliştirme pratiklerinde de sıkça karşımıza çıkar. Ajana her seferinde *"kodu formatla"* veya *"isimlendirme kurallarına uyulmuş mu kontrol et"* demek yerine bu işler `dotnet format`, Prettier gibi formatlayıcılara ve Roslyn analyzer'ları, ESLint gibi statik analiz kurallarına bırakılmalıdır. **Conventional Commits** kullanılan bir repoda sürüm notlarını her seferinde modele yazdırmak yerine commit geçmişinden **changelog** üreten araçlar kullanılabilir. Birçok kodlama ajanı, belirli olaylarda *(örneğin bir dosya düzenlendikten sonra)* otomatik olarak komut çalıştıran **hook** mekanizmaları da sunar. Böylece formatlama veya lint kontrolü modelin hatırlamasına değil, deterministik bir komuta bağlanır.

| **Modele bırakılmalı** | **Koda / araca bırakılmalı** |
| :--- | :--- |
| Yapılandırılmamış veya belirsiz girdiler *(müşteri talebinden gereksinim çıkarmak)* | Formatı belli veriden değer okumak *(XML, JSON, CSV)* |
| Yargı gerektiren kararlar *(bu hata mesajı kullanıcı için anlaşılır mı?)* | Eşik ve kural kontrolleri *(coverage, lint, isimlendirme)* |
| Tek seferlik keşif soruları | Haftalık, günlük veya her commit'te tekrarlanan işler |
| Otomasyon betiğinin kendisini yazmak | O betiği her seferinde çalıştırmak |

> Bir işi üçüncü kez modele yaptırıyorsak ve girdinin yapısı her seferinde aynıysa, o iş artık bir betik olmayı hak ediyordur.

## Bağlamı *(Context)* gereksiz doldurmak *(Haystack Prompting)*

Gereksiz her token finansal karşılığı olan bir maliyet oluşturur. Bu nedenle bağlamı *(context)* doldururken yalnızca gerekli bilgileri eklemek önemlidir. Ancak mesele yalnızca para değildir. Bağlam penceresindeki her token modelin dikkati için diğerleriyle yarışır. Uzun ve ilgisiz içerikle dolu bir bağlamda modelin kritik ayrıntıyı gözden kaçırma ihtimali artar, cevap kalitesi düşer ve yanıt süresi uzar. Yani daha çok bağlam *(context)* her zaman daha iyi sonuç anlamına gelmez.

Sistemdeki servislerden birisinin timeout değerlerini incelediğimizi düşünelim. Gün boyu üretilen devasa log dosyasını modelin sohbet penceresine ekleyip analiz etmesini istemek bir çözüm gibi görünse de bağlamın binlerce ilgisiz satırla dolmasına sebebiyet verir. Bunun yerine önce ilgili servisin kimliğini, zaman aralığını ve beklenen davranışın ne olduğunu belirleyip yalnızca bunlarla ilgili logları modele sunmak çok daha verimli bir yaklaşımdır. Bu ön filtreleme işinin kendisi de çoğu zaman basit bir komutla yapılabilir. Örneğin,

```bash
# Yalnızca payment-service'e ait, 14:00-15:00 arasındaki timeout kayıtları
jq -c 'select(.service=="payment-service"
              and .timestamp >= "2026-11-29T14:00"
              and .timestamp <  "2026-11-29T15:00"
              and (.message | test("timeout"; "i")))' app.log > timeout-ozet.log
```

Böylece model yüz binlerce satır yerine birkaç düzine anlamlı kayıt ve net bir soruyla çalışır: *"payment-service'in HttpClient timeout değeri 30 saniye. 14:00-15:00 arasında bu kayıtlarda görülen timeout'ların ortak noktası nedir?"*

Bağlamın gereksiz yere şişmesine yol açan diğer yaygın alışkanlıkları şöyle sıralayabiliriz;

- **Tüm dosyayı veya dökümanı yapıştırmak:** İki bin satırlık bir sınıfın yalnızca bir metodu hakkında soru sorarken tüm dosyayı eklemek ya da seksen sayfalık bir API dokümanının tamamını yapıştırmak. Aslında sorunun ilgilendiği bölümü ve gerekiyorsa ilgili arayüz tanımlarını vermek de yeterli olabilir.
- **Tek bir oturumu her konu için kullanmak:** Sabah bir veritabanı migration'ı ile başlayan, öğlen bir CSS sorununa, akşam ise bir Docker yapılandırmasına geçen tek bir sohbet. Önceki konuların artıkları yeni konuyu kirletir ve model alakasız varsayımlar taşımaya başlar. Konu değiştiğinde yeni bir oturum açmak hem daha ucuz hem daha isabetlidir.
- **Ajanın kendisinin alabileceği bilgiyi elle taşımak:** Dosya okuyabilen, terminal komutu çalıştırabilen bir ajana test çıktısını, derleme hatasını veya dosya içeriğini kopyalayıp yapıştırmak. Ajan `dotnet test` komutunu kendisi çalıştırıp yalnızca başarısız testlere odaklanabilir veya `grep` ile ilgili satırları kendisi bulabilir. Modelin kendi toplayabileceği bağlamı elle derlemek hem emek hem token israfıdır.
- **Gereksiz araç tanımları yüklemek:** Bağlı her MCP sunucusunun araç tanımları da bağlama eklenir. O oturumda hiç kullanılmayacak onlarca aracın açık bırakılması, henüz ilk mesaj gönderilmeden bağlamın bir kısmını tüketir. Yalnızca o işte gereken sunucuları etkinleştirmek iyi bir pratiktir.
- **Üretilmiş dosyaları bağlama sokmak:** `bin/`, `obj/`, `node_modules/`, minify edilmiş JavaScript dosyaları, lock dosyaları veya büyük test verisi dosyaları. Çoğu araç bu tür dosyaları bağlam dışında tutmak için ignore veya hariç tutma *(exclusion)* ayarları sunar.

Özetle hedef, modele *"elimdeki her şey"* yerine *"bu soruyu cevaplamak için gereken en küçük ve en isabetli bilgi kümesini"* sunmak olmalıdır. Bu yaklaşım bağlam mühendisliği *(context engineering)* olarak da adlandırılır ve ilgili materyali vermek kadar, geri kalan bilginin nerede bulunduğunu modele göstermeyi de kapsar.

## Aynı talimatları tekrar yazmak *(Groundhog Day Prompting)*

Bir .NET projesinde çalıştığımızı ve ajanla her yeni oturuma şu cümlelerle başladığımızı düşünelim: *"Nullable reference types açık, asenkron metotlar Async son ekiyle bitsin, testleri xUnit ve FluentAssertions ile yaz, commit mesajlarında Conventional Commits formatını kullan, Domain katmanına altyapı bağımlılığı ekleme."* Bu cümleler aslında bir sohbet mesajı değil, projenin **konfigürasyonudur**. Her seferinde yeniden yazıldıklarında hem zaman kaybedilir hem de bir gün bir maddenin unutulmasıyla ajan farklı kurallara göre kod üretmeye başlar. Ekip içinde ise herkes kendi versiyonunu yazdığından tutarlılık kaybolur.

Değişmeyen talimatların kalıcı bir yerde durması gerekir. Kodlama ajanlarının çoğu repo kökündeki talimat dosyalarını *(CLAUDE.md, AGENTS.md, .github/copilot-instructions.md gibi)* her oturumda otomatik olarak okur. Bu dosyalar repoda versiyonlanır, pull request ile gözden geçirilir ve ekipteki herkes aynı kuralları paylaşır. Örneğin;

```markdown
# AGENTS.md
## Kodlama Kuralları
- Nullable reference types açık; `!` operatörü gerekçesiz kullanılmaz.
- Asenkron metotlar `Async` son ekiyle biter ve CancellationToken alır.
- Testler: xUnit + FluentAssertions, isimlendirme `Metot_Durum_BeklenenSonuc`.
- Domain katmanı yalnızca kendi içindeki tiplere bağımlıdır.
## Komutlar
- Derleme: `dotnet build -warnaserror`
- Test: `dotnet test --collect:"XPlat Code Coverage"`
```

Tekrar eden şey bir kural listesi değil de çok adımlı bir iş akışıysa *(örneğin "EF Core migration oluştur, adını kurala göre ver, üretilen SQL'i incele, geri alma senaryosunu test et")* bunu bir **skill** haline getirmek daha uygundur. Skill'ler, ajanın yalnızca ilgili olduğunda yüklediği `SKILL.md` dosyası içeren klasörlerdir ve böylece bağlamı da gereksiz yere doldurmazlar.

> Burada oluşabilecek ikincil bir anti-pattern'e dikkat etmek gerekir: Skill dosyalarını sıfırdan elle yazmak. Model, başka bir model için talimatın nasıl ifade edilmesi gerektiğini ve nelerin kafa karıştırdığını çoğu zaman bizden iyi bilir. Başarılı geçen bir oturumun sonunda ajandan yapılan işi bir skill'e dönüştürmesini istemek, ardından bu taslağı gözden geçirip test etmek ve gereksiz kısımlarını kaldırmak daha verimli bir yol olabilir

Son olarak talimat dosyalarının da birer kod olduğunu unutmamak gerekir. Şişkin, çelişkili ve güncelliğini yitirmiş bir `AGENTS.md` teknik borcun yeni bir biçimidir.

## Her iş için en ileri dil modelini kullanmak *(Gold-Plated Inference)*

Bir PR *(Pull Request)* açıklamasını özetlemek, JSON formatındaki bir konfigürasyonu YAML formatına çevirmek, commit mesajı önermek veya test metotlarının isimlerini bir kurala göre düzenlemek için en ileri modeli en yüksek düşünme *(reasoning effort)* seviyesinde çalıştırmak, mahalle bakkalına kamyonla gitmeye benzer. İş yapılır ama maliyet ve bekleme süresi gereksiz yere artar. Sağlayıcıların fiyat listelerine bakıldığında amiral gemisi modellerle en küçük modeller arasında token başına önemli fiyat farkları olduğu görülür. Uzun bağlamlı istemlerin ek maliyetleri ve yüksek düşünme seviyesinin ürettiği ek token'lar da hesaba katıldığında, gün boyu yapılan küçük işler ciddi bir faturaya dönüşebilir.

Doğru yaklaşım, işi güvenilir şekilde yapabilen en küçük modelle başlamak ve yalnızca başarısız olduğunda bir üst modele geçmektir. Aynı şekilde düşünme seviyesi de işin zorluğuna göre ayarlanmalıdır. Birçok kodlama ajanı alt ajanlara *(subagent)* farklı model atanmasına izin verir. Kod tabanında dosya arama veya özet çıkarma gibi işler küçük ve hızlı bir modele, mimari karar ve kritik kod değişiklikleri ise büyük bir modele bırakılabilir.

| **İşin Türü** | **Önerilen Model Sınıfı** |
| :--- | :--- |
| Format dönüşümü, commit mesajı, özetleme, basit test verisi üretimi | Küçük / hızlı model, düşük reasoning |
| Standart CRUD endpoint, bilinen kalıplara uygun refactoring, birim test yazımı | Orta sınıf model |
| Race condition analizi, gereksinimlerin net olmadığı legacy kod dönüşümü, mimari tasarım süreci | Büyük model, yüksek reasoning |

Bu anti-pattern'in tersi de bir hatadır. Örneğin çok iş parçacıklı bir sistemde ara sıra ortaya çıkan bir deadlock'u küçük bir modele çözdürmeye çalışıp beş kez yanlış yönlendirilmek, büyük modelin ilk denemede doğru teşhisi koymasından çok daha pahalıya patlayabilir. Burada belirleyici olan token fiyatı değil, **doğru sonuca ulaşmanın toplam maliyetidir** *(harcanan token'lar, geliştirici zamanı ve yanlış çözümün yol açacağı teknik borç dahil)*.

## Üretilen işin doğruluğunu aynı modele doğrulatmak *(Echo Chamber Review)*

Ajandan tarih aralıklarıyla çalışan bir fatura dönemi hesaplama fonksiyonu yazmasını istediğimizi düşünelim. Model fonksiyonu ve birim testlerini yazar, testler yeşil bayrak kaldırır. Ardından aynı oturumda *"Bu kod doğru mu, gözden kaçan bir durum var mı?"* diye sorarız ve cevap büyük ihtimalle *"Evet, kod uç durumları da kapsıyor"* şeklinde olur. Oysa fonksiyon 31 Ocak'tan bir ay sonrasını hesaplarken veya artık yıllarda 29 Şubat'ta hatalı sonuç üretiyor olabilir. Testler de aynı model tarafından, aynı varsayımlarla yazıldığı için bu durumları hiç denemez. Yani kod ve testi aynı kör noktayı paylaşır.

Dil modellerinin kendi ürettikleri çıktıları daha olumlu değerlendirme eğiliminde olduğunu gösteren *(self-preference bias)* araştırmalar mevcuttur. Bunun ötesinde aynı oturumdaki gözden geçirme, orijinal işin yapıldığı bağlamı, varsayımları ve yanlış anlamaları olduğu gibi devralır. Bu durum bir geliştiricinin kendi yazdığı kodu kendisinin onaylamasından farksızdır ve kod gözden geçirme *(code review)* süreçlerini neden başka bir kişiye yaptırdığımızı hatırlatır.

Bunun yerine aşağıdaki yaklaşımlar tercih edilebilir.

- Gözden geçirmeyi **yeni ve temiz bir oturum-session başlatılarak** yaptırmak veya mümkünse **farklı bir modele, hatta farklı bir sağlayıcının modeline** yaptırmak.
- Testleri ve üretim kodunu ayrı bağlamlarda ürettirmek. Örneğin önce gereksinimlerden yola çıkarak test senaryolarını yazdırıp insan onayından geçirmek, kodu daha sonra ayrı bir oturumda yazdırmak.
- Doğrulanabilir iddiaları modele sormak yerine gerçekten doğrulamak. Testleri çalıştırmak, önerilen paketin gerçekten var olup olmadığını paket kaynağından kontrol etmek, referans verilen dokümantasyon linklerine tıklamak.
- Testlerin kalitesini nesnel araçlarla ölçmek. **Mutation testing** araçları *(Stryker.NET, PIT gibi)* koda bilinçli hatalar ekleyerek testlerin bunları yakalayıp yakalamadığını gösterir ve *"testler yeşil ama hiçbir şeyi test etmiyor"* durumunu ortaya çıkarır.

> Burada amaç yapay zekaya güvenmemek değil, yazılım mühendisliğinin yapay zeka öncesinde de geçerli olan temel ilkesini korumaktır; **Bir işi yapan ile o işi onaylayan aynı göz olmamalıdır.**

## Ajanın kişisel bilgisayara bağımlı olması *(Laptop Lock-in)*

Akşam saatlerinde kodlama ajanına yerel terminalden bir görev verdiğimizi düşünelim. Projedeki bağımlılıkları güncellemek, kırılan derleme hatalarını düzeltmek ve kırk dosyaya yayılmış bir namespace isim değişikliğini yapmak. Bilgisayar bir süre sonra uyku moduna geçer veya dizüstü bilgisayarı kapatıp evden çıkarız ve iş yarıda kalır. Ya da ajan çalışırken makineyi kullanmaya devam ettiğimizde dosya kilitleri, aynı branch üzerinde çakışan değişiklikler ve meşgul edilen sistem kaynakları birbirine karışır. Kısacası ajanın üretkenliği masamızda oturduğumuz süreyle sınırlı kalır.

Bugün birçok araç kodlama ajanlarını **bulut ortamında** çalıştırmaya imkan tanır. Claude Code ve Codex'in web üzerindeki bulut oturumları veya bir issue'nun GitHub Copilot coding agent'a atanması bu yaklaşıma örnek gösterilebilir. Görev telefondan bile başlatılabilir, ajan izole bir ortamda repoyu klonlayıp çalışır ve sonucu bir branch veya pull request olarak bırakır. Biz de uygun olduğumuzda değişiklikleri inceleriz. Bu model aynı anda birbirinden bağımsız birden fazla görevin paralel yürütülmesine de imkan tanır ve yerel geliştirme ortamının deneme amaçlı değişikliklerle kirlenmesini engeller. Belirli aralıklarla tekrar eden işler *(örneğin her pazartesi bağımlılık güvenlik taramasının yapılıp özet rapor çıkarılması)* için zamanlanmış görevler de kullanılabilir.

Elbette bu yaklaşımda da dikkat edilmesi gereken tarafları vardır;

- Bulut ortamı kurum içi ağdaki servislere, yerel veritabanlarına veya VPN arkasındaki kaynaklara erişemeyebilir. Bu nedenle görevlerin bu ortamda derlenip test edilebilir şekilde tanımlanması gerekir.
- Ajana verilen repo ve gizli anahtar *(secret)* erişimleri en az yetki prensibine göre sınırlandırılmalıdır *(bkz. [Bölüm 19](chapter-19.md#top))*.
- Bazı özellikler önizleme aşamasındadır veya kullanılan abonelik planına bağlıdır.
- İşin buluta taşınması gözden geçirme sorumluluğunu ortadan kaldırmaz. Telefondan onaylanıp incelenmeden birleştirilen pull request'ler, insanın döngüde yalnızca göstermelik olarak yer aldığı *(human-in-the-loop theater)* bir sürece dönüşür.

## Bu Bölümden Çıkarılacak Dersler

- Girdisinin yapısı her seferinde aynı olan tekrarlayan işler modele değil, modelin bir kez yazdığı ve bizim test ettiğimiz betiklere bırakılmalıdır.
- Bağlama eklenen her ilgisiz satır hem maliyeti artırır hem de modelin dikkatini dağıtır. Bağlamı hazırlamadan önce filtrelemek gerekir.
- Değişmeyen talimatlar versiyonlanan talimat dosyalarına, tekrar eden iş akışları skill'lere taşınmalıdır. Bu dosyalar da bakım gerektiren birer koddur.
- Model seçimi işin zorluğuna göre yapılmalıdır. Her iş için en büyük model israftır, zor bir iş için küçük model ise daha pahalıya patlayabilir.
- Bir işi yapan ile onaylayan aynı göz olmamalıdır. Gözden geçirme yeni bir oturumda, farklı bir modelle ya da nesnel araçlarla yapılmalıdır.
- İşin bulut ortamına taşınması gözden geçirme sorumluluğunu ortadan kaldırmaz.

## Alıştırmalar

**Alıştırma 1 - Anti-pattern'i tanımak:** Aşağıdaki durumların her birinde hangi anti-pattern'in yaşandığını ve bunun yerine ne yapılması gerektiğini belirtmeye çalışın.

- Her sabah ajana CI raporundaki başarısız test sayısını okutup bir özet hazırlatmak
- Bir metodun neden yavaş çalıştığını sormak için beş bin satırlık bir sınıfı ve tüm log dosyasını sohbete eklemek
- Ajanın yazdığı bir fonksiyonu aynı oturumda yine aynı ajana *"doğru mu?"* diye sormak
- Commit mesajı yazdırmak için en büyük modeli en yüksek düşünme seviyesinde kullanmak
- Her yeni oturuma proje kurallarını aynı paragrafı yapıştırarak başlamak

**Alıştırma 2 - Betik mi, prompt mu?:** Bölümdeki `coverage_gate.py` betiğine benzer şekilde, dönem projenizde sürekli tekrarlanan ve girdisi yapılandırılmış bir işi seçin. Bu işi önce üç kez ajana yaptırın ve sonuçları kaydedin. Ardından ajana işi yapan bir betik yazdırın, betiği test edin ve iki yaklaşımı tutarlılık, süre ve maliyet açısından karşılaştırın.

**Alıştırma 3 - Echo Chamber'dan çıkmak:** Ajana bir tarih aralığı hesaplaması yapan fonksiyonu ve testlerini yazdırın ve aynı oturumda kodu gözden geçirmesini isteyin. Ardından aynı kodu yeni bir oturumda ya da farklı bir modelle gözden geçirtin. İki gözden geçirme arasında bulunan sorunlar açısından fark var mı? Testlerin gücünü bir mutation testing aracıyla ölçmeyi deneyin.

**Alıştırma 4 - Kendi talimat dosyanız:** Dönem projeniz için bölümdeki örneğe benzer bir `AGENTS.md` dosyası yazın. Her oturumda tekrar ettiğiniz talimatları buraya taşıyın ve bir hafta boyunca bu dosyayla çalışın. Hafta sonunda dosyaya eklemeniz ya da çıkarmanız gereken kuralların neler olabileceğini bulmaya çalışın.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 19: Yapay Zeka Destekli Yazılım Geliştirmede Güvenlik](chapter-19.md#top) | [İçindekiler](README.md#top) | [Bölüm 21: Spec-Driven Development ve Context Engineering](chapter-21.md#top) |
<!-- nav:bottom:end -->
