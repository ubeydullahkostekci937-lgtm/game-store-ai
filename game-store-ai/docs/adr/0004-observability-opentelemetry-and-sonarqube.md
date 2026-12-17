# ADR-0004: Gözlemlenebilirlik (x-request-id, OpenTelemetry, Aspire Dashboard) ve SonarQube

- **Durum:** Kabul Edildi
- **Bağlam:** Hataların kök nedenini izlemek ve teknik borcu ölçmek için standart gözlemlenebilirlik ve statik analiz gerekir.
- **Karar:** `RequestIdAndExceptionMiddleware` ile her istek takip edilir, OpenTelemetry verileri Docker içindeki Aspire Dashboard'a aktarılır ve SonarQube LTS ile kod kalitesi + OpenCover kapsama oranı ölçülür.
- **Sonuçlar:** Hata teşhisi hızlanır, sessizce yutulan istisna kalmaz ve SonarQube kalite kapısı doğrulanabilir hale gelir.
