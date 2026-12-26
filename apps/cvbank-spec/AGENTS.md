# AGENTS.md

Bu dosya, CV Bank projesinde çalışan kodlama ajanları için kalıcı talimatları içerir.

## Proje

- CV kayıtlarını yöneten bir REST API. Gereksinimler `specs/` klasöründedir.
- Değişmeyen ilkeler `.specify/memory/constitution.md` dosyasındadır. Bu ilkelerle çelişen bir değişiklik yapma.

## Çalışma Şekli

- Kod yazmadan önce ilgili `spec.md`, `plan.md` ve `tasks.md` dosyalarını oku.
- Spec ile kod arasında bir çelişki görürsen kodu değil, önce bunu bana bildir. Spec güncellenmeden kodu değiştirme.
- Spec'te `[NEEDS CLARIFICATION]` ile işaretli bir madde varsa tahmin yürütme, soru sor.
- Görevleri `tasks.md` dosyasındaki sırayla, her seferinde tek bir görev olacak şekilde uygula ve tamamlanan görevi işaretle.

## Komutlar

- Derleme: `dotnet build -warnaserror`
- Birim testleri: `dotnet test --filter "Category!=Integration"`
- Entegrasyon testleri *(Docker gerektirir)*: `dotnet test --filter "Category=Integration"`

## Kodlama Kuralları

- Nullable reference types açıktır.
- Asenkron metotlar `Async` son ekiyle biter ve `CancellationToken` alır.
- Testler xUnit ile yazılır, isimlendirme `Metot_Durum_BeklenenSonuc` biçimindedir.
- Yeni bir arayüz, fabrika ya da soyut sınıf eklemeden önce neden gerektiğini açıkla.

## Güvenlik

- Bağlantı cümlesi, şifre ve token gibi bilgileri koda ya da yapılandırma dosyalarına yazma. Ortam değişkenlerini kullan.
- Var olduğundan emin olmadığın bir NuGet paketini ekleme.
