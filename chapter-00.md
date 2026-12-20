<a id="top"></a>

# Bölüm 00: Klasik Yazılım Geliştirme Yaşam Döngüsü (SDLC) ve Temel Enstrümanları

<!-- nav:top:start -->
[İçindekiler](README.md#top) · [Bölüm 01 ->](chapter-01.md#top)
<!-- nav:top:end -->

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- SDLC aşamalarını ve **Waterfall**, **V-Model**, **Spiral** ile **Agile** modelleri arasındaki farkları **açıklayabilmeli**,
- **Scrum**, **Kanban** ve **SAFe** yaklaşımlarının hangi ekip ve kurum yapılarına uygun olduğunu **karşılaştırabilmeli**,
- Bir özellik için **user story**, `Given-When-Then` formatında kabul kriteri ve fonksiyonel olmayan gereksinimler *(NFR)* **yazabilmeli**,
- `CI/CD`, DevSecOps, regülasyon ve SRE *(Site Reliability Engineering)* pratiklerinin bir özelliğin *(feature)* üretim ortamına çıkış yolculuğundaki yerini **açıklayabilmeli**,
- Yapay zekanın SDLC aşamalarına katkılarını ve getirdiği riskleri **eşleştirebilmeliyiz**.

**Ön koşullar:** Yok. Bu bölüm, dersin geri kalanında atıfta bulunacağımız ortak zemini oluşturur.

Yapay zeka araçları kod yazma hızını ciddi şekilde artırdı ancak bir yazılım ürününün hayata geçmesi kod yazmaktan çok daha fazlasıdır. Gereksinimin doğru anlaşılması, mimari kararların belgelenmesi, test edilmesi, güvenli şekilde canlıya alınması, regülasyonlara uyulması ve yıllarca işletilmesi gerekir. Bu bölümde, dersin geri kalanında sıkça atıfta bulunacağımız **klasik yazılım geliştirme yaşam döngüsünü *(Software Development Life Cycle - SDLC)*** ve bu döngüyü taşıyan temel enstrümanları kuş bakışı ele alıyoruz. Her konu başlı başına bir kitap konusu olduğundan amaç derinlemesine anlatım değil, bir harita çıkarmaktır. Anlatımı canlı tutmak için konuları **finans**, **otomotiv** ve **telekomünikasyon** sektörlerinden senaryolar üzerinden işleyeceğiz.

- [SDLC Nedir?](#sdlc-nedir)
- [SDLC Modelleri](#sdlc-modelleri)
- [Agile Metodolojiler](#agile-metodolojiler)
- [Gereksinim Mühendisliği](#gereksinim-mühendisliği-requirements-engineering)
- [Mimari ve Tasarım](#mimari-ve-tasarım)
- [Test Süreçleri ve Kalite Güvence](#test-süreçleri-ve-kalite-güvence)
- [DevOps, CI/CD ve Sürüm Yönetimi](#devops-cicd-ve-sürüm-yönetimi)
- [DevSecOps ve Güvenlik](#devsecops-ve-güvenlik)
- [Regülasyon ve Uyum](#regülasyon-ve-uyum)
- [Operasyon, Bakım ve SRE](#operasyon-bakım-ve-sre)
- [Proje Yönetimi, Tahminleme ve Metrikler](#proje-yönetimi-tahminleme-ve-metrikler)
- [Uçtan Uca: Bir Özelliğin Yolculuğu](#uçtan-uca-bir-özelliğin-yolculuğu)
- [Yapay Zeka Bu Döngünün Neresine Dokunuyor?](#yapay-zeka-bu-döngünün-neresine-dokunuyor)
- [Bu Bölümden Çıkarılacak Dersler](#bu-bölümden-çıkarılacak-dersler)
- [Alıştırmalar](#alıştırmalar)
- [İleri Okuma Haritası](#ileri-okuma-haritasi)

## SDLC Nedir?

SDLC, bir yazılımın fikir aşamasından emekliye ayrılmasına kadar geçirdiği aşamaları ve bu aşamalarda yapılan işleri tanımlayan çerçevedir *(Framework)*. Modeller *(Waterfall, Scrum vb.)* bu aşamaların hangi sırayla, hangi sıklıkla ve hangi büyüklükte işletileceğini belirlerler. Aşamaların kendisi ise hemen her modelde benzerdir. SDLC aşamalarını aşağıdaki çizelgeyle özetleyebiliriz.

![day00_00](./images/day00_00.png)

| **Aşama** | **Temel Soru** | **Tipik Çıktılar** |
| --- | --- | --- |
| **Planlama** | Bu işi neden ve hangi kısıtlarla yapıyoruz? | İş vakası *(business case)*, bütçe, yol haritası, risk listesi |
| **Gereksinim** | Ne yapılmalı, ne kadar iyi yapılmalı? | User story'ler, kabul kriterleri, fonksiyonel olmayan gereksinimler |
| **Tasarım** | Nasıl inşa edeceğiz? | Mimari diyagramlar, ADR *(Architecture Decision Record)*'lar, API sözleşmeleri, veri modeli |
| **Geliştirme** | Kodu neyle, nasıl yazıyoruz? | Kaynak kod, birim testler *(unit tests)*, code review kayıtları |
| **Test** | Doğru şeyi doğru yaptık mı? | Test raporları, hata kayıtları *(bug report, error logs)*, kabul onayı *(acceptance)* |
| **Dağıtım** | Canlı ortamlara nasıl güvenli bir şekilde çıkarız? | Sürüm notları, pipeline çıktıları, geri alma planı *(rollback plan)* |
| **Operasyon ve Bakım** | Sistem sağlıklı mı, nasıl evrilecek? | Dashboard'lar, alarmlar, olay *(incident)* raporları |
| **Emeklilik** | Sistemi güvenli bir şekilde nasıl kapatırız? | Veri taşıma planı *(data migration plan)*, arşiv, kapanış raporu |

> Bir yazılımın toplam maliyetinin büyük kısmı genellikle geliştirme safhasında değil **bakım ve operasyonda** harcanır. Bu nedenle ilk sürümü hızlı çıkarmak kadar, sonradan değiştirilebilir ve işletilebilir olmasını sağlamak da önemlidir.

## SDLC Modelleri

SDLC *(Software Development Life Cycle)* birkaç farklı şekilde ele alınabilir. En bilinen ve popüler olanları aşağıdaki sıralamaktayız.

### Waterfall *(Şelale)*

Aşamaların sırayla ve bir kez işletildiği modeldir. Bir aşama bitmeden itersasyondaki bir sonraki aşamaya geçilmez. Gereksinimlerin baştan net ve değişmez olduğu veya değişikliğin maliyetinin yüksek olduğu ve sözleşmeye bağlı projelerde hala tercih edilen yöntemdir.

> **Bir not:** Modelin kaynağı olarak gösterilen Winston Royce'un 1970 tarihli makalesi aslında bu katı sıralı yaklaşımın riskli olduğunu söyler ve geri besleme döngüleri önerir.

### V-Model

Waterfall'un, her geliştirme aşamasının karşısına bir doğrulama *(verification)* ve geçerlilik kontrolü *(validation)* adımı ekleyen bir uzantısı olarak düşünülebilir. Emniyet kritik *(safety-critical)* sektörlerde, örneğin otomotiv ve havacılıkta standartların temel aldığı modeldir.

![day00_01](./images/day00_01.png)

Otomotiv sektöründen basit bir senaryo verebiliriz. Bir otomotiv tedarikçisi, araçların acil fren asistanı *(AEB)* için ECU yazılımı geliştirmekte. Burada hatalı bir frenleme kararı can kaybına yol açabileceği için gereksinimler **ISO 26262** kapsamında belirli risk sınıflarına *(ASIL A-D)* ayrılıyor. Her gereksinimin hangi tasarım öğesine, hangi koda ve hangi teste karşılık geldiği **izlenebilirlik matrisi *(traceability matrix)*** ile kanıtlanmak zorundadır. Bu yapı **V-Model**'in sol ve sağ kollarını birbirine bağlayan yatay oklarla birebir örtüşmelidir. Süreç olgunluğu ise üretici firmalar tarafından **Automotive SPICE *(ASPICE)*** denetimleriyle ölçülür.

//TODO: Traceability matrix örneği ekleyebiliriz

### Spiral ve Iterative/Incremental Modeller

**Spiral model** *(Barry Boehm, 1988)* projeyi tekrar eden iterasyonlar halinde ilerletir ve her iterasyon merkezine **risk analizini** koyar. Belirsizliği yüksek, büyük ölçekli projeler için daha uygun bir yaklaşımdır. **Iterative/Incremental** yaklaşımlar ise ürünü küçük parçalar halinde, her iterasyonda çalışan bir sürüm üreterek büyütür. Agile metodolojiler bu fikrin olgunlaşmış halidir.

| **Model** | **Değişime Uyum** | **Dokümantasyon** | **Erken Geri Bildirim** | **Tipik Kullanım** |
| --- | --- | --- | --- | --- |
| **Waterfall** | Düşük | Yoğun | Yok | Sabit kapsamlı, sözleşmeli projeler |
| **V-Model** | Düşük | Çok yoğun | Az | Emniyet kritik sistemler *(otomotiv, havacılık, medikal)* |
| **Spiral** | Orta | Orta-Yoğun | Orta | Yüksek riskli, büyük ölçekli projeler |
| **Iterative/Incremental** | Yüksek | Orta | Var | Ürün geliştirme |
| ***Agile *(Scrum, Kanban)*** | Çok yüksek | Yeterli kadar | Sürekli | Belirsizliğin yüksek olduğu dijital ürünler |

Gerçek hayatta senaryolarında saf bir model bulmak oldukça nadirdir. Örneğin otomotivde araç içi bilgi-eğlence *(infotainment)* yazılımı Scrum metodolojisi ile geliştirilirken aynı araçtaki fren yazılımı V-Model ile geliştirilebilir. Hatta ikisi birleştirilip "Agile within V" gibi hibrit yaklaşımlar dakullanılabilir.

## Agile Metodolojiler

2001 yılında yayınlanan **Agile Manifesto** dört değer üzerine kurulmuştur. Buna göre,

- *Bireyler ve etkileşimler* süreç ve araçlardan,
- *çalışan yazılım* kapsamlı dokümantasyondan,
- *müşteri ile iş birliği* sözleşme pazarlıklarından,
- *değişime yanıt vermek* bir plana bağlı kalmaktan

daha önemlidir. Bu ifadelerde sağdaki kavramlar değersiz değildir ama asıl öncelik soldaki ifadelerdir.

### Scrum

Sabit uzunlukta *(genellikle 2 hafta)* **sprint**'ler ile ilerleyen, rolleri *(Product Owner, Scrum Master, Developers)*, etkinlikleri *(daily Scrum, Sprint Planning, Sprint Review, Retrospective)* ve çıktıları tanımlanmış bir çerçevedir *(Framework)*. Kabaca aşağıdaki diagramda olduğu gibi özetleyebiliriz *(Bu konu ders sırasında gerçek tecrübelerle birlikte artı ve eksileriyle aktarılır)*

![day00_02](./images/day00_02.png)

### Kanban

Bu pratik sprint yerine **sürekli akışı** kavramını esas alır. İşler bir pano üzerinde sütunlar arasında ilerler ve her sütun için **WIP *(Work In Progress)* limiti** belirlenir. Amaç darboğazları daha görünür kılmak ve **çevrim süresini *(cycle time)*** kısaltmaktır. Destek, operasyon ve bakım ekipleri için oldukça uygun bir metodolojidir. Örnek olarak şöyle bir tablo gösterebiliriz. *(Parantez içerisindeki sayılar WIP limitleridir)*

| Backlog | Analiz (2) | Geliştirme (3) | Test (2) | Dağıtıma Hazır (1) | Üretimde () |
|---------|------------|---------------|----------|-------------------|-------------|
| [TKT-41] | [TKT-37] | [TKT-33] | [TKT-30] | [TKT-28] | [TKT-25] |
| [TKT-42] | [TKT-38] | [TKT-34] | | [TKT-29] | |
| [TKT-43] | | [TKT-35] | | | |

//TODO: Daha gerçekçi bir Kanban tablosu örneği ekleyebiliriz

### Ölçeklenmiş Agile: SAFe *(Scaled Agile Framework)* ve Benzerleri

Tek bir Scrum takımı genellikle 5-10 kişiyle iyi randıman verir. Onlarca takımın aynı ürün üzerinde çalıştığı kurumlarda ise **SAFe *(Scaled Agile Framework)***, **LeSS** veya **Spotify modeli** *(squad, tribe, chapter)* gibi ölçekleme yaklaşımları daha kullanılır. SAFe'de takımlar **Agile Release Train *(ART)*** adı verilen gruplar halinde, 8-12 haftalık **Program Increment *(PI)*** planlamalarıyla senkronize edilirler.

Telekom sektöründen bir örnek vermeye çalışalım. Bir mobil operatör, müşterilerin tarifelerini mobil uygulamadan değiştirebileceği bir özellik geliştiriyor olsun. Uygulama ekibi Scrum ile 2 haftalık sprintlerde ilerlemekte. Yeni eklenecek özellikler faturalama, CRM, provizyon ve kampanya yönetimi gibi farklı ekiplerin sistemlerine dokunuyor. Bu ekipler aynı ART içinde PI planlamasına katılarak bağımlılıkları en baştan görünür hale getirebilirler. Üretim ortamındaki şikayetlerle ilgilenen ikinci seviye destek ekipleri ise Kanban ile çalışmaktadır. Böylece aynı kurum içinde üç farklı yöntem bir arada yaşayabilir. *(Şirketten güncel örnek verebiliriz)*

## Gereksinim Mühendisliği *(Requirements Engineering)*

Projelerin başarısız olma nedenleri arasında en sık rastlananlardan biri yanlış veya eksik anlaşılmış gereksinimlerdir bir başka deyişle müşteri ihtiyaçlarıdır. Gereksinimler iki ana grupta değerlendirilebilir.

- **Fonksiyonel gereksinimler:** Sistemin **ne yapacağı** sorusu ile ilgilenir. *"Kullanıcı IBAN ile para transferi yapabilmelidir."* gibi.
- **Fonksiyonel olmayan gereksinimler *(NFR - Non-Functional Requirements)*:** Sistemin **ne kadar iyi** yapacağı sorusu ile ilgilenir. Performans, güvenlik, erişilebilirlik, ölçeklenebilirlik gibi kalite özelliklerini kapsar. Örneğin **ISO/IEC 25010** standardı bu özellikleri sınıflandıran yaygın bir referanstır.

Agile ekiplerde fonksiyonel gereksinimler genellikle **user story** olarak yazılır ve **kabul kriterleri** ile netleştirilir. Kabul kriterleri için **Given-When-Then** kalıbı *(BDD - Behavior Driven Development)* sıklıkla kullanılır. İyi bir user story'nin özellikleri **INVEST** kısaltmasıyla da özetlenir; *Independent, Negotiable, Valuable, Estimable, Small, Testable*. Yani bir user story, bağımsız, tartışılabilir, değer yaratan, maliyeti tahmin edilebilir, olabildiğince küçük ve test edilebilir olmalıdır.

> **Finans alanından örnek bir senaryo verelim.** Bir bankanın mobil uygulamasına 7/24 anlık para transferi özelliği ekleniyor.
>
> **User Story:** *Bir bireysel müşteri olarak, mesai saati dışında da başka bankadaki bir hesaba anında para gönderebilmek istiyorum, böylece acil ödemelerimi bekletmeden yapabilirim.*
>
> **Kabul Kriteri:** Müşterinin hesabında 1.000 TL bakiye vardır *(Given)*. 250 TL'lik transfer talimatı onaylanır *(When)*. Bakiye 750 TL olur ve transfer yapılan bankadan onay en geç 3 saniye içinde döner *(Then)*.
>
> **NFR örnekleri:** İşlemlerin %99'u 2 saniyenin altında tamamlanmalıdır *(performans)*. Servis aylık %99.95 oranında erişilebilir olmalıdır *(erişilebilirlik)*. Belirli tutar üzerindeki transferlerde ek doğrulama istenmelidir *(güvenlik)*. İşlem kayıtları mevzuatın öngördüğü süre boyunca saklanmalıdır *(uyum)*.

NFR'lar çoğu zaman unutulur veya nasılsa olur diye geçiştirilebilirler. Oysa mimari kararları asıl şekillendiren onlardır. On kullanıcıya hizmet eden bir sistemle saniyede 10.000 işlem yapan bir sistem aynı fonksiyonu sunsa dahi tamamen farklı mimarilere sahip olurlar.

## Mimari ve Tasarım

Mimari, sonradan değiştirilmesi pahalı olan kararlar bütünüdür. Mimari stiller *(katmanlı, mikroservis, event-driven vb.)* ve karşılaştırmaları [Bölüm 07](chapter-07.md#top)'de, dağıtık sistem desenleri ise [Bölüm 08](chapter-08.md#top)'de kısaca ele alımaktadır. Şu an için iki önemli enstrümana odaklanmak yeterlidir.

### C4 Model ile Görselleştirme

Simon Brown'ın önerdiği **C4 Model**, mimariyi dört yakınlaştırma seviyesinde anlatır.

- **Context** *(sistem ve çevresi)*
- **Container** *(uygulamalar, veritabanları)*
- **Component** *(container içindeki modüller)*
- **Code** *(kaynak kodu seviyesinde detaylar)*

Farklı paydaşlara farklı seviyeler gösterilir. Örneğin yöneticilere Context, geliştiricilere Component seviyesi gösterilir. Aşağıdaki görselde anlık para transferi senaryosunun **Context** seviyesindeki bir diyagramı örnek olarak gösterilmektedir.

![day00_03](./images/day00_03.png)

### Mimari Karar Kayıtları *(ADR)*

Önemli ve geri dönülmesi zor kararlar **ADR** olarak belgelenirler. Tipik bir ADR **bağlam *(context)***, **karar *(decision)***, **değerlendirilen alternatifler** ve **sonuçlar *(consequences)*** bölümlerinden oluşur. Örneğin *"ADR-007: Transfer talimatları için senkron REST yerine mesaj kuyruğu kullanılacak, çünkü karşı banka altyapısının yanıt süresi değişkendir ve geçici kesintilerde talimat kaybı kabul edilemez."* gibi. ADR belgeleri [Bölüm 07](chapter-07.md#top)'de uygulamalı olarak ele alınmaktadır.

## Test Süreçleri ve Kalite Güvence

Kalite güvence *(QA - Quality Assurance)* sadece test etmek anlamına gelmez. Hataların oluşmasını önleyen süreçlerin tamamı olarak düşünülmelidir *(code review, statik analiz, standartlar, eğitim vs)*. Test ise bu sürecin hataları **bulmaya** yönelik parçasıdır. Birçok test türü vardır. Test piramidi, hangi tür testten ne kadar yazılması gerektiğine dair karar vermeyi kolaylaştıran yaygın rehberlerden birisidir.

![day00_04](./images/day00_04.png)

| **Test Türü** | **Amaç** | **Örnek** |
| --- | --- | --- |
| **Birim *(Unit)*** | Tek bir fonksiyon veya sınıfın doğruluğu | Komisyon hesaplama fonksiyonu |
| **Entegrasyon** | Bileşenlerin birlikte çalışması | Servis ile veritabanı arasındaki etkileşim |
| **Sözleşme *(Contract)*** | Servisler arası API uyumluluğu | Mobil uygulama ile backend API sözleşmesi |
| **Uçtan Uca *(E2E)*** | Kullanıcı akışının bütünü | Girişten transfer onayına kadar tüm akış |
| **Performans / Yük** | NFR'ların doğrulanması | Saniyede 5.000 transfer altında yanıt süresi |
| **Güvenlik *(Penetration)*** | Açıkların tespiti | Yetkisiz hesaba erişim denemeleri |
| **Kabul *(UAT)*** | İş biriminin onayı | Operasyon ekibinin senaryoları denemesi |
| **Regresyon** | Yeni değişikliğin eskiyi bozmadığının kontrolü | Her sürümde otomatik koşan test seti |

Testler genellikle farklı ortamlarda koşar. **Development -> Test/QA -> Staging *(Pre-Prod)* -> Production** en sık karşılaştığımız hatlardan birisidir. Staging ortamının canlıya olabildiğince benzer olması, "bende çalışıyordu" sorununu azaltır. Otomotive sektöründen bir senaryo düşünelim. Acil fren asistanı yazılımını her değişiklikte gerçek bir araçla test etmek hem pahalı hem de tehlikelidir. Bu nedenle test süreci kademeli ilerler. **MIL *(Model-in-the-Loop)*** ile algoritma simülasyon modelinde, **SIL *(Software-in-the-Loop)*** ile üretilen kod bilgisayar ortamında, **HIL *(Hardware-in-the-Loop)*** ile gerçek ECU donanımı sanal araç ve sensör simülatörüne bağlanarak test edilir. Ancak bu aşamaların hepsi geçildikten sonra test pistinde gerçek araç testlerine geçilir. Bu yapı test piramidinin donanım dünyasındaki karşılığıdır.

Testin detayları ve **TDD *(Test Driven Development)*** yaklaşımı [Bölüm 06](chapter-06.md#top)'da, statik kod analizi ise [Bölüm 05](chapter-05.md#top)'te ele alınmaktadır.

## DevOps, CI/CD ve Sürüm Yönetimi

**DevOps**, geliştirme *(Dev)* ve operasyon *(Ops)* ekipleri arasındaki bürokratik duvarı kaldırmayı ama daha önemlisi güçlü araçlarla otomatize etmeyi hedefleyen bir kültür ve pratikler bütünüdür. Merkezinde **CI/CD *(Continuous Integration / Continuous Delivery)*** hattı yer alır.

- **Continuous Integration *(CI)*:** Her kod değişikliğinin sık sık ana dala *(main/master branch)* birleştirilmesi, otomatik olarak derlenip test edilmesi sürecidir.
- **Continuous Delivery *(CD)*:** Her başarılı değişikliğin her an üretim ortamına çıkabilecek durumda olmasının sağlandığı aşamadır *(canlıya çıkış bir onayla tetiklenir)*.
- **Continuous Deployment *(CD)*:** Başarılı her değişikliğin insan onayı olmadan otomatik olarak üretim ortamına çıkması sürecidir.

![day00_5](./images/day00_05.png)

Bu yaklaşımda müfredat sırasında da göreceğimiz üzere branch stratejisi ve sürüm yönetimi kritik öneme sahiptir. Birkaç popüler branch stratejisi vardır. Örneğin *GitFlow* uzun ömürlü `develop`, `release` ve `hotfix` dallarıyla planlı sürümlere daha uygundur. *Trunk-Based Development*, kısa ömürlü dallar ve ana dala günde birkaç kez birleştirme esasına dayanırken tamamlanmamış özellikler **feature flag**'ler ile gizlenir. Sürüm numaralandırmada çoğunlukla **Semantic Versioning** *(MAJOR.MINOR.PATCH)* kullanılır.

Günümüzün birçok popüler uygulaması son derece kalabalık geliştirici ekiplerine, büyük kod tabanlarına ve hibrit teknolojilerin bir arada kullanıldığı ortamlara sahiptir. Uygun branch stratejisine bağlık olarak bir `CI/CD` hattının tesisi de çok önemli olmakla birlikte üretime ortamı geçiş süreçleri de dikkatle yönetilmelidir. Genel olarak birkaç dağıtım stratejisi öne çıkar.

**Dağıtım stratejileri:**

| **Strateji** | **Nasıl Çalışır?** | **Avantajı** |
| --- | --- | --- |
| **Blue-Green** | İki özdeş ortam söz konusudur. Yeni bir sürüm çıktığında trafik buraya tek seferde yönlendirilir. | Anında geri dönüş sağlanabilir |
| **Canary** | Yeni sürüm önce küçük bir kullanıcı kesimine açılır, ardından kademeli olarak tüm kullanıcı kümesine yaygınlaştırılabilir. | Riskin kademeli yayılması mümkündür |
| **Rolling** | Sunucular sırayla güncellenir, her seferinde bir kısmı güncellenir. | Ek altyapı gerektirmez |
| **Feature Flag** | Kod canlıdadır ama özellik bir anahtarla açılıp kapatılır. | Dağıtım *(deployment)* ile yayınlamayı *(release)* birbirinden ayırır |

Yine telekom sektöründen bir örnek verelim. Bir gsm operatörü, faturalama motorunda yeni bir indirim hesaplama algoritmasını canlıya alıyor olsun. Yirmi milyon abonenin faturasını etkileyebilecek bir hatanın maliyeti çok yüksek olur. Yeni sürüm önce **canary** olarak çalışanlara ait hatlara, sonra abonelerin %1'ine, ardından %10'una açılır. Her aşamada fatura tutarlarının eski algoritma ile karşılaştırması otomatik olarak yapılır *(shadow/parallel run)*. Sapma belirli bir eşiği aşarsa **feature flag** kapatılır ve sistem saniyeler içinde eski davranış şeklinde dönülebilir.

> Otomotivde ise benzer kavram **OTA *(Over-The-Air)*** güncellemeleri olarak karşımıza çıkar. Araçlara uzaktan yazılım güncellemesi yapılması, **[UNECE R156](https://unece.org/transport/documents/2021/03/standards/un-regulation-no-156-software-update-and-software-update)** gibi düzenlemelerle güvence altına alınmış bir yazılım güncelleme yönetim sistemi gerektirir.

## DevSecOps ve Güvenlik

Güvenliği sürecin sonunda bir sızma testiyle kontrol etmek yerine yaşam döngüsünün her aşamasına yaymak **DevSecOps** veya **Shift-Left Security** olarak adlandırılır. Aşikardır ki, bir güvenlik açığını tasarım aşamasında bulmak, canlıda bulmaktan kat kat daha ucuzdur. Bu süreç kabaca aşağıdaki şekilde olduğu gibi ifade edilebilir.

![day00_06](./images/day00_06.png)

- **Tehdit modelleme:** **STRIDE** *(Spoofing, Tampering, Repudiation, Information Disclosure, Denial of Service, Elevation of Privilege)* gibi kategorilerle sistemin nereden saldırıya açık olduğunun tasarım aşamasında düşünüldüğü safhadır.
- **SAST *(Static Application Security Testing)*:** Kaynak kodun çalıştırılmadan güvenlik açıklarına karşı tarandığı aşamadır.
- **DAST *(Dynamic Application Security Testing)*:** Çalışan uygulamanın dışarıdan saldırı yapılıyormuş gibi test edildiği aşamadır.
- **SCA *(Software Composition Analysis)* ve SBOM *(Software Bill of Materials)*:** Kullanılan üçüncü parti kütüphanelerin envanterinin çıkarıldığı ve bilinen açıklara karşı izlendiği aşamadır. Tedarik zinciri *(supply chain)* saldırıları nedeniyle giderek önem kazanmaktadır.
- **Secret yönetimi:** Şifre ve anahtarların koda gömülmediği, **Vault** gibi araçlarda saklandığı aşamadır.

Bu sefer Finans sektöründen basit bir senaryo ile devam edelim. Kartlı ödeme altyapısı geliştiren bir fintech firması, kart verisi işlediği için **[PCI DSS](https://www.pcisecuritystandards.org/standards/pci-dss/)** standartlarındaki regülasyonlara tabidir. Bu nedenle kart numaralarının loglara **düşmemesi** için **CI** hattına özel bir kural eklenmiş, her pull request'te **SAST** ve **SCA** taramaları zorunlu tutulmuş, kritik açık içeren bir bağımlılık bulunduğunda build otomatik olarak kırılmak üzere ayarlanmıştır. Yılda en az bir kez bağımsız bir firma tarafından sızma testleri yapılır ve sonuçlar denetçiye sunulur.

> Günümüz iş modellerinin neredeyse tamamı internet üzerinden erişilen Web ve Mobil uygulamalarda yaşamaktadır. En yaygın riskler de **OWASP Top 10** sıralamalasında düzenlik olarak yayınlanır. Bu sıralamadaki bilgileri araştırmak iyi bir başlangıç noktasıdır. Yapay zeka araçlarının getirdiği yeni güvenlik riskleri de [Bölüm 19](chapter-19.md#top)'da kısaca ele alınmaktadır.

## Regülasyon ve Uyum

Birçok sektörde yazılım geliştirme süreci, yasal düzenlemeler ve endüstri standartları tarafından şekillendirilir. Uyum *(compliance)* gereksinimleri çoğu zaman NFR *(Non-Functional Requirements)* 'ların en katı olanlarıdır ve denetlenebilir kanıt *(audit trail)* üretmeyi zorunlu kılar.

| **Sektör** | **Standart / Düzenleme** | **SDLC'ye Etkisi** |
| --- | --- | --- |
| Finans | **PCI DSS** | Kart verisinin şifrelenmesi, ağ ayrımı, düzenli tarama ve sızma testi |
| Finans | **BDDK** Bankaların Bilgi Sistemleri ve Elektronik Bankacılık Hizmetleri Hakkında Yönetmelik | Değişiklik yönetimi, görevler ayrılığı, iş sürekliliği, dış kaynak kullanımı kuralları |
| Finans | **AB DORA** *(Digital Operational Resilience Act)* | AB'de faaliyet gösteren finans kuruluşları için operasyonel dayanıklılık ve BT risk yönetimi |
| Otomotiv | **ISO 26262** | Emniyet kritik fonksiyonlar için risk sınıflandırması *(ASIL)*, izlenebilirlik, V-Model |
| Otomotiv | **Automotive SPICE *(ASPICE)*** | Yazılım süreçlerinin olgunluk seviyesinin değerlendirilmesi |
| Otomotiv | **ISO/SAE 21434**, **UNECE R155/R156** | Araç siber güvenliği ve yazılım güncelleme yönetimi |
| Telekom | **3GPP / ETSI** standartları, **BTK** düzenlemeleri | Protokol uyumluluğu, şebeke güvenliği, abone verisinin korunması |
| Genel | **KVKK** *(6698)*, **GDPR** | Kişisel verilerin işlenmesi, saklama süreleri, privacy by design |
| Genel | **ISO/IEC 27001** | Bilgi güvenliği yönetim sistemi |

> **Not:** Yazılım metriklerinde sıkça kullanılan **DORA metrikleri** *(DevOps Research and Assessment)* ile AB'nin **DORA** düzenlemesi *(Digital Operational Resilience Act)* aynı kısaltmayı kullanır ancak tamamen farklı kavramlardır.

Regülasyonun yoğun olduğu sektörlerde **görevler ayrılığı *(segregation of duties)*** kavramı da sıklıkla rastlanan bir gerekliliktir. Kodu yazan kişi kendi kodunu onaylayıp üretim ortamına *alamamalıdır*. Pull request onay kuralları, korumalı dallar *(protected branches)* ve onaya tabii dağıtım adımları bu gerekliliğin teknik karşılığıdır.

## Operasyon, Bakım ve SRE

Canlıya çıkış bir son değil, kesinlikle bir başlangıçtır. Google'ın ortaya koyduğu **SRE *(Site Reliability Engineering)*** yaklaşımı, operasyonu bir yazılım mühendisliği problemi olarak ele alır ve güvenilirliği ölçülebilir hedeflere bağlar. Bu ölçütlere kabaca aşağıdaki gibidir.

- **SLI *(Service Level Indicator)*:** Ölçülen gösterge. *"Başarılı transfer isteklerinin oranı."*
- **SLO *(Service Level Objective)*:** Ekibin hedefi. *"Aylık %99.9 başarı oranı."*
- **SLA *(Service Level Agreement)*:** Müşteriyle yapılan, ihlalinde yaptırımı olan sözleşme. Genellikle SLO'dan daha gevşek tutulur.
- **Error Budget *(Hata Bütçesi)*:** %99.9 SLO, ayda yaklaşık 43 dakikalık bir kesinti payı demektir *(Sürelerin güncelliğini kontrol etmek gerekiyor)*. Bütçe bitmişse yeni özellik yerine güvenilirlik çalışmalarına öncelik verilir.

![day00_07](./images/day00_07.png)

Alarm genellikle bir SLO ihlalinden doğar ve nöbetçiye *(on-call)* ulaşır. Sonrasında önceliklendirilir *(P1/P2/P3)*, ilk müdahalede amaç kök nedeni bulmak değil, servisi hızla normale döndürmektir *(rollback, feature flag kapatma vb.)*. Kök neden analizi ise postmortem aşamasına bırakılır.

Bu sefer telekom sektöründen örnek bir vaka ile devam edelim. Gece 03:00'da mobil veri paketlerinin tanımlandığı provizyon servisinde hata oranı yükselmeye başlar. **SLO** tabanlı alarm nöbetçi mühendisi derin uykusundan uyandırır. Dashboard'larda hatanın akşam yapılan bir konfigürasyon değişikliğinden sonra başladığı görülür ve geri alma operasyonu başlatılır. Ertesi gün yapılan **suçlamasız postmortem *(blameless postmortem)*** toplantısında soru **"Kim yaptı?"** değil **"Sistem bu hatanın üretim ortamına çıkmasına neden izin verdi?"** olur. Sonuç olarak konfigürasyon değişikliklerinin de kod gibi pipeline'dan geçmesi kararı alınır. Tabii gerçek hayat her zaman bu vakada anlatıldığı üzere sorunsuz ilerlemez. *(Derste gerçek hayat kırılma örneklerinden bahsedilir)*

Bakım faaliyetleri genellikle dört grupta incelenir.

- **Düzeltici** *(hata giderme)*
- **Uyarlayıcı** *(yeni işletim sistemi, mevzuat değişikliği)*
- **Geliştirici** *(yeni özellik)*
- **Önleyici** *(refactoring, teknik borç azaltma)*

Kurumsal ortamlarda olay ve değişiklik yönetimi için **ITIL *(Information Technology Infrastructure Library)*** çerçevesi de yaygın olarak kullanılır. Loglama, metrikler ve izleme konuları [Bölüm 04](chapter-04.md#top)'te uygulamalı olarak ele alınır.

## Proje Yönetimi, Tahminleme ve Metrikler

### Tahminleme

Bir yazılımın geliştirilecek özelliklerinin büyüklüğünün tahminlemesi, işin ne kadar sürede bitebileceğinin ölçülmesi ya da takımın genel verimliliğinin değerlendirilmesi oldukça zordur. Bunları kolaylaştırmak ve daha çok ekibin algısını ortak bir zemine taşımak için çeşitli teknikler kullanılır.

- **Story Point ve Planning Poker:** Takım üyelerinin işin göreceli büyüklüğünü *(genellikle Fibonacci serisiyle: 1, 2, 3, 5, 8, 13)* aynı anda oylaması. Farklı oylar, farklı anlayışları ortaya çıkarır.
- **T-Shirt Sizing:** Yol haritası seviyesinde kaba tahminleme *(S-short, M-medium, L-large, XL-extra large)*.
- **Velocity:** Takımın bir sprintte tamamladığı ortalama puanı ifade eder. Takımlar arası kıyaslama için değil, takımın kendi planlaması için kullanılır. Bu sayede bir takımın kapasitesi daha doğru tahmin edilebilir.

Fred Brooks'un 1975 basımı The Mythical Man-Month kitabında ortaya koyduğu *"Geciken bir yazılım projesine insan eklemek onu daha da geciktirir (adding manpower to a late software project makes it later)"* şeklinde özetleyebileceğimiz **Brooks Yasası** hala geçerliliğini koruyan bir gözlemdir. Yeni kişilerin işe alışması ve iletişim kanallarının artması kısa vadede verimi düşürür.

### DORA Metrikleri

Bir uygulama geliştirilirken yazılımın teslim performansını ölçmek için en çok kabul gören metrik seti, **DORA *(DevOps Research and Assessment)*** araştırmalarından çıkmıştır. Bu teknik hız ve kararlılığı birlikte ölçer, böylece birini diğerine feda etmenin önüne geçer.

| **Metrik** | **Ne Ölçer?** | **Grup** |
| --- | --- | --- |
| **Dağıtım Sıklığı *(Deployment Frequency)*** | Canlıya ne sıklıkla çıkılıyor? | Hız |
| **Değişikliklerin Canlıya Ulaşma Süresi *(Lead Time for Changes)*** | Bir commit'in canlıya ulaşma süresi | Hız |
| **Değişiklik Başarısızlık Oranı *(Change Failure Rate)*** | Canlıya çıkışların ne kadarı soruna yol açıyor? | Kararlılık |
| **Hatalı Dağıtımın Kurtarılma Süresi *(Failed Deployment Recovery Time, MTTR)*** | Hatalı bir dağıtımdan sonra ne kadar sürede toparlanılıyor? | Kararlılık |

Bunlara ek olarak kod kalitesi *(teknik borç, test kapsamı)*, akış metrikleri *(cycle time, WIP)* ve iş metrikleri *(dönüşüm oranı, müşteri memnuniyeti)* takip edilir. Ancak unutmamak gerekir ki **Goodhart Yasası'na göre bir ölçü hedef haline geldiğinde iyi bir ölçü olmaktan çıkar *(when a measure becomes a target, it ceases to be a good measure)***. Örneğin test kapsamı hedefe dönüşürse anlamsız testler yazılmaya başlanabilir. *(Derste gerçek hayat senaryolarından örnekler verilecektir)*

## Uçtan Uca: Bir Özelliğin Yolculuğu

Şimdiye kadar anlatılanları tek bir akışta birleştirebiliriz. Bir bankanın kredi kartı ekstresini taksitlendirme özelliğinin fikirden canlıya ve sonrasına yolculuğu kabaca aşağıdaki gibidir.

1. [Fikir] Ürün Yöneticisi: "Müşteriler ekstrelerini uygulamadan taksitlendirebilsin"
2. [Planlama] İş vakası, KPI hedefi, PI planlamasında bağımlılıklar *(SAFe)*
3. [Gereksinim] User story + `Given-When-Then` + NFR (`p99 < 2 sn`, KVKK) *(INVEST, BDD)*
4. [Tasarım] C4 diyagramı, ADR-012, tehdit modeli *(C4, ADR, STRIDE)*
5. [Geliştirme] Kısa ömürlü dal -> Pull Request -> code review (görevler ayrılığı) *(Trunk-Based)*
6. [CI] Build -> birim test -> SAST/SCA -> artifact *(CI/CD)*
7. [Test] Entegrasyon, sözleşme, performans, UAT *(Test Piramidi)*
8. [Dağıtım] Flag kapalı çıkış -> personel -> %5 -> %100 *(Feature Flag, Canary)*
9. [Operasyon] SLO dashboard, alarm, olay yönetimi, postmortem *(SRE)*
10. [Ölçüm] DORA metrikleri + iş KPI'ları -> yeni backlog maddeleri *(Geri Besleme)*

## Yapay Zeka Bu Döngünün Neresine Dokunuyor?

Yapay zeka araçları yukarıdaki döngüyü ortadan kaldırmaz. Her aşamayı hızlandırabilir ancak her aşamaya yeni riskler de ekler. Dersin geri kalanında bu aşamalarla ilişkili konuları da işleyeceğiz.

| **SDLC Aşaması** | **Yapay Zekanın Olası Katkısı** | **Dikkat Edilmesi Gereken Risk** | **İlgili Bölümler** |
| --- | --- | --- | --- |
| **Gereksinim *(Requirement)*** | User story ve kabul kriteri taslakları, belirsizliklerin tespiti | Alan bilgisi olmadan üretilen yüzeysel gereksinimler | [01](chapter-01.md#top), [02](chapter-02.md#top), [15](chapter-15.md#top) |
| **Tasarım *(Design)*** | Mimari alternatiflerin tartışılması, ADR taslakları | Bağlam dışı, aşırı karmaşık öneriler | [07](chapter-07.md#top), [08](chapter-08.md#top), [11](chapter-11.md#top) |
| **Geliştirme *(Development)*** | Kod üretimi, refactoring, custom agent ve skill'ler | Kalitesiz kod, teknik borç, Vibe Coding tuzakları | [02](chapter-02.md#top), [05](chapter-05.md#top), [14](chapter-14.md#top), [15](chapter-15.md#top), [20](chapter-20.md#top) |
| **Test *(Testing)*** | Test senaryosu ve test kodu üretimi, döngü mühendisliği | Uygulamayı tekrar eden anlamsız testler | [06](chapter-06.md#top), [16](chapter-16.md#top) |
| **Güvenlik *(Security)*** | Kod taraması ve zafiyet analizi | Prompt injection, tool poisoning, malware injection | [19](chapter-19.md#top) |
| **Operasyon *(Operations)*** | Log analizi, olay özetleme, MCP ile araç entegrasyonu | Hassas verilerin modele sızması | [04](chapter-04.md#top), [12](chapter-12.md#top), [13](chapter-13.md#top) |
| **Bilgi Yönetimi *(Knowledge Management)*** | Kurumsal dokümanlar üzerinde RAG, model özelleştirme | Hallucination, güncel olmayan bilgi | [09](chapter-09.md#top), [10](chapter-10.md#top), [11](chapter-11.md#top), [18](chapter-18.md#top) |
| **Yönetim ve Maliyet *(Management and Cost)*** | Token tüketiminin ve verimliliğin izlenmesi | Kontrolsüz maliyet artışı | [17](chapter-17.md#top) |

## Bu Bölümden Çıkarılacak Dersler

- Bir yazılım ürününü hayata geçirmek kod yazmaktan ibaret değildir. Gereksinim, tasarım, test, dağıtım, uyum ve operasyon aşamalarının her biri ayrı bir disiplindir.
- Tek bir doğru SDLC modeli yoktur. Emniyet kritik ve regüle alanlarda V-Model gibi disiplinli yaklaşımlar öne çıkarken, belirsizliğin yüksek olduğu ürünlerde Agile yaklaşımlar daha uygundur.
- Yanlış anlaşılmış bir gereksinim, düzeltilmesi en pahalı hatalardan biridir. Kabul kriterleri ve NFR'lar ölçülebilir şekilde yazılmalıdır.
- Güvenlik ve uyum sürecin sonuna eklenen bir kontrol değil, yaşam döngüsünün her aşamasına yayılan bir sorumluluktur.
- Metrikler yön göstermek içindir. Goodhart Yasası'nın hatırlattığı gibi hedefe dönüşen bir ölçü anlamını yitirir.
- Yapay zeka araçları bu döngüyü ortadan kaldırmaz. Her aşamayı hızlandırabilir ama her aşamaya yeni riskler de ekler.

## Alıştırmalar

**Alıştırma 1 - Doğru modeli seçmek:** Aşağıdaki üç proje için hangi SDLC modelini ve hangi çalışma biçimini *(Scrum, Kanban, SAFe vb)* önereceğinizi gerekçeleriyle birlikte bir tabloda gösterin.

- Bir otomobil üreticisi için fren kontrol ünitesi yazılımı
- Üç kişilik bir girişimin ilk ürünü *(MVP)*
- On iki takımın aynı mobil bankacılık uygulaması üzerinde çalıştığı bir banka

**Alıştırma 2 - Yapay zekaya gereksinim yazdırmak:** Dönem projenizden bir özellik seçin ve bir yapay zeka aracından bu özellik için user story, `Given-When-Then` formatında kabul kriterleri ve NFR'lar üretmesini isteyin. Çıktıyı **INVEST** ölçütlerine göre değerlendirin. Ölçülemeyen ifadeleri, alan bilgisi eksikliğinden kaynaklanan yüzeysel maddeleri ve gözden kaçan NFR'ları *(performans, güvenlik, KVKK vb)* işaretleyin.

```text
Aşağıda tarif ettiğim özellik için bir user story yaz.
- Kabul kriterlerini Given-When-Then formatında ver.
- Performans, güvenlik ve kişisel veri ile ilgili fonksiyonel olmayan gereksinimleri ölçülebilir şekilde listele.
- Emin olmadığın ya da benden bilgi alman gereken noktaları ayrıca belirt.
```

**Alıştırma 3 - Bir özelliğin yolculuğu:** [Uçtan Uca: Bir Özelliğin Yolculuğu](#uçtan-uca-bir-özelliğin-yolculuğu) kısmındaki on adımlık akışı dönem projenizdeki bir özellik için yeniden yazın. Küçük bir projede hangi adımları sadeleştirebileceğinizi, hangilerinden asla vazgeçmemeniz gerektiğini ve nedenini belirtin.

<a id="ileri-okuma-haritasi"></a>

## İleri Okuma Haritası

Bu bölümde dokunulan her konu başlı başına bir uzmanlık alanıdır. Aşağıdaki tablo, derinleşmek isteyenler için başlangıç noktası olabilecek kaynakları özetler. Kaynakların tam künye bilgilerine [Kaynakça](References.md#bölüm-00-klasik-yazılım-geliştirme-yaşam-döngüsü-sdlc-ve-temel-enstrümanları) sayfasından ulaşabilirsiniz.

| **Konu** | **Neden Önemli?** | **Önerilen Kaynak** | **İlgili Bölüm** |
| --- | --- | --- | --- |
| Yazılım mühendisliğinin temelleri | SDLC aşamalarının ve modellerinin bütüncül resmi | Sommerville - *Software Engineering*; Pressman & Maxim - *Software Engineering: A Practitioner's Approach* | 00 |
| SDLC modellerinin tarihçesi | Waterfall ve Spiral modellerinin doğru anlaşılması | Royce (1970); Boehm (1988) - *A Spiral Model of Software Development and Enhancement* | 00 |
| **Agile ve Scrum *(Agile and Scrum)*** | Günümüz ekiplerinin büyük çoğunluğunun çalışma biçimi | *Agile Manifesto*; Schwaber & Sutherland - *The Scrum Guide* | 00 |
| **Kanban *(Kanban)*** | Akış odaklı çalışma ve WIP yönetimi | Anderson - *Kanban: Successful Evolutionary Change for Your Technology Business* | 00 |
| **Ölçeklenmiş Agile *(Scaled Agile)*** | Çok takımlı kurumlarda koordinasyon | *SAFe* resmi dokümantasyonu; *LeSS* resmi dokümantasyonu | 00 |
| **Gereksinim mühendisliği *(Requirements Engineering)*** | Yanlış gereksinim, en pahalı hata kaynaklarından biridir | Wiegers & Beatty - *Software Requirements*; Cohn - *User Stories Applied*; `ISO/IEC 25010` | 00, 02 |
| **Yazılım mimarisi *(Software Architecture)*** | Geri dönülmesi zor kararların doğru alınması | Richards & Ford - *Fundamentals of Software Architecture*; Michael Nygard - *Documenting Architecture Decisions*; [c4model.com](https://c4model.com/) | 07, 08 |
| **Test ve Kalite Güvence *(Testing and Quality Assurance)*** | Hataların erken ve ucuz yakalanması | Lisa Crispin ve Janet Gregory - *Agile Testing*; ISTQB Foundation Level müfredatı | 05, 06 |
| **CI/CD ve DevOps *(CI/CD and DevOps)*** | Hızlı ve güvenli teslimat | Jez Humble ve David Farley - *Continuous Delivery*; Gene Kim, Jez Humble, Patrick Debois ve John Willis - *The DevOps Handbook* | 00 |
| **Teslimat metrikleri *(Delivery Metrics)*** | Hız ve kararlılığın ölçülmesi | Nicole Forsgren, Jez Humble ve Gene Kim - *Accelerate*; dora.dev | 00, 17 |
| **DevSecOps *(DevSecOps)*** | Güvenliğin yaşam döngüsünün her aşamasına yayılması | Adam Shostack - *Threat Modeling*; OWASP Top 10, OWASP SAMM; NIST SSDF *(SP 800-218)* | 19 |
| **Otomotiv yazılım uyumu *(Automotive Software Compliance)*** | Emniyet kritik ve regüle yazılım geliştirme | ISO 26262; Automotive SPICE; ISO/SAE 21434 | 00 |
| **Finans yazılım uyumu *(Financial Software Compliance)*** | Kart verisi, bankacılık ve operasyonel dayanıklılık | PCI DSS; BDDK Bilgi Sistemleri Yönetmeliği; AB DORA düzenlemesi | 00 |
| **Kişisel veri ve bilgi güvenliği *(Personal Data and Information Security)*** | Yasal yükümlülükler ve güven | KVKK *(6698)*; GDPR; ISO/IEC 27001 | 00, 19 |
| **SRE ve operasyon *(SRE and Operations)*** | Canlıdaki sistemin ölçülebilir güvenilirliği | Beyer ve diğerleri - *Site Reliability Engineering*; ITIL | 04 |
| **Proje yönetimi ve tahminleme *(Project Management and Estimation)*** | Gerçekçi planlama ve beklenti yönetimi | Brooks - *The Mythical Man-Month*; Mike Cohn - *Agile Estimating and Planning* | 00 |

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm -> |
| :--- | :---: | ---: |
|  | [İçindekiler](README.md#top) | [Bölüm 01: Ders Hakkında, Yapay Zeka Terminolojisi ve İlk Uygulama](chapter-01.md#top) |
<!-- nav:bottom:end -->
