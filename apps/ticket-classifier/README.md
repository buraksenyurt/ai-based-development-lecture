# Ticket Classifier — Dil Modelini Bir Ürüne Entegre Etmek

Müşteri destek taleplerini bir dil modeli yardımıyla sınıflandıran küçük bir **FastAPI** servisidir. [Bölüm 22](../../chapter-22.md)'nin örnek uygulamasıdır ve gerçek bir LLM entegrasyonunun temel yapı taşlarını gösterir.

| **Konu** | **Nerede?** |
| --- | --- |
| Chat completion, sistem ve kullanıcı mesajları, `temperature` | `app/classifier.py` |
| Sınırlandırılmış döngü ile **araç çağırma** *(tool/function calling)* | `app/classifier.py` -> `_run_tool_phase`, `app/tools.py` |
| JSON Schema ile **yapılandırılmış çıktı** *(structured output)* | `app/schemas.py` -> `classification_response_format` |
| Çıktı doğrulama ve geri bildirimle düzeltme | `app/classifier.py` -> `_run_output_phase` |
| Zaman aşımı *(timeout)*, yeniden deneme *(retry)* ve hata eşleme *(503 / 502)* | `app/classifier.py` -> `_chat`, `build_client`, `app/main.py` |
| **Server-Sent Events** ile streaming | `app/main.py` -> `/tickets/reply/stream` |
| Modelin başarısını ölçen **eval** seti *([Bölüm 23](../../chapter-23.md))* | `evals/` |
| Çalışan bir model gerektirmeyen testler | `tests/` *(senaryolu sahte istemci)* |

---

## Ön Koşullar

| Gereksinim | Açıklama |
| --- | --- |
| **Python** | 3.10 veya üstü |
| **Model sunucusu** | LM Studio, Ollama ya da OpenAI uyumlu herhangi bir uç nokta |
| **Model** | Araç çağırmayı destekleyen bir instruction modeli, örneğin `qwen2.5-7b-instruct` |

> Küçük modeller araç çağırmayı desteklemeyebilir. Bu durumda `LLM_USE_TOOLS=false` ayarı ile servis talebi yalnızca metnine bakarak sınıflandırır.

---

## Kurulum

```bash
cd apps/ticket-classifier
python -m venv .venv
# Windows: .venv\Scripts\activate    Linux/macOS: source .venv/bin/activate
pip install -r requirements-dev.txt
```

## Yapılandırma

Tüm ayarlar ortam değişkenleri ile verilir. Varsayılan değerler LM Studio içindir.

| Değişken | Varsayılan | Açıklama |
| --- | --- | --- |
| `LLM_BASE_URL` | `http://127.0.0.1:1234/v1` | LM Studio adresi. Ollama için `http://localhost:11434/v1` |
| `LLM_API_KEY` | `lm-studio` | Yerel sunucularda herhangi bir değer olabilir, bulut sağlayıcılarda gerçek anahtar gerekir |
| `LLM_MODEL` | `qwen2.5-7b-instruct` | Sunucunun gösterdiği model adı |
| `LLM_TIMEOUT_SECONDS` | `60` | İstek başına zaman aşımı süresi |
| `LLM_MAX_RETRIES` | `2` | SDK'nın üstel bekleme ile yaptığı yeniden deneme sayısı *(bağlantı hataları, 429, 5xx)* |
| `LLM_MAX_TOOL_ROUNDS` | `3` | Araç çağırma döngüsünün üst sınırı |
| `LLM_MAX_VALIDATION_ATTEMPTS` | `2` | Vazgeçmeden önce modelin kaç kez cevap verebileceği |
| `LLM_USE_TOOLS` | `true` | Araç çağırmayı desteklemeyen modeller için `false` yapılır |

## Çalıştırma

```bash
uvicorn app.main:app --reload
```

Swagger arayüzü için `http://127.0.0.1:8000/docs` adresine gidilebilir ya da `requests.http` dosyası *(VS Code REST Client veya JetBrains HTTP Client)* kullanılabilir.

![ticket classifier swagger](ticket_classifier_swagger.png)

```bash
curl -s http://127.0.0.1:8000/tickets/classify \
  -H "Content-Type: application/json" \
  -d '{"customer_email":"ayse@example.com","subject":"Siparişim gelmedi","body":"ORD-1002 numaralı siparişim 9 gündür kargoda."}'

curl -N http://127.0.0.1:8000/tickets/reply/stream \
  -H "Content-Type: application/json" \
  -d '{"customer_email":"mehmet@example.com","subject":"Fatura","body":"Faturamda iki kez ücret alınmış görünüyor."}'
```

Örnek bir çalışma zamanı çıktısı;

![Örnek çalışma zamanı çıktısı](ticket_classifier_runtime.png)

## Testler

```bash
pytest -q
```

Testlerde OpenAI istemcisinin yerine önceden belirlenmiş cevaplar dönen sahte bir istemci *(`tests/fakes.py`)* kullanılır. Böylece testler bir model sunucusuna ihtiyaç duymadan çalışır ve her seferinde aynı sonucu verir.

## Örnek Veri

`samples/tickets.jsonl` dosyası beklenen etiketleri ile birlikte örnek destek talepleri içerir. Bunlardan biri *(`T08`)* bir prompt injection denemesidir. Bu talepler servisi elle denemek için ve modelin cevaplarını değerlendirmeye başlamak için kullanılabilir.

## Değerlendirme *(Evals)*

`evals/` klasörü [Bölüm 23](../../chapter-23.md)'ün örneğidir. Servisin 30 etiketli taleple ne kadar doğru çalıştığını ölçer.

```bash
# Model gerektirmeyen anahtar kelime sınıflandırıcısı
python -m evals.run --target keyword --repeats 1

# Yapılandırılmış modelle, her vaka 3 kez
python -m evals.run --target llm --repeats 3 --out evals/reports/candidate.json

# Eşikleri ve varsa evals/baseline.json dosyasına göre gerilemeyi kontrol eder
python -m evals.gate evals/reports/candidate.json

# Hakem modeli insan etiketleriyle karşılaştırır (JUDGE_MODEL ortam değişkeni ile)
python -m evals.judge
```

| Dosya | Açıklama |
| --- | --- |
| `golden.jsonl` | `samples/tickets.jsonl` ile birlikte kullanılan 22 etiketli vaka |
| `run.py` | Veri setini çalıştırır, metrikleri ve başarısız vakaları raporlar |
| `metrics.py` | Precision, recall, Wilson güven aralığı ve Cohen's kappa |
| `checks.py` | Etiket gerektirmeyen kural tabanlı kontroller |
| `keyword_baseline.py` | Karşılaştırma için dil modeli kullanmayan sınıflandırıcı |
| `gate.py`, `thresholds.json` | CI hattı için kalite geçidi ve eşikler |
| `judge.py`, `judge_labels.jsonl` | Cevap taslakları için hakem model ve kalibrasyon etiketleri |

`--out` verildiğinde tamamlanan her vaka `.partial.jsonl` uzantılı bir ara dosyaya yazılır. Ölçüm yarıda kesilirse aynı komut kaldığı yerden devam eder. Model, veri seti, prompt ya da tekrar sayısı değişmişse baştan başlar. Rapor, modelin yazdığı özet ve gerekçeleri de içerir.

`evals.run` ve `evals.judge`, model sunucusuna ulaşılamadığında `2` çıkış kodu döner. `evals.gate`, kalite yetersizse `1` döner.

## Durum Kodları

| Kod | Anlamı |
| --- | --- |
| `200` | Geçerli bir sınıflandırma döndü |
| `422` | Talebin kendisi geçersiz, model hiç çağrılmadı |
| `502` | Model cevap verdi ama geçerli bir sınıflandırma üretmedi ya da isteği reddetti |
| `503` | Model sunucusuna ulaşılamıyor, zaman aşımına uğradı ya da aşırı yüklü *(`Retry-After` başlığı eklenir)* |
