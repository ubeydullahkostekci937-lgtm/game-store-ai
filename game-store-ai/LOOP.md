# Döngü Mühendisliği Hedefi (Loop Engineering — Bölüm 16)

## Doğrulanabilir Hedef (Verifiable Goal)
- `backend/GameStore.Tests` altındaki tüm xUnit testleri sıfır hata ile geçmeli.
- `GameStore.Application` katmanında satır kapsama oranı en az %80 olmalı.
- SonarQube taramasında `Critical` veya `Blocker` güvenlik/hata bulgusu sıfır olmalı.

## Her Turda Kurallar
- Tek bir sorumluluk veya sınıf üzerine odaklan.
- Değişiklik boyutu tek turda 300 satırı aşmamalı.
- Her tur sonunda `code-reviewer` alt ajanından bağımsız inceleme al ve sonucu `PROGRESS.md` dosyasına işle.

## Durma Koşulları (Escape Hatch)
- Hedef ölçütlerin tamamı sağlandığında DUR.
- Aynı bileşende 2 tur üst üste ölçülebilir ilerleme sağlanamazsa DUR ve `PROGRESS.md` içine **"insan kararı gerekli"** notu düş.
