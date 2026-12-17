# ADR-0001: Backend için .NET Clean Architecture ve Minimal API Seçimi

- **Durum:** Kabul Edildi
- **Bağlam:** Proje hem ders kapsamındaki Gamepedia/.NET ekosistemine uyumlu olmalı hem de test edilebilirlik ve düşük teknik borç (SonarQube A kalitesi) sunmalıdır.
- **Karar:** Çözüm `Domain`, `Application`, `Infrastructure`, `Api` ve `Tests` olarak 5 ayrı projeye bölünmüş; HTTP katmanında Minimal API tercih edilmiştir.
- **Alternatifler:** Monolitik tek proje (test ve bağımlılık izolasyonu zayıf), Mikroservisler (tek ekip ve mevcut trafik için gereksiz karmaşıklık borcu — Bölüm 08).
- **Sonuçlar:** Birim testleri veritabanına ihtiyaç duymadan milisaniyeler içinde koşar; yeni veri kaynağı eklemek iş kurallarını etkilemez.
