# Kararlar (ADR-lite)

Döngünün durduğu ve **bizim karar verdiğimiz** noktalar burada kalıcı hale getirilir. Böylece bir sonraki tur
(ya da bir sonraki ajan) aynı niyeti yeniden tahmin etmek zorunda kalmaz (*Niyet Borcu / Intent Debt*).

Şablon:

```markdown
## K-00N - <başlık> (YYYY-AA-GG)
Bağlam: <hangi tur, hangi test/SPEC çelişkisi>
Seçenekler: <A ...> / <B ...>
Karar: <seçilen seçenek>
Gerekçe: <neden>
Etkisi: <hangi dosyaları biz değiştirdik; tests.lock yenilendi mi?>
```

<!-- Kararlar bu satırın altına eklenir. -->
