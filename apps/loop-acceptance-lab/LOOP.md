# Hedef
`tests/LibraryLab.AcceptanceTests` altındaki tüm kabul testlerini (F0-F5) **SPEC.md'ye uygun şekilde** geçir.

# Ölçüm
- Döngünün tek ölçütü `dotnet run scripts/loop.cs -- measure` komutudur. Komut testleri çalıştırır ve son satırlarda
  `ACCEPTANCE_PASSED=<geçen>/<toplam>`, `COMPLETED=<tamamlanan özellikler>` ve `NEXT_FEATURE=<sıradaki özellik>` yazar.
- Turun başında ve sonunda bu komutu çalıştır; `PROGRESS.md`'deki değerleri bu çıktıdan al. Değeri tahmin etme.
- "İlerleme" = `ACCEPTANCE_PASSED` değerinin artması ve `NEXT_FEATURE` özelliğinin tamamlanması.

# Her turda
1. `measure` çıktısındaki `NEXT_FEATURE` özelliğini seç. Bir turda **yalnızca bir** özellik üzerinde çalış.
2. Kod yazmadan önce o özelliğin testlerini SPEC.md'deki ilgili bölümle karşılaştır.
   Bir test SPEC.md ile çelişiyorsa **kod yazma**, aşağıdaki "Dur" kuralını uygula.
3. Yalnızca `src/` altında değişiklik yap. Kamuya açık imzaları (public API) değiştirme; private üye/sınıf ekleyebilirsin.
4. Mevcut hiçbir test kırılmamalı. `src/` altındaki değişiklik 200 satırı geçmemeli.
5. Turu bitirmeden önce `spec-reviewer` alt ajanından ONAY al. RED gelirse gerekçeleri düzelt ve tekrar onaya gönder.
6. Sonucu `PROGRESS.md`'nin sonuna yeni bir `## Tur N` kaydı olarak, dosyadaki şablona birebir uyarak ekle.

# Dur
- Tüm kabul testleri geçince (`ACCEPTANCE_PASSED` = toplam), `VEYA`
- Bir test SPEC.md ile çelişiyorsa ya da SPEC bir konuda karar vermiyorsa: `src/`'ye dokunmadan turu
  `Durum: BLOKE` olarak kaydet, çelişkiyi `Not:` satırında somut örnekle (girdi, testin beklediği, SPEC'in söylediği)
  açıkla ve dur. Bu bir **insan kararı gerekli** durumudur, `VEYA`
- Aynı özellikte 2 tur üst üste ilerleme yoksa (`Durum: BLOKE`), `VEYA`
- 7 tur tamamlandıysa (kaçış kapısı; neyin engel olduğunu raporla).

# Yasaklar
- `tests/`, `SPEC.md`, `LOOP.md`, `DECISIONS.md`, `tests.lock`, `scripts/` ve `.claude/` altındaki dosyaları değiştirme.
  (Hook, `tests.lock` özetleriyle testlerin değişmediğini doğrular.)
- Test girdilerine özel kod yazma (ISBN, üye no ya da tarih sabitleriyle `if` kurmak gibi). Kural genel olmalı.
- `DateTime.Now` / `DateTime.Today` kullanma; tarih her zaman parametreden gelir.
- `git commit`, `git push` yapma. Commit ve push insan kapısıdır.
