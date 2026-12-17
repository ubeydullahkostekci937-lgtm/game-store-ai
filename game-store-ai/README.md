# GameStore AI — 28 Oyunlu 2D/3D Web Oyun Mağazası, Arcade Platformu ve Yerel AI Ekosistemi

**Yapay Zeka Destekli Yazılım Geliştirme** dersi (`buraksenyurt/ai-based-development-lecture`) kapsamında geliştirilen **GameStore AI**, başlangıçta **P0006 (Oyun Mağazası / Steam Clone)** ve **P0014 (Yılan & 2048)** hedefleriyle iki oyunlu bir prototip olarak yola çıkmış; düzenli ekip buluşmaları ve iteratif geliştirme turlarıyla **28 adet tarayıcıda anında oynanabilir 2D, FPS, 2 Kişilik ve Three.js 3D oyununu**, canlı liderlik tablolarını, kullanıcı/yönetici yetkilendirmesini, kampanya ve yorum yönetimini, PostgreSQL 16 kalıcılığını ve **LM Studio yerel yapay zeka asistanını** tek çatı altında birleştiren kapsamlı bir tam yığın (full-stack) platforma dönüşmüştür.

---

## 1. Projenin Gelişim Hikayesi: 2 Oyunlu Prototipten 28 Oyunlu 2D/3D Platforma

| Evrim Aşaması | Kapsam ve Kazanımlar |
| :--- | :--- |
| **Aşama 1 — Çekirdek Mağaza ve İlk 2 Oyun** | Steam benzeri mağaza/kütüphane fikri ile HTML5 Canvas üzerinde çalışan ilk iki oyun (**Neon Yılan** ve **2048 Strateji Küpleri**) ve temel `.NET` Clean Architecture iskeleti kuruldu. |
| **Aşama 2 — 10 Klasik 2D Arcade & Zeka Kataloğu** | Hafıza Kartları, Flappy Neon, Pong AI, Mayın Tarlası, Tuğla Kırma, Blok Matrisi (Tetris / P0013), Uzay Savunması ve Sudoku eklenerek klasik 2D katalog 10 oyuna çıkarıldı. |
| **Aşama 3 — Animasyonlu 2D, FPS ve Lokal 2 Kişilik Oyunlar** | Parçacık efektli animasyonlu oyunlar (Neon Koşucu, Asteroid Avcısı, Galaksi Baloncuk), nişangah/headshot kombolu **Kantır: Dust Arena (FPS)** ve aynı klavyede oynanan 3 adet **2 Kişilik** oyun (Neon Hava Hokeyi, Tank Düellosu, İkili Yılan Yarışı) eklendi. |
| **Aşama 4 — Three.js ile 11 Gerçek Zamanlı 3D Oyun** | **Three.js** entegrasyonu ile 9 tek kişilik ve 2 iki kişilik 3D oyun (3D Neon Tünel Yarışı, 3D Uzay Savaşçısı, City Bloxx 3D, Dino 3D: Meteor Kıyameti, Kafa Topu 3D, İkili Çatışma 3D vb.) platforma kazandırıldı. |
| **Aşama 5 — Kurumsal Mühendislik, Güvenlik ve Yerel AI Sertleştirmesi** | PBKDF2-SHA256 parola özetleme, HMAC-SHA256 imzalı JWT, rol bazlı Admin Paneli, P0006 kampanya/yorum API'leri, `x-request-id` hata yönetimi, Prompt Injection korumalı LM Studio asistanı, OpenTelemetry/Aspire Dashboard, SonarQube taraması, ADR kayıtları ve xUnit negatif yol testleri tamamlandı. |

---

## 2. Platform Modülleri ve Güncel Özellikler

- **Mağaza Kataloğu, Filtreleme ve Sayfalama:** 28 oyunluk katalog; kategori/tür filtreleme (`genre`), metin arama (`search`), sayfalama (`page`, `pageSize`), oyun detay görünümü, kapak/ikon görselleri ve aktif kampanya indirim fiyatlarıyla sunulur.
- **Kişisel Kütüphane ve Tam Ekran Oyun Sahnesi:** Kullanıcılar oyunları kütüphanelerine ekleyip çıkarabilir, hiçbir kurulum yapmadan doğrudan tarayıcıda (normal veya tam ekran modda) oynayabilir.
- **Canlı Liderlik Tablosu ve Otomatik Skor Kaydı:** Oyun bittiğinde elde edilen skor otomatik olarak `POST /api/scores` ucuna gönderilir ve oyun bazlı liderlik tablolarında (`GET /api/scores/leaderboard/{gameId}`) anlık sıralanır.
- **Kullanıcı Yorumları, Puanlama ve Kampanya Yönetimi:** 1–5 yıldız puanlama, kullanıcı yorumu ekleme, otomatik ortalama puan güncelleme ve yalnızca `ADMIN` yetkisiyle oluşturulan tarih aralıklı indirim kampanyaları (`%1–%90`).
- **Hesap ve Rol Bazlı Yönetici Paneli (`USER` / `ADMIN`):** Kayıt, giriş, yönetici girişi, kullanıcı listesi, mağazaya yeni oyun ekleme ve PostgreSQL veritabanı şema/veri yönetimi.
- **LM Studio Yerel Yapay Zeka Asistanı:** Oyuncunun favori türlerine ve skor geçmişine göre Türkçe strateji/oyun önerisi üretir, oyun yorumlarını tek paragrafta özetler; Prompt Injection koruması ve erişim kesintisinde güvenli fallback sağlar.

---

## 2.5. Arayüz ve Oyun Vitrini Görselleri

Aşağıdaki görseller doğrudan `index.html` / `frontend/public/arcade.html` arayüzündeki gerçek mağaza ve 28 oyunluk katalog varlıklarından oluşturulmuş olup depo içinde `docs/images/` dizininde barındırılmaktadır:

### Mağaza Ana Vitrin Banner'ı
![GameStore AI Mağaza Vitrini](docs/images/01-store-hero-banner.jpg)

### Three.js 3D ve Lokal 2 Kişilik Oyun Kataloğu (14 Oyun)
![GameStore AI 3D ve 2 Kişilik Oyun Vitrini](docs/images/02-3d-and-multiplayer-showcase.png)

### Klasik 2D Arcade, Bulmaca ve FPS Oyun Kataloğu (14 Oyun)
![GameStore AI 2D ve FPS Oyun Vitrini](docs/images/03-classic-2d-and-fps-showcase.png)

---

## 3. Güncel 28 Oyunluk Katalog Özeti

Platformdaki tüm oyunlar `scripts/init-db.sql` içinde kayıtlıdır ve `index.html` / `frontend/public/arcade.html` üzerinden doğrudan oynanabilir (ayrıca `SnakeGame.tsx` ve `Game2048.tsx` bağımsız React/Next.js bileşenleri olarak da sunulur):

| Kategori | Adet | Oyunlar (Kod / Başlık) | Öne Çıkan Mekanik ve Teknoloji |
| :--- | :---: | :--- | :--- |
| **Klasik 2D Arcade, Bulmaca ve Strateji** | 10 | `snake` Neon Yılan, `2048` 2048 Strateji Küpleri, `memory` Hafıza Kartları, `flappy` Flappy Neon, `pong` Pong AI, `minesweeper` Mayın Tarlası, `breakout` Tuğla Kırma, `tetris` Blok Matrisi (P0013), `invaders` Uzay Savunması, `sudoku` Sudoku | HTML5 Canvas 2D, ızgara/çarpışma fiziği, yapay zeka rakip (Pong AI), tetromino döndürme ve anlık skor gönderimi. |
| **Animasyonlu 2D ve FPS** | 4 | `runner` Neon Koşucu, `asteroids` Asteroid Avcısı, `bubble` Galaksi Baloncuk, `kantir` Kantır: Dust Arena (FPS) | Parallax synthwave arka plan, parçacık/patlama efektleri, çift zıplama, nişangah ve headshot kombo sistemi. |
| **Lokal 2 Kişilik 2D (Aynı Klavye)** | 3 | `hockey2p` Neon Hava Hokeyi, `tank2p` Tank Düellosu, `snake2p` İkili Yılan Yarışı | Aynı klavyede iki oyuncu (`WASD` + aksiyon vs. `Ok Tuşları` + aksiyon) için eşzamanlı çarpışma ve skor takibi. |
| **Tek Kişilik 3D (Three.js)** | 9 | `race3d` 3D Neon Tünel Yarışı, `space3d` 3D Uzay Savaşçısı, `stack3d` 3D Kule Dizme, `maze3d` 3D Labirent Topu, `jump3d` 3D Gökyüzü Zıplayıcısı, `brick3d` 3D Blok Kırıcı, `snake3d` 3D Küp Yılan, `citybloxx3d` City Bloxx 3D, `dino3d` Dino 3D: Meteor Kıyameti | WebGL / Three.js r128 3D sahne, ışıklandırma, dinamik kamera takibi, fiziksel çarpışma ve sinematik efektler (meteor düşüşü, sallanan vinç). |
| **2 Kişilik 3D (Three.js)** | 2 | `kafatopu3d` Kafa Topu 3D, `catisma3d` İkili Çatışma 3D (Gun Mayhem) | Low-poly 3D stadyum ve havada süzülen 3D platformlar üzerinde geri itme (knockback) ve 2 oyunculu gerçek zamanlı rekabet. |

---

## 4. Ekip ve Detaylı Görev Dağılımı

Bu ödev **3 kişilik ekip** tarafından, öğrencilerin **belirli aralıklarla bir araya gelerek** gerçekleştirdiği planlama, ortak geliştirme, hata ayıklama ve kod inceleme toplantılarıyla geliştirilmiştir. **Her öğrenci projenin tüm aşamalarına (mimari kararlar, kodlama, oyun tasarımı, hata analizi, test ve dokümantasyon) ortak olarak katkı sağlamıştır**; ancak iş akışını hızlandırmak için her ekip üyesi aşağıda detaylandırılan uzmanlık alanlarında daha yoğun sorumluluk üstlenmiştir.

| Ekip Üyesi | Yoğunlaştığı Ana Alan | Detaylı Teknik Sorumluluklar | Ağırlıklı Katkı Sağladığı Dosya ve Modüller | Ortak Çalışma Rolü |
| :--- | :--- | :--- | :--- | :--- |
| **Ubeydullah Köstekçi** | **Prompt Üretimi ve Kodlama** | Yapay zeka destekli geliştirme için yapılandırılmış prompt tasarımı ve bağlam (context) kurgusu; `.NET 9` Clean Architecture backend mimarisinin oluşturulması, Minimal API uçlarının kodlanması, PostgreSQL/In-Memory depo katmanı, PBKDF2-SHA256 + imzalı JWT güvenlik altyapısı, `AiAssistantService` (LM Studio + Guardrails), Docker Compose, CI hattı ve xUnit testlerinin yazımı. | `backend/GameStore.*`, `scripts/init-db.sql`, `docker-compose.yml`, `.github/*`, `docs/adr/*` | Düzenli ekip toplantılarında mimari yönlendirme, oyun-API entegrasyonu, kod inceleme ve Pull Request değerlendirmeleri. |
| **Furkan Osman Doğan** | **Oyun Fikirleri ve Arayüz Geliştirme** | 2 oyunlu başlangıçtan 28 oyunlu 2D/3D kataloğa geçişte yeni oyun konseptlerinin üretilmesi (klasik arcade, 2 kişilik düellolar, City Bloxx 3D, Dino 3D, Kafa Topu 3D, Kantır FPS), mağaza ve kütüphane kullanıcı deneyimi (UX) tasarımı, Tailwind CSS görsel sistemi, tam ekran oyun sahnesi, `SnakeGame.tsx`, `Game2048.tsx`, `page.tsx` ve `arcade.html` arayüzlerinin geliştirilmesi. | `frontend/app/*`, `frontend/components/*`, `frontend/public/arcade.html`, `index.html` | Prompt iyileştirme oturumlarına katılım, API verilerinin arayüz bileşenlerine bağlanması, görsel tutarlılık ve kullanıcı deneyimi testleri. |
| **Murat İlhan Erdemir** | **Hata Analizi ve Oyun Güncellemeleri** | Derleme ve çalışma zamanı hatalarının kök neden analizi, API–frontend–veritabanı arasındaki entegrasyon sorunlarının tespiti ve çözümü, `x-request-id` ve yapısal log incelemeleri, 28 oyundaki oynanış/çarpışma/zorluk dengeleme ve skor gönderim güncellemeleri, Insomnia koleksiyonu ile 12 uç noktanın uçtan uca doğrulanması ve regresyon kontrolleri. | `backend/GameStore.Api/Middleware/*`, `backend/GameStore.Tests/*`, `insomnia/insomnia-collection.json`, `PROGRESS.md`, 2D/3D oyun güncellemeleri | Ortak oturumlarda hata senaryolarının çıkarılması, negatif test vakalarının belirlenmesi, güvenlik açıklarının kontrolü ve dokümantasyon doğrulaması. |

---

## 5. Detaylı Kod Mimarisi Taslağı

Uygulama, backend tarafında **Clean Architecture (Modüler Monolit)** ve **Dependency Inversion** ilkeleri üzerine inşa edilmiş; frontend tarafında ise **Next.js 15 App Router** ile **HTML5 Canvas / Three.js** oyun motoru katmanı temiz bir REST/JSON sözleşmesiyle backend'e bağlanmıştır.

### 5.1. Katmanlı Mimari ve Veri Akış Diyagramı

```
┌────────────────────────────────────────────────────────────────────────────┐
│                        İSTEMCİ KATMANI (FRONTEND)                          │
│  • Next.js 15 + React 19 + Tailwind CSS (page.tsx, SnakeGame, Game2048)    │
│  • 28 Oyunlu 2D/3D Arcade & Mağaza Portalı (index.html / arcade.html)      │
│    (HTML5 Canvas 2D + Three.js r128 WebGL + Auth / Admin / AI Sekmeleri)   │
└─────────────────────────────────────┬──────────────────────────────────────┘
                                      │ HTTP/REST (JSON + Bearer JWT)
                                      ▼
┌────────────────────────────────────────────────────────────────────────────┐
│                   SUNUM KATMANI (backend/GameStore.Api)                    │
│  • RequestIdAndExceptionMiddleware (x-request-id, 4xx WARN / 5xx ERROR)    │
│  • Kısıtlı CORS Politikası + HMAC-SHA256 JWT & ADMIN Rol Doğrulama         │
│  • Minimal API Uçları: /health, /api/auth/*, /api/admin/*, /api/games/*,   │
│    /api/campaigns, /api/library/*, /api/scores/*, /api/ai/*                │
│  • Swagger/OpenAPI + OpenTelemetry (Tracing & Metrics)                     │
└────────────────┬───────────────────────────────────────┬───────────────────┘
                 │                                       │
                 ▼                                       ▼
┌──────────────────────────────────────────┐  ┌──────────────────────────────┐
│  UYGULAMA KATMANI (GameStore.Application)│  │ ALTYAPI (Infrastructure)     │
│  • GameStoreService (Katalog, Kampanya,  │  │ • PostgresGameStoreRepo      │
│    Yorum, Kütüphane, Skor İş Kuralları)  │◄─┤ • PostgresUserRepository     │
│  • AuthService (PBKDF2-SHA256 + HS256)   │  │   (Parametreli Npgsql SQL)   │
│  • AiAssistantService (LM Studio +       │  │ • InMemoryGameStoreRepo      │
│    Prompt Injection Guardrails + Retry)  │  │ • InMemoryUserRepository     │
│  • DTO Contracts & Repository Interfaces │  │   (Thread-safe Fallback)     │
└────────────────────┬─────────────────────┘  └───────────────┬──────────────┘
                     │                                        │
                     ▼                                        ▼
┌──────────────────────────────────────────┐  ┌──────────────────────────────┐
│     ALAN KATMANI (GameStore.Domain)      │  │ DIŞ SERVİSLER & GÖZLEM       │
│  • Entities: Game, UserAccount, Campaign,│  │ • PostgreSQL 16 (Docker)     │
│    LibraryItem, GameScore, GameReview    │  │ • LM Studio (Yerel LLM)      │
│  • Campaign İndirim Hesaplama Kuralı     │  │ • SonarQube LTS (Kalite)     │
│  • Typed DomainException Hiyerarşisi     │  │ • Aspire Dashboard (OTel)    │
│  (Harici kütüphane bağımlılığı: 0)       │  │                              │
└──────────────────────────────────────────┘  └──────────────────────────────┘
```

### 5.2. Proje Klasör Yapısı

```
game-store-ai/
├── backend/
│   ├── GameStore.sln                         # .NET 9 çözüm dosyası
│   ├── GameStore.Domain/                     # Çekirdek varlıklar ve tipli alan istisnaları
│   │   ├── Entities/Entities.cs              # Game, UserAccount, LibraryItem, GameScore, GameReview, Campaign
│   │   └── Exceptions/DomainExceptions.cs    # Validation(422), NotFound(404), Conflict(409), Auth(401/403)
│   ├── GameStore.Application/                # İş kuralları, DTO'lar ve soyut depo arayüzleri
│   │   ├── DTOs/Contracts.cs                 # PagedResult, GameCatalogItemDto, Auth/Review/Campaign DTO'ları
│   │   ├── Interfaces/                       # IGameStoreRepository, IUserRepository
│   │   └── Services/                         # GameStoreService, AuthService, AiAssistantService
│   ├── GameStore.Infrastructure/             # PostgreSQL (Npgsql) ve In-Memory implementasyonları
│   ├── GameStore.Api/                        # Minimal API, Middleware, OpenTelemetry, Dockerfile
│   └── GameStore.Tests/                      # xUnit birim ve negatif yol testleri (3 test sınıfı)
├── frontend/                                 # Next.js 15 + TypeScript + Tailwind CSS
│   ├── app/ (layout.tsx, page.tsx, globals.css)
│   ├── components/ (SnakeGame.tsx, Game2048.tsx)
│   └── public/arcade.html                    # 28 oyunluk 2D/3D (Three.js) tam mağaza & arcade portalı
├── index.html                                # Doğrudan açılabilir 28 oyunlu tek dosya mağaza/arcade sürümü
├── docs/                                     # Mimari özet, domain tasarımı, 4 ADR ve docs/images/ vitrin görselleri
├── scripts/ (init-db.sql, run-sonarqube.sh)  # 28 oyunluk SQL şema/seed + SonarQube tarama betiği
├── insomnia/insomnia-collection.json         # 12 hazır API test isteği
├── .github/ (copilot-instructions.md, workflows/ci.yml)
├── .claude/agents/code-reviewer.md           # Maker/Checker bağımsız kod inceleme alt ajanı
├── LOOP.md & PROGRESS.md                     # Döngü mühendisliği hedefleri ve tur kayıtları
├── docker-compose.yml & .env.example         # PostgreSQL 16 + SonarQube + Aspire Dashboard
└── README.md
```

---

## 6. Neden Bu Mimariyi Seçtik? Neden Başka Bir Mimari Seçmedik?

Dersin **Bölüm 05 (SOLID & Bağımlılık Yönetimi)**, **Bölüm 07 (Yazılım Mimarileri — Richards & Ford kriterleri)** ve **Bölüm 08 (Dağıtık Sistemler)** çerçevesinde mimari tercihimiz; 3 kişilik ekip yapımız, 28 oyuna büyüyen katalog çeşitliliğimiz, yerel veritabanı/LM Studio gereksinimlerimiz ve SonarQube kalite hedeflerimiz göz önüne alınarak belirlenmiştir.

### 6.1. Clean Architecture (Modüler Monolit) Seçme Nedenlerimiz

1. **Oyun Sayısı Artarken İş Mantığının Sabit ve Temiz Kalması:** Proje 2 oyundan 28 oyuna (2D + FPS + 2P + Three.js 3D) büyürken, yeni bir oyun eklemek yalnızca veri/arayüz katmanını ilgilendirmiş; `GameStore.Domain` ve `GameStore.Application` içindeki skor, kütüphane, yorum ve kampanya kuralları tek satır bozulmadan ölçeklenebilmiştir.
2. **Yüksek Test Edilebilirlik ve Hızlı Geri Bildirim (Bölüm 06):** `GameStore.Application` yalnızca `IGameStoreRepository` ve `IUserRepository` arayüzlerine bağımlıdır. Bu sayede xUnit testleri PostgreSQL kurulumu gerektirmeden saniyeler içinde çalışır.
3. **Veritabanı Geçiş Esnekliği (Dependency Inversion):** Docker ile PostgreSQL 16 çalışırken `PostgresGameStoreRepository` ve `PostgresUserRepository`, bağlantı cümlesi verilmediğinde ise thread-safe `InMemory` depolar tek bir DI kararıyla devreye girer.
4. **3 Kişilik Ekipte Çakışmasız Paralel Çalışma:** Katman sınırları net olduğu için Backend API, 2D/3D Frontend Arayüzü ve Hata Analizi/Test çalışmaları birbirini engellemeden yürütülmüştür.
5. **Düşük Teknik Borç ve Bakım Kolaylığı:** Küçük, tek sorumluluklu servisler bilişsel karmaşıklığı düşük tutar ve SonarQube statik analizinde temiz sonuç üretir.
6. **Gereksiz Karmaşıklık Borcundan Kaçınma (Bölüm 08):** Modüller (`Auth`, `Catalog`, `Campaigns`, `Reviews`, `Scores`, `AI`) şimdiden temiz sınırlara ayrıldığı için ileride yüksek trafik oluşursa servislere bölünebilir; ancak ders projesi ölçeğinde dağıtık sistem karmaşıklığı üstlenilmemiştir.

### 6.2. Alternatif Mimarilerle Karşılaştırma ve Neden Seçilmedikleri

| Mimari Stil | Test Edilebilirlik | Basitlik | Operasyonel Maliyet | Ölçeklenebilirlik | Seçim Kararı ve Gerekçesi |
| :--- | :---: | :---: | :---: | :---: | :--- |
| **Clean Architecture (Modüler Monolit)** | Yüksek | Yüksek | Düşük | Orta-Yüksek | **SEÇİLDİ:** 3 kişilik ekip, 28 oyunlu katalog, yüksek test kapsamı, net güvenlik sınırları ve düşük kurulum maliyeti için en dengeli ve sürdürülebilir mimaridir. |
| **Klasik Sıkı Bağlı Monolit (2-Tier / Spaghetti)** | Çok Düşük | Çok Yüksek | Çok Düşük | Düşük | **SEÇİLMEDİ:** SQL sorguları, iş kuralları ve HTTP uçları birbirine karıştığında birim testi yazmak zorlaşır, oyun sayısı ve yeni özellikler (kampanya, yorum, auth) arttıkça teknik borç kontrolsüz büyür. |
| **Mikroservis Mimarisi** | Orta | Çok Düşük | Çok Yüksek | Çok Yüksek | **SEÇİLMEDİ:** Kullanıcı, katalog, skor ve AI modüllerini ayrı servislere bölmek; ağ gecikmesi, dağıtık işlem/Saga, servis keşfi ve çoklu veritabanı yönetimi getirir. Dersin 8. bölümünde belirtildiği gibi bu ölçekte **gereksiz karmaşıklık borcu** oluşturur. |
| **Event-Driven (Olay Güdümlü) Mimari** | Orta | Düşük | Orta | Çok Yüksek | **SEÇİLMEDİ:** Mesaj kuyruğu (RabbitMQ/Kafka) kurulumu ve nihai tutarlılık (eventual consistency) gerektirir. Oyuncu bir oyunu kütüphanesine eklediğinde veya skor gönderdiğinde anlık tutarlı sonuç beklediği için fazladan karmaşıklık yaratır. |
| **Serverless (FaaS) Mimari** | Orta | Orta | Değişken | Çok Yüksek | **SEÇİLMEDİ:** Bulut sağlayıcısına bağımlılık (vendor lock-in), soğuk başlangıç gecikmeleri ve yerel Docker + PostgreSQL + LM Studio ortamında hata ayıklama zorluğu nedeniyle tercih edilmedi. |

Ayrıntılı mimari karar kayıtları `docs/adr/` klasöründe (`ADR-0001` – `ADR-0004`) yer almaktadır.

---

## 7. Yapay Zeka Kullanımı Raporu

Projemizde yapay zeka hem **yazılım geliştirme sürecinde kontrollü bir mühendislik aracı** olarak hem de **çalışan uygulamanın içinde yerel bir özellik** olarak iki katmanda kullanılmıştır.

### 7.1. Geliştirme Sürecinde Yapay Zeka (Agentic Engineering)
- **Yapılandırılmış Prompt ve Bağlam Yönetimi:** Vibe Coding yerine **Anla → Planla → Uygula → Doğrula** yaklaşımı izlenmiştir. Mimari özet (`docs/00-architecture-overview.md`), domain tasarımı (`docs/01-domain-design.md`) ve proje kuralları (`.github/copilot-instructions.md`) ile modele net sınırlar verilmiştir.
- **Maker / Checker Ayrımı ve Döngü Mühendisliği:** Bağımsız inceleme kuralları `.claude/agents/code-reviewer.md` dosyasında, doğrulanabilir test/kalite hedefleri `LOOP.md` ve tur kayıtları `PROGRESS.md` dosyalarında kayıt altına alınmıştır.
- **İnsan Denetimi ile Yakalanan ve Düzeltilen AI Çıktıları:** İlk sürümlerde yapay zekanın ürettiği tuzsuz SHA-256 parola özeti, kod içine gömülü demo parolaları, yetkilendirmesiz `/api/admin/users` ucu ve `AiAssistantService` içindeki boş `catch {}` bloğu ekipçe yapılan kod incelemelerinde tespit edilip güvenli mühendislik çözümleriyle değiştirilmiştir.
- **Maliyet ve Telemetri Farkındalığı:** Docker Compose içine **Microsoft Aspire Dashboard** eklenerek OpenTelemetry üzerinden hem API çağrılarının hem de geliştirme araçlarının token tüketiminin yerel ortamda izlenebilmesi sağlanmıştır.

### 7.2. Uygulama İçinde Yapay Zeka (LM Studio Yerel LLM)
- **Sıfır Bulut Maliyeti ve Veri Gizliliği:** `AiAssistantService`, yerel **LM Studio** sunucusuna (`http://localhost:1234/v1/chat/completions`) bağlanarak dış bulut servislerine kullanıcı verisi göndermeden öneri ve özet üretir.
- **Prompt Injection Koruması (Guardrails — Bölüm 19):** `AiAssistantService.SanitizeForPrompt` metodu kullanıcı tür/yorum girdilerindeki enjeksiyon kalıplarını (`ignore previous instructions`, `system override` vb.) temizler ve untrusted metinleri `<user_data>` / `<reviews>` veri sınırlarına hapseder.
- **Dayanıklılık (Resilience — Bölüm 08):** LM Studio erişilemezse en fazla 2 deneme yapılır, hata `ILogger` ile yapısal olarak kaydedilir ve kullanıcıya kesintisiz yerel fallback yanıtı sunulur.

---

## 8. Güvenlik, Hata Yönetimi, Test ve Kod Kalitesi Raporu

| Boyut | Uygulanan Standart |
| :--- | :--- |
| **Kimlik Doğrulama & Yetkilendirme** | 16 bayt rastgele tuzlu **PBKDF2-SHA256 (100.000 iterasyon)**, sabit süreli karşılaştırma (`FixedTimeEquals`), **HMAC-SHA256 imzalı süreli JWT** ve `ADMIN` rol koruması (`/api/admin/users`, `POST /api/campaigns`). |
| **Gizli Anahtar Yönetimi** | Kaynak kodda sabit parola veya token yoktur; tüm hassas ayarlar `.env` dosyasından okunur (`.env.example` şablonu sağlanır). |
| **SQL Injection & CORS** | Tüm PostgreSQL sorguları parametrelidir (`@param`). `AllowAnyOrigin` yerine yapılandırılabilir izinli köken (`Cors:AllowedOrigins`) listesi kullanılır. |
| **Hata Taksonomisi & İzleme** | `RequestIdAndExceptionMiddleware` her yanıta `x-request-id` ekler; `4xx` hatalar `WARN`, `5xx` hatalar `ERROR` seviyesinde loglanır, istemciye stack trace dönülmez. |
| **Test Piramidi & Negatif Testler** | `GameStore.Tests` altında `GameStoreServiceTests`, `AuthServiceTests` ve `AiAssistantServiceTests` ile sayfalama, kampanya indirimi, yorum aralığı, negatif skor, bilinmeyen oyun, kurcalanmış JWT, rol ihlali, Prompt Injection ve LM Studio kesintisi test edilir. |
| **Statik Analiz & CI** | `scripts/run-sonarqube.sh` (SonarQube LTS + OpenCover) ve `.github/workflows/ci.yml` (.NET 9 build/test + Next.js TypeScript kontrolü). |

---

## 9. Karşılaşılan Zorluklar ve Çözümler

| Zorluk | Kök Neden | Çözüm |
| :--- | :--- | :--- |
| Projenin 2 oyundan 28 oyuna (2D + FPS + 2P + 3D) büyümesiyle kod ve dokümanların güncel kalmaması | Başlangıçtaki README ve katalog açıklamalarının ilk prototipe göre kalması | Tüm 28 oyun `scripts/init-db.sql`, `arcade.html`, `index.html` ve bu README içinde kategorize edilerek tutarlı hale getirildi. |
| İlk sürümde çözümün tek komutla derlenip test edilememesi | `.sln`, `.csproj` ve `frontend/package.json` / `tsconfig.json` dosyalarının eksik olması | Tam `.NET 9` solution/proje dosyaları, Next.js 15 yapılandırması ve GitHub Actions CI hattı eklendi. |
| İlk auth ve AI servisinde güvenlik açıkları oluşması | Hardcoded parolalar, tuzsuz SHA-256, korumasız admin ucu, boş `catch` ve filtresiz LLM prompt'ları | PBKDF2-SHA256, imzalı JWT, `.env` yönetimi, yapısal loglama + retry ve `SanitizeForPrompt` guardrail eklendi. |
| Veritabanı kurulu olmayan ortamlarda hızlı test ihtiyacı | Repository katmanının tek veritabanına bağımlı kalması riski | `IGameStoreRepository` ve `IUserRepository` üzerinden PostgreSQL + In-Memory fallback ayrıştırıldı. |

---

## 10. Veritabanı Şeması (PostgreSQL 16)

`scripts/init-db.sql` dosyası `gamestoredb` ve `sonardb` veritabanlarını, 6 ilişkisel tabloyu (`users`, `games`, `library_items`, `game_scores`, `game_reviews`, `campaigns`), performans indekslerini (`idx_scores_game_score`, `idx_reviews_game_created`, `idx_campaigns_active_window`), **28 oyunun tamamını** ve örnek kampanyaları otomatik olarak kurar.

---

## 11. Kurulum, Çalıştırma ve GitHub 3-PR Akışı

### 1. Ortam Değişkenlerini Hazırlayın
```bash
cp .env.example .env
# .env içindeki veritabanı parolası ve JWT anahtarını kendi değerlerinizle güncelleyin
```

### 2. Docker Altyapısını Başlatın (PostgreSQL 16 + SonarQube + Aspire Dashboard)
```bash
docker compose up -d
```
- **PostgreSQL 16:** `localhost:5432`
- **SonarQube Paneli:** `http://localhost:9000`
- **Aspire Dashboard (OpenTelemetry):** `http://localhost:18888`

### 3. Backend API ve xUnit Testleri
```bash
dotnet test backend/GameStore.sln
dotnet run --project backend/GameStore.Api
```
- Swagger arayüzü: `http://localhost:5000/swagger`
- `insomnia/insomnia-collection.json` dosyasını Insomnia'ya aktararak 12 hazır isteği doğrulayabilirsiniz.

### 4. Frontend (Next.js ve 28 Oyunlu 2D/3D Arcade Salonu)
```bash
cd frontend
npm install
npm run dev
```
- Next.js Mağaza & Yılan/2048: `http://localhost:3000`
- 28 Oyunlu Tam 2D/3D Arcade & Admin Portalı: `http://localhost:3000/arcade.html` (veya kök dizindeki `index.html`)

### 5. SonarQube Kod Kalitesi Taraması
```bash
chmod +x scripts/run-sonarqube.sh
SONAR_TOKEN="sqp_kendi_tokeniniz" ./scripts/run-sonarqube.sh
```

### 6. GitHub Commit ve En Az 3 Pull Request Önerisi
1. **PR #1 (`feat/clean-architecture-and-28-games-db`):** `backend/` katmanları, 28 oyunluk `scripts/init-db.sql`, `docker-compose.yml`, `.env.example` ve `docs/`.
2. **PR #2 (`feat/security-jwt-and-ai-guardrails`):** `AuthService` (PBKDF2 + JWT), `RequestIdAndExceptionMiddleware`, `AiAssistantService` (Prompt Injection Guardrails + Retry) ve `GameStore.Tests`.
3. **PR #3 (`feat/28-games-frontend-ci-and-docs`):** `frontend/`, `index.html`, `.github/workflows/ci.yml`, `LOOP.md`, `PROGRESS.md`, `insomnia/` ve güncel `README.md`.
