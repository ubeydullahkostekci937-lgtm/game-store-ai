# Mimari Özet ve Mimari Karar Gerekçeleri

**GameStore AI**, `buraksenyurt/ai-based-development-lecture` ders müfredatındaki **P0006 (Oyun Mağazası / Steam Clone)** ve **P0014 (2048 / Yılan Clone)** proje konularını **Clean Architecture (Modüler Monolit)** yaklaşımıyla birleştirir.

## Katmanlar ve Bağımlılık Yönü

```
GameStore.Api (Minimal API + Middleware + CORS + OpenTelemetry)
       │
       ├──► GameStore.Application (GameStoreService, AuthService, AiAssistantService, Interfaces, DTOs)
       │           │
       │           ▼
       │    GameStore.Domain (Entities, Domain Rules, Typed DomainExceptions)
       │
       └──► GameStore.Infrastructure (PostgresGameStoreRepository, PostgresUserRepository, InMemory*)
```

## Neden Clean Architecture (Modüler Monolit) Seçildi?

- **Test Edilebilirlik:** İş kuralları veritabanından izole olduğu için xUnit testleri dış bağımlılık olmadan çalışır.
- **Bağımlılık Kontrolü:** `GameStore.Domain` hiçbir dış pakete, `GameStore.Application` ise `Infrastructure` katmanına bağımlı değildir.
- **Gereksiz Karmaşıklık Borcundan Kaçınma:** 3 kişilik ekip ve mevcut trafik ölçeği için Mikroservis veya Event-Driven mimariler yüksek operasyonel maliyet ve dağıtık tutarlılık karmaşıklığı yaratır; Modüler Monolit ise hem basitliği korur hem de ileride servis ayrımına izin verir.
- **Güvenlik ve Gözlemlenebilirlik:** `RequestIdAndExceptionMiddleware`, PBKDF2-SHA256, HMAC-SHA256 JWT, parametreli SQL, Prompt Injection koruması ve OpenTelemetry (Aspire Dashboard) tek bir tutarlı mimari hat üzerinde birleşir.
