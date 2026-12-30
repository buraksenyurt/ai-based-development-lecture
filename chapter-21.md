<a id="top"></a>

# Bölüm 21: Spec-Driven Development ve Context Engineering

<!-- nav:top:start -->
[← Bölüm 20](chapter-20.md#top) · [İçindekiler](README.md#top) · [Bölüm 22 →](chapter-22.md#top)
<!-- nav:top:end -->

> **Örnek uygulama:** [`cvbank-spec`](apps/cvbank-spec/) *(CV Bank prototipi için Spec Kit yapısında örnek spesifikasyon dosyaları)*

## Bu Bölümde

**Öğrenme çıktıları:** Bu bölümü tamamladığımızda;

- **Prompt engineering** ile **context engineering** arasındaki farkı **açıklayabilmeli**,
- Bir kodlama ajanının bağlamını oluşturan parçaları ve bu bağlamı yönetme stratejilerini **anlayabilmeli**,
- `AGENTS.md`, `CLAUDE.md` ve `copilot-instructions.md` gibi kalıcı talimat dosyalarını **karşılaştırabilmeli** ve kendi projemiz için **yazabilmeli/yazdırabilmeli**,
- **Spec-Driven Development** yaklaşımının Spec, Plan, Tasks ve Implement adımlarını **uygulayabilmeli**,
- Bir spesifikasyonun belirsizliklerini ve kod ile arasındaki kaymaları **tespit edebilmeliyiz**.

**Ön koşullar:** [Bölüm 02](chapter-02.md#top) *(CV Bank prototipi ve "yapay zeka nerede yanıldı?" analizi)*, [Bölüm 14](chapter-14.md#top) *(custom agent ve skill)*, [Bölüm 15](chapter-15.md#top) *(agentic coding)* ve [Bölüm 16](chapter-16.md#top) *(döngü mühendisliği)*. Uygulama için bir kodlama ajanı, `uv` paket yöneticisi ve GitHub Spec Kit.

> Bölüm numarası eklenme sırasını gösterir. Konu olarak [Bölüm 14](chapter-14.md#top)'ten sonra, [Bölüm 15](chapter-15.md#top)'ten önce okunacak şekilde tasarlanmıştır.

[Bölüm 02](chapter-02.md#top)'de CV Bank prototipini bir mimari özet ve bir domain tasarım dokümanıyla üretmeye çalışmıştık. Kodun derlendiğini ve API noktalarının Swagger üzerinden çalıştırılabildiğini de gördük. Ancak dokümanla karşılaştırdığımızda ajanın belirsiz bıraktığımız her noktada bize sormadan bir karar verdiğini, kendi tercihleriyle teknik borç biriktirdiğini ve dokümanı sonradan değiştirdiğimizde kodun eski halinde kaldığını da deneyimledik *(en azından denemeleri yaptığımız tarih itibariyle ajanların durumu böyleydi)* Bu bölümde ise aynı soruna iki taraftan yaklaşacağız. Önce ajanın gördüğü bağlamı nasıl tasarlayacağımızı *(context engineering)*, ardından bu bağlamın merkezine yazılı ve doğrulanabilir spesifikasyonları nasıl yerleştireceğimizi *(spec-driven development)* ele alacağız.

## Prompt Engineering'den Context Engineering'e

**Prompt engineering**, modele verdiğimiz talimatı en iyi şekilde yazmaya odaklanan bir yaklaşımdır. Tek seferlik sorularda ve kısa görevlerde bu yeterlidir. Ancak bir kodlama ajanı tek bir prompt ile çalışmaz. Her adımda sistem talimatlarını, açık dosyaları, araç tanımlarını, MCP sunucularından gelen cevapları, test çıktılarını ve önceki konuşmanın tamamını birlikte görür ve değerlendirir. **Context engineering**, bu bilgilerden hangilerinin, hangi sırayla ve ne kadarının modelin sınırlı bağlam penceresine gireceğini tasarlama işi olarak tanımlanabilir.

Bağlam penceresi büyüdükçe her şeyi içine koymak oldukça cazip görünür. Ancak bağlamdaki token sayısı arttıkça modelin bu bilgilerden doğru olanı hatırlama ve kullanma başarısı da düşebilir. Dolayısıyla bağlamı sınırsız bir depo gibi değil, dikkatle harcanması gereken bir bütçe gibi düşünmek gerekir *([Bölüm 20](chapter-20.md#top) - Haystack Prompting)*.

| **Bağlamın Parçası** | **Örnek** | **Derste Nerede?** |
| --- | --- | --- |
| Kalıcı talimatlar | `AGENTS.md`, `CLAUDE.md`, `copilot-instructions.md` | Bu bölüm, [Bölüm 20](chapter-20.md#top) |
| Spesifikasyonlar | `spec.md`, `plan.md`, ADR dokümanları | Bu bölüm, [Bölüm 07](chapter-07.md#top) |
| Uzmanlık ve yöntem | Custom agent ve skill tanımları | [Bölüm 14](chapter-14.md#top) |
| Araçlar | MCP sunucuları, CLI komutları | [Bölüm 12](chapter-12.md#top), [Bölüm 13](chapter-13.md#top) |
| Getirilen bilgi | RAG ile bulunan doküman parçaları | [Bölüm 09](chapter-09.md#top), [Bölüm 10](chapter-10.md#top) |
| Kalıcı durum ya da hafıza | `PROGRESS.md`, görev listeleri, notlar | [Bölüm 16](chapter-16.md#top) |
| Konuşma geçmişi | Önceki prompt'lar, cevaplar, hata mesajları | Her oturum |

Bağlamı yönetmek için kullanabileceğimiz dört temel stratejiyi şöyle özetleyebiliriz.

- **Yazmak:** Ajanın bir sonraki oturumda da bilmesi gerekenleri konuşmanın içinde bırakmak yerine dosyalara yazmak. Talimat dosyaları, spec'ler ve ilerleme kayıtları *(log dosyaları)* bu amaca hizmet eder.
- **Seçmek:** Görev için yalnızca gereken dosyaları ve bilgileri bağlama eklemek.
- **Sıkıştırmak:** Uzun konuşmaları, log'ları ya da dokümanları özetleyerek bağlama koymak.
- **Ayırmak:** Kod tabanının bir bölümünü araştırma gibi işleri ayrı bağlamda çalışan alt ajanlara devredip ana ajana yalnızca özetini döndürmek *([Bölüm 15](chapter-15.md#top))*.

## Kalıcı Talimat Dosyaları

Her oturuma aynı talimatlarla başlamak yerine bunları repoda versiyonlanan bir dosyada tutabiliriz. Böylece ajan her oturumda bu dosyayı kendiliğinden okur. Ne yazık ki her araç farklı bir dosya adı bekler. En azından günümüzde böyle.

| **Dosya** | **Okuyan Araçlar** | **Not** |
| --- | --- | --- |
| `AGENTS.md` | OpenAI Codex, GitHub Copilot, Cursor, Gemini CLI, Zed vb | Linux Foundation bünyesindeki Agentic AI Foundation tarafından yönetilen açık bir standarttır. |
| `CLAUDE.md` | Claude Code | Claude Code'un güncel sürümleri `AGENTS.md` dosyasını da okuyabilmektedir. Eski sürümlerde `CLAUDE.md` dosyasının ilk satırına `@AGENTS.md` yazarak aynı talimatları içeri almak da yaygın yöntemlerden birisidir. |
| `.github/copilot-instructions.md` | GitHub Copilot | Copilot'a özgü talimatlar için kullanılır. |

Bu nedenle ortak talimatları araçtan bağımsız olan `AGENTS.md` dosyasına yazmak, araca özgü dosyalarda ise yalnızca o araca özel ayarları tutmak iyi bir yaklaşımdır. Böylece takımdaki farklı kişiler farklı araçlar kullansa bile aynı kurallarla çalışabilirler.

İyi bir talimat dosyası kısa ve somuttur. Çoğunlukla aşağıdaki bilgileri içermesi yeterlidir.

- Projenin kısa tanımı ve önemli dokümanların yeri
- Derleme, test ve lint komutları
- Kodlama kuralları ve isimlendirme standartları
- *Yapılmaması* gerekenler *(örneğin gizli bilgileri koda yazmamak, testleri değiştirmemek)*
- Ajanın belirsiz bir durumla karşılaştığında ne yapması gerektiği

[`cvbank-spec`](apps/cvbank-spec/AGENTS.md) örneğindeki `AGENTS.md` dosyası bu maddelere ek olarak ajandan spec ile kod arasında bir çelişki gördüğünde kodu değiştirmek yerine bunu bildirmesini ve `[NEEDS CLARIFICATION]` ile işaretli maddelerde tahmin yürütmek yerine soru sormasını ister.

> Talimat dosyaları da birer koddur. Şişkin, birbiriyle çelişen ya da güncelliğini yitirmiş bir `AGENTS.md` ajanı yanlış yönlendirir. Bu dosyalar da pull request'lerle gözden geçirilmeli ve gerektiğinde sadeleştirilmelidir.

## Spec-Driven Development

Bölüm 02'deki bulgular üç ortak soruna işaret ediyordu.

- **Belirsizliğin sessizce doldurulması:** Dokümanda kuralı yazılmayan telefon numarası için ajan hiç doğrulama yazmadı, `Skills` alanının nasıl modelleneceğini de bize sormadı.
- **Doküman ile kod arasındaki farklılık:** Dokümana sayfalama ve `PUT` kurallarını ekledik ama kod eski halinde kaldı.
- **Niyet borcu:** Kararların gerekçesi hiçbir yere yazılmadığı için ajan her oturumda aynı amacı yeniden tahmin etmek zorunda kaldı *([Bölüm 16](chapter-16.md#top))*.

**Spec-Driven Development** bu sorunlara karşı spesifikasyonu yazılım geliştirme sürecinin merkezine koyan bir yaklaşımdır. Kod, spesifikasyondan türetilen bir çıktı olarak görülür. Bir değişiklik gerektiğinde önce spesifikasyon güncellenir, kod ise ona göre ya yeniden üretilir ya da düzenlenir. Süreç aşağıdaki tabloda yer alan dört adımdan oluşur.

| **Adım** | **Soru/Emir** | **Çıktı** | **İnsanın Rolü** |
| --- | --- | --- | --- |
| **Spec** | Ne yapacağız ve neden? | Kullanıcı hikayeleri *(user story)*, kabul kriterleri *(acceptance criteria)*, fonksiyonel gereksinimler *(teknolojiden bağımsız)* | Gereksinimleri yazar, belirsizlikleri giderir |
| **Plan** | Nasıl yapacağız? | Teknoloji seçimleri, mimari, veri modeli, API sözleşmesi | Planı ilkelere ve spec'e göre onaylar |
| **Tasks** | Hangi sırayla yapacağız? | Küçük, bağımsız ve doğrulanabilir görev listesi | Görevlerin spec'i eksiksiz karşıladığını kontrol eder |
| **Implement** | Yapalım | Kod ve testler | Her görevin çıktısını inceler |

Bu adımların hiçbiri yeni değildir. Spec adımı [Bölüm 00](chapter-00.md#top)'daki gereksinim mühendisliğine *(user story ve Given-When-Then)*, Plan adımı [Bölüm 07](chapter-07.md#top)'deki mimari kararlara ve ADR'lara *(Architecture Decision Records)*, Tasks ve Implement adımları ise [Bölüm 06](chapter-06.md#top)'daki TDD *(Test-Driven Development)* döngüsüne dayanır. Fark, bu dokümanların artık yalnızca insanlar için değil aynı zamanda kodu üretecek ajan için de yazılıyor olmasıdır.

## GitHub Spec Kit ile Akış

**GitHub Spec Kit**, Spec-Driven Development akışını farklı kodlama ajanlarında çeşitli komutlar ve şablonlar ile uygulamamızı sağlayan açık kaynaklı bir araç setidir. `specify` komut satırı aracı projede gerekli klasör yapısını oluşturur ve hangi kodlama ajanını kullanacağımızı sorarak o ajana uygun komut dosyalarını ekler.

```bash
uvx --from git+https://github.com/github/spec-kit.git specify init <PROJE_ADI>
```

İşte örnek bir çalışma zamanı çıktısı.

![Spec Kit çalışma zamanı çıktısı](./images/spec_kit_runtime.png)

Kurulumdan sonra ajanın oturumunda aşağıdaki komutları sırayla kullanırız.

| **Komut** | **Ne Yapar?** | **Ürettiği Dosya** |
| --- | --- | --- |
| `/speckit.constitution` | Proje boyunca değişmeyecek ilkeleri tanımlar. | `.specify/memory/constitution.md` |
| `/speckit.specify` | Tarif ettiğimiz özellikten bir spesifikasyon üretir. | `specs/<özellik>/spec.md` |
| `/speckit.clarify` | Spec'teki belirsiz noktalar hakkında bize sorular sorar ve cevapları spec'e işler. | `spec.md` |
| `/speckit.plan` | Spec'e ve ilkelere uygun bir teknik plan hazırlar. | `plan.md` ve yardımcı dokümanlar |
| `/speckit.tasks` | Planı uygulanabilir görevlere böler. | `tasks.md` |
| `/speckit.analyze` | Spec, plan ve görevler arasındaki tutarsızlıkları ve eksikleri raporlar. | Rapor *(dosya değiştirmez)* |
| `/speckit.implement` | Görevleri sırayla uygular. | Kod ve testler |

> Spec Kit hızla gelişen bir araçtır. Eski sürümlerde komutlar `/specify`, `/plan` gibi öneksiz, bazı ajan entegrasyonlarında ise `/speckit-specify` biçiminde görünebilir. Kullandığınız sürümün komutlarını kurulumdan sonra ajanın komut listesinden kontrol etmek gerekebilir.

Akışın en değerli iki adımı `clarify` ve `analyze` adımlarıdır. Bölüm 02'deki sorunların çoğu, ajanın belirsiz bir noktada soru sormak yerine karar vermesinden kaynaklanıyordu. `clarify` adımı bu soruları kod yazılmadan önce sordurur. `analyze` adımı ise bir gereksinimin hiçbir görevle karşılanmaması ya da planın bir ilkeyle çelişmesi gibi sorunları uygulama başlamadan yakalar.

**Constitution** dosyası ise spec'ten farklı olarak tek bir özelliğe değil, projenin tamamına aittir. Mimari yaklaşım, test disiplini ve güvenlik kuralları gibi her özellikte geçerli olan ilkeler burada tanımlanır ve her plan bu ilkelere göre kontrol edilir. Bölüm 02'deki reflection sorununu [`cvbank-spec`](apps/cvbank-spec/.specify/memory/constitution.md) örneğinde bu nedenle tek bir özelliğin değil, projenin ilkesi olarak tanımlanıyor.

## CV Bank Projesini Spec-Driven Yaklaşımıyla Yeniden Ele Almak

[`cvbank-spec`](apps/cvbank-spec/) klasöründe CV Bank prototipini Spec Kit klasör yapısına uygun dokümanlarla yeniden tarif ettik. Aşağıdaki tablo Bölüm 02'de bulduğumuz her sorunun bu dokümanlarda nasıl karşılandığını gösterir.

| **Bölüm 02'deki Sorun** | **Spec-Driven Karşılığı** | **Nerede?** |
| --- | --- | --- |
| Telefon ve posta adresi doğrulanmıyordu. | Her iletişim türü için ölçülebilir bir kural yazıldı *(örneğin telefon için E.164 biçimi)*. | `spec.md` FR-006, FR-007 |
| E-posta ve URL kontrolleri zayıftı. | Kurallar netleştirildi ve `javascript:alert(1)` değeri bir kabul senaryosu olarak eklendi. | `spec.md` FR-005, FR-008 |
| Skills alanı belirsizdi. | Kapsam dışında olduğu açıkça yazıldı. | `spec.md` Kapsam Dışı |
| `RelatedUser` istemciden alınıyordu. | Sahiplik bilgisinin istemciden alınmayacağı gereksinim olarak yazıldı. | `spec.md` FR-010 |
| Sayfalama ve güncelleme yoktu. | Gereksinimler ve API sözleşmesi baştan tanımlandı. | `spec.md` FR-011 ile FR-013 arası, `plan.md` |
| Kayıtlar reflection ile yükleniyordu. | Yükleme metotları bir ilke ve tasarım kararı olarak tanımlandı. | `constitution.md` İlke II, `plan.md` |
| Bağlantı bilgisi yapılandırma dosyasındaydı. | Gizli bilgilerin ortam değişkenlerinden okunması ilke olarak tanımlandı. | `constitution.md` İlke V |

Spec'teki uç durumlardan biri olan "aynı e-posta adresinin farklı CV'lerde kullanılıp kullanılamayacağı" sorusudur ve bilerek `[NEEDS CLARIFICATION]` olarak bırakılmıştır. Bu maddeyi alıştırmalarda `/speckit.clarify` ile çözebiliriz.

Spec'te kullandığımız ifadelere de dikkat edelim. *"E-posta geçerli formatta olmalıdır"* gibi yoruma açık bir cümle yerine *"`@` işaretinden önce ve sonra en az bir karakter bulunmalı, alan adı en az bir nokta içermelidir"* gibi doğrulanabilir bir kural yazmayı tercih ediyoruz. Her kabul senaryosu da `Given-When-Then` biçiminde yazıldığı için doğrudan bir teste dönüştürülebilir.

> Bir spec içeriğinin iyi olduğunun ölçütü, ajanın onu okuduktan sonra bize soru sormasına gerek kalmamasıdır.

## Spec-Driven Development'ın Sınırları

Spec-Driven Development güçlü bir yaklaşımdır ama her soruna çözüm olarak da görülmemelidir.

- **Ek yük getirir.** Bir değişken adını değiştirmek ya da tek kullanımlık bir prototip hazırlamak için constitution, spec, plan ve görev listesi yazmak gereksizdir. Yaklaşımı görevin riskine göre seçmeliyiz *([Bölüm 15](chapter-15.md#top))*.
- **Spec de bakım ister.** Spec güncellenmeden yapılan her değişiklik, Bölüm 02'deki doküman ile kod arasındaki farklılaşma sorununun aynısını oluşturur. Spec'i gözden geçirmek en az kodu gözden geçirmek kadar önemlidir.
- **Alan bilgisinin yerini tutmaz.** Spec ne kadar ayrıntılı olursa olsun, yanlış bir iş kuralını doğru bir şekilde tarif edebilir. Gereksinimin doğruluğu hala alan *(domain)* bilgisine sahip insanların sorumluluğundadır.
- **Ajanın spec'e uyduğunu yine de doğrulamamız gerekir.** Ajan spec'i okusa bile bazı gereksinimleri atlayabilir. Bu nedenle kabul senaryolarını testlere dönüştürmek ve uygulama sonrasında `analyze` adımını tekrarlamak gerekir. Spec'i bir döngünün hedefi olarak kullanan [`loop-acceptance-lab`](apps/loop-acceptance-lab/) örneği bu fikrin otomatik bir uygulamasıdır *([Bölüm 16](chapter-16.md#top))*.

## Bu Bölümden Çıkarılacak Dersler

- Kodlama ajanı tek bir prompt ile değil, bağlamındaki her şeyle çalışır. İyi sonuç almak için prompt'u değil, bağlamın tamamını tasarlamak gerekir.
- Bağlam sınırlı bir bütçedir. Ajanın bilmesi gerekenleri dosyalara yazmak, yalnızca gerekenleri seçmek ve büyük işleri alt ajanlara ayırmak bütçe dengesi açısından önemlidir.
- Ortak talimatları araçtan bağımsız bir `AGENTS.md` dosyasına yazmak, farklı araçlar kullanan takım üyelerinin aynı kurallarla çalışmasını da sağlar.
- `Spec-Driven Development`, ajanın belirsiz noktalarda sessizce karar vermesini, kararların unutulmasını ve doküman ile kodun birbirinden uzaklaşmasını önlemeyi hedefler.
- İyi bir spec ölçülebilir kurallar ve teste dönüştürülebilir kabul senaryoları içerir. Belirsizlikleri kod yazılmadan önce ortaya çıkarmak, sonradan düzeltmekten çok daha ucuzdur.
- Spec de bir koddur. Gözden geçirilmeli, versiyonlanmalı ve kodla birlikte güncellenmelidir.

## Alıştırmalar

**Alıştırma 1 - Belirsizliği gidermek:** [`cvbank-spec`](apps/cvbank-spec/) klasörünü boş bir dizine kopyalayıp Spec Kit ile başlatın. Kodlama ajanının oturumunda `/speckit.clarify` komutunu çalıştırın. Ajan `[NEEDS CLARIFICATION]` ile işaretli maddeyi soruyor mu? Bunun dışında sorduğu sorular neler? Bu sorulardan hangileri Bölüm 02'deki prototipte ajanın bize sormadan karar verdiği konulardı araştırın.

**Alıştırma 2 - Spec'ten kod üretmek:** Alıştırma 1'deki projede `/speckit.analyze` ve ardından `/speckit.implement` komutlarını çalıştırın. Üretilen kodu [Bölüm 02](chapter-02.md#top)'deki "Dokümanda Ne Vardı, Ajan Ne Yaptı?" tablosuyla karşılaştırın. Hangi sorunlar ortadan kalktı, hangileri devam ediyor gözlemleyin. Spec'te olmayan ve ajanın yine kendi başına verdiği bir karar var mı kontrol edin.

**Alıştırma 3 - Spec kaymasını yakalamak:** Alıştırma 2'deki projede `spec.md` dosyasına yeni bir gereksinim ekleyin *(örneğin her CV'nin en fazla 10 iletişim bilgisi içerebilmesi)*. Plan ve görevleri güncellemeden `/speckit.analyze` komutunu çalıştırın. Araç bu tutarsızlığı yakalıyor mu? Peki ya gereksinimi spec'e yazmadan doğrudan kodda uygulamış olsaydık ne olurdu?

**Alıştırma 4 - Kendi projeniz için spec yazmak:** Dönem projeniz için bir `AGENTS.md` dosyası, bir constitution ve projenin en önemli özelliği için bir `spec.md` yazın. Spec'i bir arkadaşınıza ya da yeni bir ajan oturumuna verip *"Bu spec'te belirsiz, eksik ya da birbiriyle çelişen noktaları listele. Kod yazma."* şeklinde bir talepte bulunun. Bulunan noktaları giderdikten sonra spec'i projenizin reposuna ekleyin.

```text
Bu spec'i incele ve kod yazmadan önce aşağıdakileri listele:
- Yoruma açık ya da ölçülemeyen ifadeler
- Hiçbir kabul senaryosuyla doğrulanmayan gereksinimler
- Birbiriyle çelişen gereksinimler
- Kapsamı belirsiz kalan konular
```

## Kaynaklar

- [GitHub Spec Kit](https://github.github.io/spec-kit/) - Spec Kit'in resmi dokümantasyonu ve hızlı başlangıç rehberi.
- [GitHub Blog - Spec-driven development with AI](https://github.blog/news-insights/product-news/spec-driven-development-with-ai-get-started-with-a-new-open-source-toolkit/) - Spec Kit'in tanıtım yazısı.
- [Microsoft for Developers - Diving Into Spec-Driven Development With GitHub Spec Kit](https://developer.microsoft.com/blog/spec-driven-development-spec-kit/) - Spec Kit klasör yapısı ve akışına ayrıntılı bir bakış.
- [Anthropic - Effective context engineering for AI agents](https://www.anthropic.com/engineering/effective-context-engineering-for-ai-agents) - Context engineering kavramı ve bağlamı yönetme stratejileri.
- [AGENTS.md](https://agents.md/) - Kodlama ajanları için açık talimat dosyası standardı.

<!-- nav:bottom:start -->
---

| ← Önceki Bölüm | İçindekiler | Sonraki Bölüm → |
| :--- | :---: | ---: |
| [Bölüm 20: Yapay Zeka Destekli Yazılım Geliştirmede Görülen Anti-Pattern'ler](chapter-20.md#top) | [İçindekiler](README.md#top) | [Bölüm 22: Dil Modelini Bir Ürüne Entegre Etmek](chapter-22.md#top) |
<!-- nav:bottom:end -->
