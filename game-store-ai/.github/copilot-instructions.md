# GameStore AI — Agentic Engineering Proje Kuralları

Bu repoda çalışırken tüm yapay zeka ajanları aşağıdaki kurallara uymak zorundadır:

1. **Hata Yönetimi (Bölüm 04):** Boş `catch {}` blokları kesinlikle yasaktır. Beklenen iş/doğrulama hataları için `DomainException` alt sınıflarını (`ValidationException`, `NotFoundException`, `ConflictException`) fırlat.
2. **Güvenlik (Bölüm 19):**
   - Kaynak kodda parola, token veya bağlantı gizli anahtarı (`hardcoded secret`) barındırma.
   - SQL sorgularında asla string birleştirme yapma; yalnızca parametreli `NpgsqlCommand` kullan.
   - LLM prompt'larına giren kullanıcı verilerini `AiAssistantService.SanitizeForPrompt` üzerinden geçir.
3. **Mimari (Bölüm 02 & 05):** `GameStore.Domain` hiçbir dış pakete, `GameStore.Application` ise `Infrastructure` katmanına doğrudan bağımlı olamaz.
4. **Test Edilebilirlik (Bölüm 06):** Her yeni iş kuralı için hem başarılı yol (happy path) hem de negatif yol (negative path) xUnit testi ekle.
