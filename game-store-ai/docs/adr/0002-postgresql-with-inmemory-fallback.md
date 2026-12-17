# ADR-0002: PostgreSQL 16 (Parametreli Npgsql) ve In-Memory Fallback Stratejisi

- **Durum:** Kabul Edildi
- **Bağlam:** Ders proje değerlendirme kriteri en az bir gerçek veritabanı kullanımı gerektirir; ancak yerel geliştirme ve CI testlerinde hızlı başlangıç da önemlidir.
- **Karar:** Üretim ve Docker ortamında PostgreSQL 16 + parametreli `NpgsqlCommand` sorguları kullanılır; `ConnectionStrings__Postgres` tanımlı değilse `InMemoryGameStoreRepository` devreye girer.
- **Sonuçlar:** SQL Injection riski parametreli sorgularla sıfırlanır; CI ortamında dış bağımlılık olmadan xUnit testleri çalışır.
