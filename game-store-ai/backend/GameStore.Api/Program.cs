using GameStore.Api.Middleware;
using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;
using GameStore.Application.Services;
using GameStore.Domain.Exceptions;
using GameStore.Infrastructure.Repositories;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// Yapısal JSON loglama (Bölüm 04)
if (!builder.Environment.IsDevelopment())
{
    builder.Logging.ClearProviders();
    builder.Logging.AddJsonConsole();
}

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Kısıtlı CORS politikası (Bölüm 19 - Güvenlik)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000", "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// OpenTelemetry -> Aspire Dashboard (Bölüm 17)
var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(builder.Configuration["OTEL_SERVICE_NAME"] ?? "gamestore-api"))
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation();
        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            tracing.AddOtlpExporter();
    })
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation();
        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            metrics.AddOtlpExporter();
    });

// Veritabanı seçimi: PostgreSQL bağlantı cümlesi varsa Postgres, yoksa InMemory fallback
var pgConn = builder.Configuration.GetConnectionString("Postgres");
if (!string.IsNullOrWhiteSpace(pgConn))
{
    builder.Services.AddSingleton<IGameStoreRepository>(_ => new PostgresGameStoreRepository(pgConn));
    builder.Services.AddSingleton<IUserRepository>(_ => new PostgresUserRepository(pgConn));
}
else
{
    builder.Services.AddSingleton<IGameStoreRepository, InMemoryGameStoreRepository>();
    builder.Services.AddSingleton<IUserRepository>(_ => new InMemoryUserRepository(
        seedAdminPassword: builder.Configuration["Auth:SeedAdminPassword"],
        seedUserPassword: builder.Configuration["Auth:SeedUserPassword"]));
}

builder.Services.AddSingleton<AuthService>(sp => new AuthService(
    sp.GetRequiredService<IUserRepository>(),
    jwtSecret: builder.Configuration["Auth:JwtSecret"],
    tokenExpirationMinutes: builder.Configuration.GetValue("Auth:TokenExpirationMinutes", 120)));

builder.Services.AddScoped<GameStoreService>();

builder.Services.AddHttpClient<AiAssistantService>((sp, client) =>
{
    var timeoutSeconds = builder.Configuration.GetValue("AiAssistant:TimeoutSeconds", 15);
    client.Timeout = TimeSpan.FromSeconds(Math.Clamp(timeoutSeconds, 2, 60));
}).AddTypedClient((client, sp) => new AiAssistantService(
    client,
    lmStudioUrl: builder.Configuration["AiAssistant:BaseUrl"] ?? "http://localhost:1234/v1/chat/completions",
    modelName: builder.Configuration["AiAssistant:Model"] ?? "local-model",
    logger: sp.GetRequiredService<ILogger<AiAssistantService>>()));

var app = builder.Build();

app.UseMiddleware<RequestIdAndExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

static AuthenticatedPrincipal RequireAuthenticated(HttpContext ctx, AuthService auth, bool requireAdmin = false)
{
    var header = ctx.Request.Headers.Authorization.ToString();
    var principal = auth.ValidateToken(header)
        ?? throw new UnauthorizedDomainException("Geçerli bir Bearer erişim belirteci gereklidir.");

    if (requireAdmin && !string.Equals(principal.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
        throw new ForbiddenDomainException("Bu kaynak yalnızca ADMIN rolüne açıktır.");

    return principal;
}

// --- SAĞLIK KONTROLÜ ---
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "GameStore.Api",
    storage = string.IsNullOrWhiteSpace(pgConn) ? "InMemory" : "PostgreSQL",
    utcTime = DateTime.UtcNow
})).WithName("HealthCheck");

// --- AUTH (KULLANICI & ADMIN GİRİŞİ) ---
app.MapPost("/api/auth/register", async (RegisterRequest request, AuthService auth) =>
{
    var created = await auth.RegisterAsync(request);
    return Results.Created("/api/auth/me", created);
}).WithName("RegisterUser");

app.MapPost("/api/auth/login", async (LoginRequest request, AuthService auth) =>
    Results.Ok(await auth.LoginAsync(request, requireAdmin: false)))
   .WithName("LoginUser");

app.MapPost("/api/auth/admin-login", async (LoginRequest request, AuthService auth) =>
    Results.Ok(await auth.LoginAsync(request, requireAdmin: true)))
   .WithName("LoginAdmin");

app.MapGet("/api/auth/me", (HttpContext ctx, AuthService auth) =>
    Results.Ok(RequireAuthenticated(ctx, auth)))
   .WithName("GetCurrentUser");

app.MapGet("/api/admin/users", async (HttpContext ctx, AuthService auth) =>
{
    RequireAuthenticated(ctx, auth, requireAdmin: true);
    return Results.Ok(await auth.ListUsersForAdminAsync());
}).WithName("AdminListUsers");

// --- MAĞAZA KATALOĞU (SAYFALAMA + FİLTRELEME + KAMPANYA FİYATI) ---
app.MapGet("/api/games", async (string? genre, string? search, int? page, int? pageSize, GameStoreService service) =>
    Results.Ok(await service.GetCatalogAsync(genre, search, page ?? 1, pageSize ?? 20)))
   .WithName("GetCatalog");

app.MapGet("/api/games/{gameId}", async (string gameId, GameStoreService service) =>
    Results.Ok(await service.GetGameByIdAsync(gameId)))
   .WithName("GetGameById");

// --- YORUMLAR & PUANLAMA ---
app.MapGet("/api/games/{gameId}/reviews", async (string gameId, GameStoreService service) =>
    Results.Ok(await service.GetReviewsAsync(gameId)))
   .WithName("GetGameReviews");

app.MapPost("/api/games/{gameId}/reviews", async (string gameId, CreateReviewRequest request, GameStoreService service) =>
{
    var created = await service.AddReviewAsync(gameId, request);
    return Results.Created($"/api/games/{gameId}/reviews", created);
}).WithName("AddGameReview");

// --- KAMPANYA YÖNETİMİ (P0006) ---
app.MapGet("/api/campaigns", async (GameStoreService service) =>
    Results.Ok(await service.GetActiveCampaignsAsync()))
   .WithName("GetActiveCampaigns");

app.MapPost("/api/campaigns", async (HttpContext ctx, CreateCampaignRequest request, AuthService auth, GameStoreService service) =>
{
    RequireAuthenticated(ctx, auth, requireAdmin: true);
    var created = await service.CreateCampaignAsync(request);
    return Results.Created($"/api/campaigns/{created.Id}", created);
}).WithName("CreateCampaign");

// --- KÜTÜPHANE & SKORLAR ---
app.MapGet("/api/library/{userId}", async (string userId, GameStoreService service) =>
    Results.Ok(await service.GetUserLibraryAsync(userId)))
   .WithName("GetUserLibrary");

app.MapPost("/api/library", async (AddToLibraryRequest request, GameStoreService service) =>
{
    var added = await service.AddToLibraryAsync(request);
    return Results.Ok(new { added, request.UserId, request.GameId });
}).WithName("AddToLibrary");

app.MapDelete("/api/library/{userId}/{gameId}", async (string userId, string gameId, GameStoreService service) =>
{
    var removed = await service.RemoveFromLibraryAsync(userId, gameId);
    return removed ? Results.NoContent() : Results.NotFound();
}).WithName("RemoveFromLibrary");

app.MapPost("/api/scores", async (SubmitScoreRequest request, GameStoreService service) =>
{
    var saved = await service.SubmitScoreAsync(request);
    return Results.Created($"/api/scores/leaderboard/{saved.GameId}", saved);
}).WithName("SubmitScore");

app.MapGet("/api/scores/leaderboard/{gameId}", async (string gameId, int? top, GameStoreService service) =>
    Results.Ok(await service.GetLeaderboardAsync(gameId, top ?? 10)))
   .WithName("GetLeaderboard");

// --- YEREL AI ASİSTAN (LM STUDIO + GUARDRAILS) ---
app.MapPost("/api/ai/recommend", async (GameRecommendationRequest request, AiAssistantService aiService, CancellationToken ct) =>
    Results.Ok(new { recommendation = await aiService.RecommendGamesAsync(request, ct) }))
   .WithName("RecommendGames");

app.MapPost("/api/ai/summarize-reviews", async (ReviewSummaryRequest request, AiAssistantService aiService, CancellationToken ct) =>
    Results.Ok(new { summary = await aiService.SummarizeReviewsAsync(request, ct) }))
   .WithName("SummarizeReviews");

app.Run();
