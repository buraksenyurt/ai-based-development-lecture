# Yapay Zeka Kullanım Günlüğü

> Bu dosyayı proje reponuzda `docs/ai-usage-log.md` olarak kopyalayın ve dönem boyunca güncel tutun.

Bu günlük, projede yapay zeka araçlarını nerede kullandığınızı, ürettikleri çıktılardan neyi kabul edip neyi reddettiğinizi ve bunu nasıl doğruladığınızı kayıt altına alır. Dersin [proje değerlendirme rubriğindeki](https://github.com/buraksenyurt/ai-based-development-lecture/blob/main/course-guide.md#puanlama-rubriği) **Yapay Zeka Kullanımı** kriteri bu günlük üzerinden değerlendirilir. Sunumdaki **Koda Hakimiyet** sorularından bazıları da buradaki kayıtlardan seçilebilir.

> **Yapay zeka kullanmak puan kaybettirmez, belgelenmemiş kullanım kaybettirir.** Reddettiğiniz ya da düzelttiğiniz öneriler de değerlidir. Hiç ret içermeyen bir günlük, çıktıların yeterince incelenmediğini düşündürebilir.

## Kurallar

- Her prompt için değil, **anlamlı etkileşimler** için kayıt girin. Örneğin bir özelliği, modülü ya da test setini ajana yazdırdığınızda, bir mimari kararı ya da hata teşhisini yapay zekaya danıştığınızda veya bir öneriyi reddettiğinizde. Her PR *(pull request)* için bir ile üç kayıt genellikle yeterlidir.
- Prompt'un tamamını değil **özetini** yazın. API anahtarı, şifre, bağlantı cümlesi ya da kişisel veri gibi bilgileri günlüğe **asla** eklemeyin.
- Her kaydı, o etkileşime dahil olan takım üyesi tarafından yazılır.
- Kayıtlara sırayla `AI-001`, `AI-002` gibi numaralar verin. PR açıklamalarında bu numaralarla atıfta bulunun.
- Yeni kayıtları dosyanın sonuna ekleyin.

## Proje Özeti

Bu bölümü dönem başında bir kez doldurun ve araç ya da model değiştikçe güncelleyin.

| **Araç** | **Model** | **Kullanım amacı** | **Kullanan üyeler** |
| --- | --- | --- | --- |
| *Örneğin Claude Code* | *Sonnet* | *Kod üretimi ve refactoring* | *Ayşe, Mehmet* |
| | | | |

**Projede bir yapay zeka entegrasyonu var mı?** *(Uygulamanın kendisi bir dil modeli kullanıyor mu? Kullanıyorsa hangi özellikte ve hangi modelle?)*

## Kayıtlar

<!-- Yeni kayıt eklerken aşağıdaki bloğu kopyalayın. -->

### AI-000 · Kısa başlık

- **Tarih ve yazan:**
- **Araç / model:**
- **Amaç:** Ne yapmak istiyordunuz?
- **Prompt özeti:**
- **Sonuç:** Kabul / Kısmen kabul / Ret
- **Gerekçe:** Neyi neden kabul ettiniz, neyi neden reddettiniz ya da düzelttiniz?
- **Doğrulama:** Çıktının doğru olduğundan nasıl emin oldunuz? *(test, manuel deneme, dokümantasyon kontrolü, kod incelemesi vb)*
- **İlgili PR / commit:**

### AI-001 · Örnek: Sipariş servisine retry eklenmesi

- **Tarih ve yazan:** 2027-03-14 · Ayşe
- **Araç / model:** Claude Code · Sonnet
- **Amaç:** Stok servisine yapılan çağrıların geçici ağ hatalarına karşı dayanıklı olması
- **Prompt özeti:** Sipariş servisindeki stok çağrısına Polly ile retry ve circuit breaker ekle, parametre seçimlerini gerekçelendir.
- **Sonuç:** Kısmen kabul
- **Gerekçe:** Stok çağrısındaki retry kabul edildi. Ajan ödeme çağrısına da retry eklemişti. Ödeme isteği idempotent olmadığı için mükerrer ödeme riski nedeniyle bu kısım reddedildi.
- **Doğrulama:** Stok servisi durdurularak manuel olarak denendi ve retry davranışı için bir birim testi eklendi.
- **İlgili PR / commit:** #12

## Dönem Sonu Değerlendirmesi

Proje tesliminden önce bu bölümü takım olarak doldurun.

**Yapay zeka nerede yanıldı?** En az üç örnek verin ve ilgili kayıt numaralarına atıf yapın.

1.
2.
3.

**Yapay zeka en çok nerede işe yaradı?**

**Bir sonraki projede yapay zekayı farklı olarak nasıl kullanırdınız?**
