# CV Bank - Spec-Driven Development Örneği

[Bölüm 21 - Spec-Driven Development ve Context Engineering](../../chapter-21.md) için hazırlanmış örnek spesifikasyon dosyalarıdır. [Bölüm 02](../../chapter-02.md)'de [`lesson01`](../lesson01/) altında yalnızca bir mimari özet ve bir domain tasarım dokümanıyla ürettiğimiz CV Bank prototipini, bu kez **GitHub Spec Kit** klasör yapısına uygun dokümanlarla yeniden tarif ediyoruz.

> Bu klasörde uygulama kodu yoktur. Kodu bu dokümanları bir kodlama ajanına vererek üretmek bölümün alıştırmalarından biridir.

## Dosyalar

| **Dosya** | **Spec Kit Adımı** | **İçerik** |
| --- | --- | --- |
| [`AGENTS.md`](AGENTS.md) | - | Bu klasörde çalışan her kodlama ajanının okuyacağı kalıcı talimatlar |
| [`.specify/memory/constitution.md`](.specify/memory/constitution.md) | `/speckit.constitution` | Proje boyunca değişmeyen ilkeler |
| [`specs/001-resume-management/spec.md`](specs/001-resume-management/spec.md) | `/speckit.specify`, `/speckit.clarify` | Ne yapılacağı ve neden yapılacağı *(teknolojiden bağımsız)* |
| [`specs/001-resume-management/plan.md`](specs/001-resume-management/plan.md) | `/speckit.plan` | Nasıl yapılacağı *(teknoloji, mimari ve tasarım kararları)* |
| [`specs/001-resume-management/tasks.md`](specs/001-resume-management/tasks.md) | `/speckit.tasks` | Küçük ve doğrulanabilir görev listesi |

## Bölüm 02'deki Bulgular ve Spec'teki Karşılıkları

| **Bölüm 02'deki Bulgu** | **Spec'teki Karşılığı** |
| --- | --- |
| Telefon ve posta adresi için doğrulama kuralı yoktu. | FR-006, FR-007 |
| E-posta doğrulaması zayıftı. | FR-005 |
| Sosyal ağ adresi her türlü URI şemasını kabul ediyordu. | FR-008 |
| Skills alanı yorumda geçiyor ama kodda yoktu. | Kapsam Dışı bölümü |
| `RelatedUser` değeri istemciden alınıyordu. | FR-010 |
| Sayfalama ve güncelleme endpoint'i yoktu. | FR-011, FR-012, FR-013 |
| Kayıtlar reflection ile yükleniyordu. | Constitution İlke II, plan.md *Kalıcılık* kararı |
| Bağlantı bilgisi `appsettings.json` dosyasındaydı. | Constitution İlke V |

## Spec Kit ile Kullanmak

```bash
# Klasörü boş bir çalışma dizinine kopyaladıktan sonra
uvx --from git+https://github.com/github/spec-kit.git specify init .
```

`init` komutu hangi kodlama ajanını kullanacağımızı sorar ve ilgili komut dosyalarını oluşturur. Ardından ajanın oturumunda `/speckit.clarify`, `/speckit.analyze` ve `/speckit.implement` komutlarıyla bölümdeki alıştırmalara devam edebiliriz.
