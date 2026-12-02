# LibraryLab - Okul Kütüphanesi Kuralları (SPEC)

> Bu dosyayı biz yazarız; döngü boyunca ajan değiştiremez.
> Kabul testleri (`tests/LibraryLab.AcceptanceTests`) bu kuralların makinenin doğrulayabileceği karşılığıdır.
> Test ile SPEC çelişirse kararı biz veririz (bkz. `LOOP.md` → Dur).

Okulumuzun kütüphanesinde öğrenciler ve öğretim üyeleri kitap ödünç alır, iade eder, süresini uzatır; rafta
kalmamış bir kitap için de sıraya girebilir. Aşağıdaki kurallar bunu anlatır. Tüm işlemler `LibraryService` üzerinden yapılır ve "bugün" her işlemde parametre olarak verilir; sistem saatine (`DateTime.Now`) erişilmez.

## 1. Madde - Katalog ve Üyeler (F0)

- Bir kitap ISBN ile tanımlanır ve en az 1 kopyası olmalıdır.
- Üyeler `Standard` (öğrenci) veya `Premium` (öğretim üyesi) tipindedir.

## 2. Madde - Ödünç Alma (F1)

- Üye, ödünç verilebilir kopyası olan bir kitabı ödünç alabilir. Ödünç alınan kopya, iade edilene kadar başkasına verilemez.
- Ödünç verilebilir kopya yoksa işlem `BookUnavailableException` ile reddedilir.
- Bilinmeyen üye `MemberNotFoundException`, bilinmeyen kitap `BookNotFoundException` ile reddedilir.
- **Ödünç süresi** Standard üye için **14 gündür**. Son iade tarihi = ödünç alma tarihi + ödünç süresi.

## 3. Madde - Üye Limitleri (F2)

| Üye tipi | Ödünç süresi | En fazla aktif ödünç |
| --- | --- | --- |
| Standard (öğrenci) | 14 gün | 3 |
| Premium (öğretim üyesi) | 21 gün | 5 |

- Limiti aşan istek `LoanLimitExceededException` ile reddedilir; bu durumda kitabın stoğu değişmez.
- Bir üye aynı kitabın ikinci kopyasını aynı anda ödünç alamaz (`DuplicateLoanException`).

## 4. Madde - İade ve Gecikme Ücreti (F3)

- İade edilen ödünç aktif olmaktan çıkar, kopya tekrar ödünç verilebilir hale gelir ve üyenin limitinden düşer.
- Son iade tarihinden sonraki her gün için **2,50 TL** gecikme ücreti alınır. Son iade günü yapılan iade gecikmeli sayılmaz.
- Gecikme ücreti bir ödünç için en fazla **50,00 TL** olabilir.
- Aktif olmayan (bilinmeyen ya da zaten iade edilmiş) bir ödünç için iade `LoanNotFoundException` ile reddedilir.

## 5. Madde - Süre Uzatma (F4)

- Aktif bir ödünç en fazla **2 kez** uzatılabilir.
- Uzatma, son iade tarihini **mevcut son iade tarihinden itibaren** bir ödünç süresi kadar ileri taşır.
- Son iade tarihi geçmiş bir ödünç uzatılamaz.
- Uzatılamayan her durum `RenewalNotAllowedException` ile reddedilir.

## 6. Madde - Rezervasyon Kuyruğu (F5)

- Ödünç verilebilir kopyası olan bir kitap rezerve edilemez; o kitabı zaten elinde tutan üye de rezervasyon yapamaz
  (`ReservationNotAllowedException`).
- Rezervasyonlar geliş sırasına göre bir kuyruk oluşturur; `Reserve` üyenin kuyruktaki sırasını döner (1'den başlar).
- Rezervasyonu olan bir kitap iade edildiğinde kopya **kuyruğun başındaki üye için ayrılır**: diğer üyeler için ödünç
  verilebilir sayılmaz. Kuyruğun başındaki üye kitabı ödünç aldığında rezervasyonu kapanır.
- Bekleyen rezervasyonu olan bir kitabın ödüncü uzatılamaz.
