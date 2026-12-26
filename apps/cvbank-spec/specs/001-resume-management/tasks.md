# Görevler: CV Yönetimi

**Girdi:** [spec.md](spec.md), [plan.md](plan.md)

`[P]` ile işaretli görevler birbirinden bağımsızdır ve paralel yürütülebilir. `[US1]` gibi etiketler görevin hangi kullanıcı hikayesine ait olduğunu gösterir.

## Aşama 1 - Kurulum

- [ ] T001 `plan.md` dosyasındaki proje yapısına göre solution'ı ve projeleri oluştur
- [ ] T002 [P] Test projelerine xUnit ve Testcontainers paketlerini ekle
- [ ] T003 [P] MongoDB bağlantı cümlesini `CVBANK_MONGO_CONNECTION` ortam değişkeninden okuyan yapılandırmayı ekle

## Aşama 2 - Temel Yapı

- [ ] T004 `ContactType` enum'unu ve domain istisnalarını *(`DomainValidationException`, `NotFoundException`, `DuplicateContactException`)* oluştur
- [ ] T005 `ProblemDetails` dönen hata filtresini API projesine ekle
- [ ] T006 `IMongoClient` nesnesini singleton olarak kaydet

## Aşama 3 - Kullanıcı Hikayesi 1: CV Oluşturmak *(P1)*

- [ ] T007 [US1] Ad soyad uzunluk kuralı için başarısız birim testlerini yaz *(FR-002)*
- [ ] T008 [US1] `Resume.Create` ve `Resume.Load` metotlarını uygula
- [ ] T009 [US1] `ResumeRepository` için ekleme ve getirme entegrasyon testlerini yaz
- [ ] T010 [US1] `ResumeRepository` ekleme ve getirme metotlarını uygula
- [ ] T011 [US1] `POST /api/resumes` ve `GET /api/resumes/{resumeId}` endpoint'lerini ekle

## Aşama 4 - Kullanıcı Hikayesi 2: İletişim Bilgileri *(P1)*

- [ ] T012 [P] [US2] Her iletişim türünün doğrulama kuralları için başarısız birim testlerini yaz *(FR-005 ile FR-008 arası)*
- [ ] T013 [US2] `Contact.Create` ve `Contact.Load` metotlarını uygula
- [ ] T014 [US2] Kopya iletişim bilgisi kuralını test et ve uygula *(FR-009)*
- [ ] T015 [US2] Aday kimliği almayan iletişim bilgisi ekleme ve silme endpoint'lerini ekle *(FR-010)*

## Aşama 5 - Kullanıcı Hikayesi 3: Sayfalı Listeleme *(P2)*

- [ ] T016 [US3] Sayfalama sınırları için başarısız testleri yaz *(FR-011)*
- [ ] T017 [US3] Repository'ye sayfalı sorguyu ve toplam kayıt sayısını ekle
- [ ] T018 [US3] `GET /api/resumes` endpoint'ini sayfalama parametreleriyle ekle

## Aşama 6 - Kullanıcı Hikayesi 4: Güncelleme *(P2)*

- [ ] T019 [US4] Ad soyad ve iletişim bilgisi güncelleme için başarısız testleri yaz
- [ ] T020 [US4] `PUT` endpoint'lerini ekle *(FR-012, FR-013)*

## Aşama 7 - Son Kontroller

- [ ] T021 Spec'teki tüm kabul senaryolarının bir testle karşılandığını doğrula *(SC-001)*
- [ ] T022 Kodda gizli bilgi bulunmadığını doğrula
