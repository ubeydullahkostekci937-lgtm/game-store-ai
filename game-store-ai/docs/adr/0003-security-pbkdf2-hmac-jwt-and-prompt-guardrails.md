# ADR-0003: PBKDF2-SHA256 Parola Özeti, İmzalı JWT ve AI Prompt Guardrails

- **Durum:** Kabul Edildi
- **Bağlam:** İlk prototipte tuzsuz SHA-256 parola özeti, imzasız Base64 belirteç, sabit kodlanmış şifreler ve filtresiz LLM prompt'ları bulunmaktaydı.
- **Karar:**
  1. Parolalar rastgele 16 bayt tuz ve 100.000 iterasyonlu PBKDF2-SHA256 ile saklanır.
  2. Kimlik doğrulama HMAC-SHA256 imzalı, süreli (`exp`) JWT ile yapılır; admin uçları rol doğrulaması gerektirir.
  3. Tüm gizli anahtarlar `.env` ortam değişkenlerinden okunur; kaynak kodda parola tutulmaz.
  4. `AiAssistantService` kullanıcı girdilerini XML veri sınırlarına alır ve bilinen Prompt Injection kalıplarını temizler.
- **Sonuçlar:** Bölüm 19 ve "Aman Dikkat" güvenlik standartları karşılanır.
