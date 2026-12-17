FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY backend/GameStore.sln backend/
COPY backend/GameStore.Domain/GameStore.Domain.csproj backend/GameStore.Domain/
COPY backend/GameStore.Application/GameStore.Application.csproj backend/GameStore.Application/
COPY backend/GameStore.Infrastructure/GameStore.Infrastructure.csproj backend/GameStore.Infrastructure/
COPY backend/GameStore.Api/GameStore.Api.csproj backend/GameStore.Api/
RUN dotnet restore backend/GameStore.Api/GameStore.Api.csproj

COPY backend/ backend/
RUN dotnet publish backend/GameStore.Api/GameStore.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
USER app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "GameStore.Api.dll"]
