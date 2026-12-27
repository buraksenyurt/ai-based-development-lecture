# Özellik Spesifikasyonu: CV Yönetimi

**Özellik Klasörü:** `001-resume-management`
**Durum:** Taslak

## Kullanıcı Senaryoları *(User Stories)* ve Testler

### Kullanıcı Hikayesi 1 - CV Oluşturmak *(Öncelik: P1)*

Bir aday, adını ve soyadını girerek sistemde kendisine ait bir CV oluşturur.

**Neden bu öncelik:** Diğer tüm işlemler var olan bir CV'ye ihtiyaç duyar.

**Bağımsız test:** Yalnızca bu hikaye uygulandığında bile bir CV oluşturulup kimliğiyle geri okunabilir.

**Kabul Senaryoları *(Acceptance Criteria)*:**

1. **Given** adı ve soyadı 10 ile 100 karakter arasında olan bir aday, **When** CV oluşturma isteği gönderdiğinde, **Then** yeni bir CV oluşturulur ve CV'nin kimliği döner.
2. **Given** adı ve soyadı 10 karakterden kısa olan bir aday, **When** CV oluşturma isteği gönderdiğinde, **Then** istek doğrulama hatasıyla reddedilir.

---

### Kullanıcı Hikayesi 2 - İletişim Bilgisi Eklemek ve Kaldırmak *(Öncelik: P1)*

Aday, CV'sine e-posta, telefon, posta adresi ve sosyal ağ adresi gibi iletişim bilgileri ekler ve gerektiğinde kaldırır.

**Neden bu öncelik:** İletişim bilgisi olmayan bir CV işe alım süreci için kullanışsızdır.

**Bağımsız test:** Var olan bir CV'ye her türden bir iletişim bilgisi eklenip kaldırılabilir.

**Kabul Senaryoları *(Acceptance Criteria)*:**

1. **Given** var olan bir CV, **When** geçerli bir e-posta adresi eklendiğinde, **Then** iletişim bilgisi CV'ye eklenir.
2. **Given** var olan bir CV, **When** `javascript:alert(1)` değeri sosyal ağ adresi olarak eklenmek istendiğinde, **Then** istek doğrulama hatasıyla reddedilir.
3. **Given** var olmayan bir CV kimliği, **When** iletişim bilgisi eklenmek istendiğinde, **Then** istek "bulunamadı" hatasıyla reddedilir.

---

### Kullanıcı Hikayesi 3 - CV'leri Listelemek *(Öncelik: P2)*

İşe alım uzmanı sistemdeki CV'leri sayfa sayfa listeler.

**Neden bu öncelik:** CV sayısı arttıkça tüm kayıtları tek seferde getirmek hem yavaş hem de kullanışsızdır.

**Kabul Senaryoları *(Acceptance Criteria)*:**

1. **Given** sistemde 45 CV, **When** sayfa boyutu 20 olan ikinci sayfa istendiğinde, **Then** 20 CV ve toplam kayıt sayısı olarak 45 döner.
2. **Given** herhangi bir sayıda CV, **When** sayfa boyutu 100'den büyük istendiğinde, **Then** istek doğrulama hatasıyla reddedilir.

---

### Kullanıcı Hikayesi 4 - CV ve İletişim Bilgilerini Güncellemek *(Öncelik: P2)*

Aday, CV'sindeki ad soyad bilgisini ve var olan bir iletişim bilgisinin değerini günceller.

**Kabul Senaryoları *(Acceptance Criteria)*:**

1. **Given** var olan bir CV, **When** geçerli yeni bir ad soyad gönderildiğinde, **Then** CV güncellenir.
2. **Given** var olan bir iletişim bilgisi, **When** türünün kurallarına uymayan yeni bir değer gönderildiğinde, **Then** istek doğrulama hatasıyla reddedilir ve eski değer korunur.

---

### Kenar Durumlar *(Edge Cases)*

- Var olmayan bir CV silinmek istendiğinde ne olur? → "Bulunamadı" hatası döner.
- Bir CV'de aynı türde ve aynı değerde iki iletişim bilgisi olabilir mi? → Hayır, ikinci ekleme isteği çakışma hatasıyla reddedilir.
- Aynı e-posta adresi farklı adaylara ait iki ayrı CV'de kullanılabilir mi? → [NEEDS CLARIFICATION: Aynı e-posta adresinin birden fazla CV'de kullanılmasına izin verilecek mi?]

## Gereksinimler *(Requirements)*

### Fonksiyonel Gereksinimler *(Functional Requirements)*

- **FR-001**: Sistem, ad soyad bilgisiyle yeni bir CV oluşturabilmelidir.
- **FR-002**: Ad soyad bilgisi en az 10, en fazla 100 karakter olmalıdır.
- **FR-003**: Sistem, kimliği verilen bir CV'yi tüm iletişim bilgileriyle birlikte getirebilmelidir.
- **FR-004**: Bir iletişim bilgisinin türü yalnızca `Email`, `Phone`, `PostalAddress` veya `SocialUrl` olabilir.
- **FR-005**: E-posta adresleri geçerli bir e-posta adresi biçiminde olmalıdır. `@` işaretinden önce ve sonra en az bir karakter bulunmalı, alan adı en az bir nokta içermelidir.
- **FR-006**: Telefon numaraları uluslararası **E.164** biçiminde olmalıdır *(örneğin `+905551112233`)*.
- **FR-007**: Posta adresleri en az 10, en fazla 250 karakter olmalıdır.
- **FR-008**: Sosyal ağ adresleri yalnızca `https` veya `http` şemasıyla başlayan mutlak adresler olabilir.
- **FR-009**: Bir CV'de aynı türde ve aynı değerde birden fazla iletişim bilgisi bulunamaz.
- **FR-010**: Bir iletişim bilgisinin hangi adaya ait olduğu, bağlı olduğu CV'den belirlenir ve istemciden alınmaz.
- **FR-011**: CV listesi sayfalı olarak dönmelidir. Varsayılan sayfa boyutu 20, en büyük sayfa boyutu 100'dür. Yanıt toplam kayıt sayısını da içerir.
- **FR-012**: Sistem, bir CV'nin ad soyad bilgisinin güncellenmesine izin vermelidir.
- **FR-013**: Sistem, var olan bir iletişim bilgisinin değerinin güncellenmesine izin vermelidir.
- **FR-014**: Sistem, bir CV'nin ve bir iletişim bilgisinin silinmesine izin vermelidir.

### Temel Varlıklar *(Core Entities)*

- **Resume**: Bir adaya ait CV. Kimliği, adayın ad soyad bilgisi ve iletişim bilgilerini içerir.
- **Contact**: Bir CV'ye bağlı iletişim bilgisi. Kimliği, türü ve değeri vardır.

### Kapsam Dışı *(Out of Scope)*

- Yetenekler *(skills)*, iş deneyimi ve eğitim bilgileri bu özelliğin kapsamında değildir ve ayrı bir spesifikasyonla ele alınacaktır.
- Kimlik doğrulama ve yetkilendirme bu özelliğin kapsamında değildir.

## Başarı Kriterleri *(Success Criteria)*

- **SC-001**: Tüm kabul senaryoları otomatik testlerle doğrulanır.
- **SC-002**: Bir CV listesi isteği, kayıt sayısından bağımsız olarak en fazla 100 CV döndürür.
- **SC-003**: Doğrulama kuralları sıkılaştırıldığında daha önce kaydedilmiş CV'ler okunmaya devam edebilir.
