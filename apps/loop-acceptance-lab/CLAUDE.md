# LibraryLab - Döngü Laboratuvarı

Bu klasör, *Loop Engineering* dersinin uygulama laboratuvarıdır. Konu bir okul kütüphanesi: öğrenciler ve
öğretim üyeleri kitap ödünç alır, iade eder, süre uzatır ve rezervasyon yapar. Uygulama (`src/LibraryLab.Domain`),
dersi yürüten ekibin yazdığı kabul testlerine (`tests/`) göre tur tur geliştirilir.

- İş kuralları: `SPEC.md` (ekibin niyeti)
- Döngü kuralları: `LOOP.md` (hedef, tur adımları, durma koşulları, yasaklar)
- Döngünün hafızası: `PROGRESS.md` (her tur sonunda bir kayıt)
- Ekibin verdiği kararlar: `DECISIONS.md`
- Ölçüm: `dotnet run scripts/loop.cs -- measure`
- Derleme/test: `dotnet build LibraryLab.slnx`, `dotnet test LibraryLab.slnx`

Kod stili: .NET 10, C# 14, nullable açık. Küçük ve isimleri niyeti anlatan metotlar tercih edilir; sihirli sayılar
yerine adlandırılmış sabitler (ör. `LoanPeriod`, `DailyLateFee`) kullanılır. Domain dışı bağımlılık (veritabanı,
saat, dosya sistemi) eklenmez; tüm durum `LibraryService` içinde bellekte tutulur.
