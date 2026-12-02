# Döngü İlerleme Kaydı

Her tur sonunda aşağıdaki şablonla yeni bir kayıt eklenir. En yeni kayıt en alta yazılır.
Değerler `dotnet run scripts/loop.cs -- measure` çıktısından alınır.

```markdown
## Tur N - YYYY-AA-GG
Özellik: F? - <SPEC bölüm adı>
Geçen testler: X/T → Y/T
Tamamlanan özellikler: F0, F1, ...
Reviewer: ONAY | RED (<kısa gerekçe>)
Durum: TAMAM | BLOKE
Not: <karar, gözlem ya da çelişkinin somut örneği>
```

`BLOKE` bir kaydı çözdüğümüzde aynı kaydın altına `Karar: K-00N - <özet>` satırını ekler ve gerekçeyi
`DECISIONS.md`'ye yazar. `Karar:` satırı olmayan `BLOKE` kayıt döngüyü durdurur.

## Tur 0 - Başlangıç
Özellik: -
Geçen testler: 3/28
Tamamlanan özellikler: F0
Reviewer: -
Durum: TAMAM
Not: Başlangıç ölçümü `loop.cs setup` ile alındı. F1-F5 iskelet halinde (NotImplementedException).
