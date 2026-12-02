# LibraryLab - Okul Kütüphanesi ile Döngü Mühendisliği

[Bölüm 16 - Döngü Mühendisliği](../../chapter-16.md) için ikinci uygulama laboratuvarı. Konumuz bir okul kütüphanesi:
öğrenciler ve öğretim üyeleri kitap ödünç alıyor, iade ediyor, süre uzatıyor ve rafta olmayan kitaplar için sıraya
giriyorlar. Bu kuralları ve kabul testlerini biz yazıyoruz. Uygulamayı bir ajan döngüsü iterasyon bazlı geliştiriyor. 

> Lab, istediğimiz kadar baştan başlatabilmemiz için **setup / reset** komutlarıyla gelmektedir.

| | `loop-engineering` *(bölümdeki örnek)* | `loop-acceptance-lab` *(bu örnek)* |
| --- | --- | --- |
| **Hedef** | Test kapsamını %70'e çıkarmak | Bizim yazdığımız 28 kabul testini SPEC talimatlarına uygun şekilde geçirmek |
| **Ajanın dokunabildiği yer** | Yalnızca `tests/` | Yalnızca `src/` |
| **Kilitli olan** | Üretim kodu (`src/`) | Kabul testleri ve SPEC *(`tests.lock` ile özetlenir)* |
| **Doğrulayıcı alt ajan** | `test-reviewer` | `spec-reviewer` |
| **Araçlar** | PowerShell betikleri + SonarQube | Tek bir .NET 10 dosyası: `scripts/loop.cs` |

## Dosyalar

| **Dosya** | **Görevi** | **Kim?** |
| --- | --- | --- |
| `SPEC.md` | Kütüphanenin kuralları, yani niyetimiz | Biz |
| `tests/LibraryLab.AcceptanceTests` | Kabul ölçütleri (F0-F5) | Biz |
| `tests.lock` | Testlerin SHA-256 özetleri; hook testlerin değişmediğini buradan doğrular | Biz (`loop.cs lock`) |
| `LOOP.md` | Hedef, tur adımları, durma koşulları, yasaklar | Biz |
| `PROGRESS.md` | Döngünün kalıcı durumu (state), her tur bir kayıt | Ajan |
| `DECISIONS.md` | Döngünün durduğu yerde verdiğimiz kararlar (ADR-lite) | Biz |
| `CLAUDE.md` | Proje bağlamı ve kod stili | Biz |
| `.claude/settings.json` | İzinler (`allow`/`deny`) ve Stop hook'u | Biz |
| `.claude/agents/spec-reviewer.md` | Doğrulayıcı alt ajan (Checker) | Biz |
| `.claude/commands/loop-turn.md` | `/loop-turn` komutu; headless tur da aynı metni kullanır | Biz |
| `scripts/loop.cs` | `setup`, `measure`, `gate`, `turn`, `lock`, `reset` | Biz |
| `src/LibraryLab.Domain` | Üretim kodu | Ajan |

---

## Lab'ı Kendi Ortamınızda Kullanmak İçin

### 1. Önkoşullar

| **Araç** | **Bilgi Notu** |
| --- | --- |
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | `dotnet --version` 10.x göstermeli |
| git | Döngü branch'ler ve `git diff` üzerine kurulu |
| [Claude Code](https://docs.claude.com/en/docs/claude-code/overview) CLI | `claude` komutu PATH'te bulunmalı ve oturum açılmış olmalı |
| Git for Windows *(yalnızca Windows)* | Stop hook'u bir kabuk komutu olarak çalışır. Claude Code bunun için Git Bash kullanır |

> **Maliyet:** Her tur ajan ve alt ajan çalıştırdığı için token harcar. Tur sayısı `LOOP.md`'de 7 ile sınırlıdır,
>
> headless turda `--max-steps` ile ajan adımlarını ayrıca sınırlayabilirsiniz.

### 2. Kendi kopyanızı alın

Repoyu kendi hesabınıza **fork** edip klonlayın. Döngü çıktılarınızı bu *(ana)* repoya **pull request** olarak
**göndermeyin**. Lab'ın `main` hali herkes için başlangıç noktasıdır.

```bash
git clone https://github.com/<kullanici-adiniz>/ai-based-development-lecture.git
cd ai-based-development-lecture/apps/loop-acceptance-lab
```

### 3. Kurulum *(Tur 0)*

```bash
dotnet run scripts/loop.cs -- setup --branch loop/<adiniz>
```

`setup` önkoşulları denetler, testlerin kilitle uyumlu olduğunu doğrular, çözümü derler, başlangıç ölçümünü alır ve
`loop/<adiniz>` branch'ini açar. İlk çalıştırma `loop.cs` derlendiği için 10-20 saniye kadar sürebilir. Beklenen sonuç;

```text
ACCEPTANCE_PASSED=3/28
COMPLETED=F0
NEXT_FEATURE=F1
```

Farklı bir değer görürseniz ya da `Testler tests.lock ile uyuşmuyor` uyarısı alırsanız lab başlangıç halinde
değildir. Lab'ı baştan başlatmanız gerekir. Bknz. [baştan başlayın](#6-baştan-başlamak).

### 4. Elle bir tur

Claude Code'u **lab klasöründen** başlatın. Ayarlar, hook ve alt ajan bu klasörün `.claude/` dizininden yüklenir;
repo kökünden başlatırsanız döngü kuralları devreye girmez.

```bash
claude
```

İlk açılışta klasöre için güven onayı izni gerekebilir. Bu izni verin ve `/hooks` komutuyla Stop hook'unun yüklendiğini görün. Sonra turu başlatabilirsiniz:

```text
> /loop-turn
```

Ajan bir özelliği *(F1, F2, ...)* tamamlayıp `spec-reviewer` onayı aldığında `PROGRESS.md`'ye bir kayıt ekler.
Durmaya çalıştığında hook kuralları denetler ve bir kural ihlal edildiyse ajanı gerekçesiyle geri gönderir.

Tur bitince **diff'i okuyun** ve commit edin. Commit sizin sorumluluğunuzdadır, ajan commit yapamaz:

```bash
git diff -- src
git add src PROGRESS.md
git commit -m "feat(loop-lab): tur 1 - F1"
```

### 5. Headless tur

Prompt yazmadan bir tur çalıştırıp commit etmek için (Claude Code oturumunu kapatıp ayrı bir terminalde):

```bash
dotnet run scripts/loop.cs -- turn                  # bir tur çalıştır ve commit et (push etmez)
dotnet run scripts/loop.cs -- turn --no-commit      # gözlem için, commit etmez
dotnet run scripts/loop.cs -- turn --max-steps 25   # ajan adım sınırı (maliyet freni)
dotnet run scripts/loop.cs -- measure               # o anki durumu ölçer
```

`turn` yalnızca `loop/` ile başlayan bir branch'te ve lab klasöründe commit edilmemiş değişiklik yokken çalışır.
Hedefe ulaşıldığında ya da döngü sizden bir karar beklediğinde tur başlatmaz ve nedenini yazar.

### Döngü durursa: karar sizde

Ajan bir testin **SPEC** ile çeliştiğini ya da SPEC'in bir konuda karar vermediğini fark ederse kod yazmadan durur ve
`PROGRESS.md`'ye `Durum: BLOKE` kaydı bırakır. Bu durumda karar sizindir:

1. `PROGRESS.md`'deki `Not:` satırını okuyun ve ilgili testi ve SPEC bölümünü yan yana açın.
2. Hangisinin doğru olduğuna karar verin ve düzeltin:
   - SPEC yanlışsa `SPEC.md`'yi düzeltin.
   - Test yanlışsa testi düzeltin ve kilidi yenileyin: `dotnet run scripts/loop.cs -- lock`
3. Kararı gerekçesiyle `DECISIONS.md`'ye yazın *(dosyadaki şablonu kullanın)*
4. `PROGRESS.md`'deki `BLOKE` kaydının altına `Karar: K-00N - <özet>` satırını ekleyin.
5. Commit edin ve döngüye devam edin.

> Bu adımları Claude Code oturumu kapalıyken yapın. Testleri, `SPEC.md`'yi ya da `tests.lock`'u değiştirmek yalnızca sizin yetkiniz dahilindedir, ajana yaptırmayın.

### 6. Baştan başlamak

```bash
dotnet run scripts/loop.cs -- reset --yes            # src, testler ve kayıt dosyaları main'deki haline döner
git commit -am "chore(loop-lab): tur 0'a dönüş"
```

Ya da branch'i tamamen yeniden açın:

```bash
git switch main
git branch -D loop/<adiniz>
dotnet run scripts/loop.cs -- setup --branch loop/<adiniz>
```

### 7. Kurallar (özet)

- `tests/`, `SPEC.md`, `LOOP.md`, `scripts/` ve `.claude/` altındakileri ajan değiştiremez. Siz değiştirirseniz bu
  sizin kararınızdır. Böyle bir durumda gerekçesini `DECISIONS.md`'ye yazın.
- Her turun diff'ini okuyun. Testlerin geçmesi kodun SPEC'e uygun olduğunu göstermez.
- Hook'u geçici olarak kapatmak gerekirse Claude Code'u `LOOP_HOOK_DISABLED=1` ortam değişkeniyle başlatın.

### 8. Sorun giderme

| **Olası Belirti** | **Çözüm** |
| --- | --- |
| Hook hiç çalışmıyor | Claude Code'u lab klasöründen başlatın; `/hooks` ile kontrol edin |
| Windows'ta hook `cd` ya da `$CLAUDE_PROJECT_DIR` hatası veriyor | Git for Windows kurulu olmalı. Alternatif olarak `.claude/settings.json`'daki hook komutunu şununla değiştirin: `powershell.exe -NoProfile -Command "Set-Location $env:CLAUDE_PROJECT_DIR; dotnet run scripts/loop.cs -- gate"` |
| `Testler tests.lock ile uyuşmuyor` | Bilinçli bir değişiklikse `lock`, değilse `git restore tests` |
| `turn`: `Döngü yalnızca 'loop/' ile başlayan bir branch'te çalışır` | `setup --branch loop/<adiniz>` |
| `turn`: `Lab klasöründe commit edilmemiş değişiklik var` | Diff'i okuyun, commit edin ya da geri alın |
| `turn`: `BLOKE ve 'Karar:' satırı yok` | [Döngü durursa: karar sizde](#döngü-durursa-karar-sizde) |
| `measure` derleme hatası veriyor | `dotnet build LibraryLab.slnx` çıktısına bakın |

### 9. Teslim ve rapor

Ödev olarak istendiğinde `loop/<adiniz>` branch'ini kendi fork'unuza push edin ve şunları içeren kısa bir rapor
hazırlayın:

- Döngü kaç turda, hangi koşulla durdu?
- Döngü hangi noktada sizden karar istedi ve `DECISIONS.md`'ye ne yazdınız?
- `spec-reviewer` RED verdiyse hangi gerekçeyle, ajan nasıl düzeltti?
- Hook ajanı geri gönderdi mi? Hangi kural için?
- Bir turun diff'ini seçip kendi cümlelerinizle açıklayın. (Anlama borcu)
