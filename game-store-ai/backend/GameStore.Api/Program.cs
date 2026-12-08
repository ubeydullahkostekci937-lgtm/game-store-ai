using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;
using GameStore.Application.Services;
using GameStore.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// PostgreSQL bağlantısı tanımlıysa PostgresGameStoreRepository, yoksa InMemoryRepository kullanılır
var pgConn = builder.Configuration.GetConnectionString("Postgres");
if (!string.IsNullOrWhiteSpace(pgConn))
    builder.Services.AddSingleton<IGameStoreRepository>(_ => new PostgresGameStoreRepository(pgConn));
else
    builder.Services.AddSingleton<IGameStoreRepository, InMemoryGameStoreRepository>();

builder.Services.AddSingleton<AuthService>();
builder.Services.AddScoped<GameStoreService>();
builder.Services.AddHttpClient<AiAssistantService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowFrontend");

// --- AUTH (KULLANICI & ADMIN GİRİŞİ) ---
app.MapPost("/api/auth/register", (RegisterRequest request, AuthService auth) =>
{
    try { return Results.Created("/api/auth/me", auth.Register(request)); }
    catch (InvalidOperationException ex) { return Results.Conflict(new { error = ex.Message }); }
}).WithName("RegisterUser");

app.MapPost("/api/auth/login", (LoginRequest request, AuthService auth) =>
{
    var res = auth.Login(request, requireAdmin: false);
    return res is null ? Results.Unauthorized() : Results.Ok(res);
}).WithName("LoginUser");

app.MapPost("/api/auth/admin-login", (LoginRequest request, AuthService auth) =>
{
    var res = auth.Login(request, requireAdmin: true);
    return res is null ? Results.Unauthorized() : Results.Ok(res);
}).WithName("LoginAdmin");

app.MapGet("/api/admin/users", (AuthService auth) =>
    Results.Ok(auth.ListUsersForAdmin()))
   .WithName("AdminListUsers");

// --- MAĞAZA, KÜTÜPHANE, SKOR VE AI ---
app.MapGet("/api/games", async (GameStoreService service) =>
    Results.Ok(await service.GetCatalogAsync()))
   .WithName("GetCatalog");

app.MapGet("/api/library/{userId}", async (string userId, GameStoreService service) =>
    Results.Ok(await service.GetUserLibraryAsync(userId)))
   .WithName("GetUserLibrary");

app.MapPost("/api/library", async (AddToLibraryRequest request, GameStoreService service) =>
{
    var added = await service.AddToLibraryAsync(request);
    return Results.Ok(new { added, request.UserId, request.GameId });
}).WithName("AddToLibrary");

app.MapPost("/api/scores", async (SubmitScoreRequest request, GameStoreService service) =>
{
    var saved = await service.SubmitScoreAsync(request);
    return Results.Created($"/api/scores/leaderboard/{saved.GameId}", saved);
}).WithName("SubmitScore");

app.MapGet("/api/scores/leaderboard/{gameId}", async (string gameId, GameStoreService service) =>
    Results.Ok(await service.GetLeaderboardAsync(gameId)))
   .WithName("GetLeaderboard");

app.MapPost("/api/ai/recommend", async (GameRecommendationRequest request, AiAssistantService aiService) =>
    Results.Ok(new { recommendation = await aiService.RecommendGamesAsync(request) }))
   .WithName("RecommendGames");

app.MapPost("/api/ai/summarize-reviews", async (ReviewSummaryRequest request, AiAssistantService aiService) =>
    Results.Ok(new { summary = await aiService.SummarizeReviewsAsync(request) }))
   .WithName("SummarizeReviews");

app.Run();
