#!/usr/bin/env bash
set -euo pipefail

if [ -z "${SONAR_TOKEN:-}" ]; then
  echo "HATA: SONAR_TOKEN ortam değişkeni tanımlı değil."
  echo "Kullanım: SONAR_TOKEN=sqp_xxx ./scripts/run-sonarqube.sh"
  exit 1
fi

SONAR_URL="${SONAR_URL:-http://localhost:9000}"
PROJECT_KEY="${SONAR_PROJECT_KEY:-game-store-ai}"

echo "[1/4] SonarScanner başlatılıyor ($SONAR_URL)..."
dotnet sonarscanner begin   /k:"$PROJECT_KEY"   /d:sonar.host.url="$SONAR_URL"   /d:sonar.token="$SONAR_TOKEN"   /d:sonar.cs.opencover.reportsPaths="**/coverage.opencover.xml"

echo "[2/4] .NET Çözümü derleniyor..."
dotnet build backend/GameStore.sln --no-incremental

echo "[3/4] xUnit birim testleri ve kod kapsama (OpenCover) çalıştırılıyor..."
dotnet test backend/GameStore.sln   --no-build   --collect:"XPlat Code Coverage"   -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover

echo "[4/4] SonarQube analizi tamamlanıyor..."
dotnet sonarscanner end /d:sonar.token="$SONAR_TOKEN"
