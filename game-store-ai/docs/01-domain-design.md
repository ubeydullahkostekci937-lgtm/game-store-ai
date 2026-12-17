# Alan Tasarımı (Domain Design)

## Temel Varlıklar (Entities)

1. **UserAccount:** `Id`, `Username`, `Email`, `PasswordHash` (PBKDF2-SHA256), `Role` (`USER` / `ADMIN`), `CreatedAt`.
2. **Game:** `Id`, `Title`, `Genre`, `Difficulty`, `Description`, `Price`, `Rating`, `IsPlayableInBrowser`, `PlayRoute`.
3. **LibraryItem:** Kullanıcı ile sahip olduğu oyun arasındaki benzersiz ilişki (`UNIQUE(user_id, game_id)`).
4. **GameScore:** Tarayıcı içi oyunlardan gönderilen negatif olmayan skor kayıtları.
5. **GameReview:** 1–5 arası puanlama ve en az 3 karakterli kullanıcı yorumu.
6. **Campaign:** Oyun bazlı indirim kampanyaları (`DiscountPercent` %1–%90, `StartsAt < EndsAt`, indirimli fiyat hesaplama iş kuralı).

## İş Kuralları (Domain Invariants)

- Skor negatif olamaz (`score >= 0`) ve var olmayan bir oyun için skor gönderilemez.
- Yorum puanı 1 ile 5 arasında olmalı, yorum metni boş veya 3 karakterden kısa olmamalıdır.
- Kampanya indirim oranı %1–%90 aralığında ve bitiş tarihi başlangıçtan sonra olmalıdır.
- Yalnızca `ADMIN` rolündeki doğrulanmış kullanıcılar `/api/admin/users` ve `POST /api/campaigns` uçlarına erişebilir.
