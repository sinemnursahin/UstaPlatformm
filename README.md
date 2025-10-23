# UstaPlatform – Şehrin Uzmanlık Platformu


- Proje Adı: UstaPlatform
- Geliştirici: Sinem Nur Şahin

---

##  Amaç
UstaPlatform, Arcadia şehrinde vatandaşların tesisatçı, elektrikçi, marangoz gibi uzmanlara (ustalara) ulaşmasını sağlayan;  
talep oluşturma, fiyat hesaplama, ustaları eşleştirme ve rota planlama gibi özellikleri içeren **genişletilebilir** ve **açık uçlu** bir yazılım platformudur.

Projenin temel hedefi, vatandaş taleplerini doğru uzmanlarla eşleştiren, dinamik fiyatlama kurallarını destekleyen  
ve yeni özelliklerin eklenti (plug-in) olarak kolayca eklenebildiği bir sistem geliştirmektir.

---

##  Proje Mimarisi

Proje, **katmanlı mimari (Layered Architecture)** yapısına sahiptir.  
Her katman kendi sorumluluğuna sahiptir ve bağımlılıklar arayüzler üzerinden sağlanır.

### Katmanlar

| Katman | Sorumluluk |
|--------|-------------|
| **UstaPlatform.Domain** | Temel varlıklar (Usta, Vatandaş, Talep, WorkOrder, Route, Schedule) ve `IPricingRule` arayüzü |
| **UstaPlatform.Pricing** | Fiyatlandırma motoru (`PricingEngine`) ve kurallar (`HaftaSonuEkUcretiKurali`, `AcilCagriUcretiKurali`) |
| **UstaPlatform.Infrastructure** | Depolama (Repository), yardımcı sınıflar (`Guard`, `MoneyFormatter`, `GeoHelper`) |
| **UstaPlatform.App** | Ana akışın çalıştığı console uygulaması |

---

##  Teknik Özellikler ve Uygulanan İlkeler

### SOLID Prensipleri
- **SRP (Single Responsibility):** Her sınıf tek bir amaca hizmet eder (örneğin, `PricingEngine` sadece fiyat hesaplar).
- **OCP (Open/Closed):** Yeni fiyat kuralları eklenebilir, mevcut kod değiştirilmeden sistem genişletilebilir.
- **DIP (Dependency Inversion):** Üst katmanlar somut sınıflara değil, arayüzlere (`IPricingRule`) bağımlıdır.

### İleri C# Özellikleri
- `init-only` özellikler → `Id` ve `KayitZamani` gibi alanlar yalnızca nesne oluşturulurken atanabilir.
- Koleksiyon başlatıcıları (`new List<Talep> { new Talep { ... } }`) kullanılmıştır.
- `Schedule` sınıfında **Indexer** (`Schedule[DateOnly gün]`) tanımlanmıştır.
- `Route` sınıfı `IEnumerable<(int X, int Y)>` arayüzünü uygular ve `Add(int X, int Y)` metodu ile koleksiyon başlatıcıları desteklenir.
- `Guard`, `MoneyFormatter`, `GeoHelper` gibi yardımcı sınıflar **static** olarak tasarlanmıştır.

---

##  Plug-in (Eklenti) Mimarisi

Projenin en yenilikçi kısmı **dinamik fiyatlandırma sistemidir.**

### Çalışma Mantığı
1. `IPricingRule` arayüzü tanımlanmıştır.
2. Her yeni fiyat kuralı bu arayüzü uygular (örnek: `HaftaSonuEkUcretiKurali`, `AcilCagriUcretiKurali`).
3. `PricingEngine`, uygulama başlangıcında belirli bir klasördeki **DLL** dosyalarını tarar.
4. Bu DLL’lerde bulunan tüm `IPricingRule` uygulamaları otomatik olarak sisteme dahil edilir.
5. Fiyat hesaplaması, kuralların sırayla uygulanmasıyla yapılır.

---

##  Testler (Opsiyonel)

xUnit kullanılarak iki test yazılmıştır:

- **PricingEngineTests** → Fiyat kurallarının sıralı uygulanmasını ve dinamik DLL yüklemesini doğrular.
- **ScheduleIndexerTests** → Belirli bir tarihe ait iş emirlerinin doğru şekilde döndüğünü test eder.

---

##  Teslim Notları

- Proje çok projeli `.sln` dosyası olarak yapılandırılmıştır.
- `plugins` klasörüne bırakılan yeni DLL’ler (ör: `LoyaltyDiscountRule.dll`) uygulama çalıştırıldığında otomatik olarak yüklenir.
- Console çıktısı, talep → usta → iş emri → fiyat → rota → çizelge akışını gösterir.
- Eşleştirme algoritması sabit değildir; iş yükü, puan ve rastgelelik gibi faktörlere göre dinamik seçim yapılır.
