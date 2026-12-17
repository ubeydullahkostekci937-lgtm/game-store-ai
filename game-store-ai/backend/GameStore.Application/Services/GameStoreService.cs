using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;

namespace GameStore.Application.Services;

public class GameStoreService
{
    private const int MinPageSize = 1;
    private const int MaxPageSize = 50;
    private const int MinRating = 1;
    private const int MaxRating = 5;
    private const int MinDiscountPercent = 1;
    private const int MaxDiscountPercent = 90;

    private readonly IGameStoreRepository _repository;

    public GameStoreService(IGameStoreRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<GameCatalogItemDto>> GetCatalogAsync(
        string? genre = null,
        string? search = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1)
            throw new ValidationException("Sayfa numarası 1 veya daha büyük olmalıdır.");

        if (pageSize < MinPageSize || pageSize > MaxPageSize)
            throw new ValidationException($"Sayfa boyutu {MinPageSize} ile {MaxPageSize} arasında olmalıdır.");

        var (games, totalCount) = await _repository.GetGamesPagedAsync(genre, search, page, pageSize);
        var activeCampaigns = await _repository.GetActiveCampaignsAsync();
        var now = DateTime.UtcNow;

        var campaignByGame = activeCampaigns
            .Where(c => c.IsCurrentlyActive(now))
            .GroupBy(c => c.GameId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.DiscountPercent).First());

        var items = games.Select(game =>
        {
            campaignByGame.TryGetValue(game.Id, out var campaign);
            var finalPrice = campaign is not null
                ? campaign.CalculateDiscountedPrice(game.Price)
                : game.Price;

            return new GameCatalogItemDto(
                game.Id,
                game.Title,
                game.Genre,
                game.Difficulty,
                game.Description,
                game.Price,
                finalPrice,
                campaign?.DiscountPercent,
                campaign?.Title,
                game.IsPlayableInBrowser,
                game.PlayRoute,
                game.Rating);
        }).ToList();

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResult<GameCatalogItemDto>(items, page, pageSize, totalCount, totalPages);
    }

    public async Task<Game> GetGameByIdAsync(string gameId)
    {
        if (string.IsNullOrWhiteSpace(gameId))
            throw new ValidationException("Oyun kimliği boş olamaz.");

        return await _repository.GetGameByIdAsync(gameId)
            ?? throw new NotFoundException($"'{gameId}' kodlu oyun bulunamadı.");
    }

    public Task<IReadOnlyList<Game>> GetUserLibraryAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ValidationException("Kullanıcı kimliği boş olamaz.");

        return _repository.GetUserLibraryAsync(userId);
    }

    public async Task<bool> AddToLibraryAsync(AddToLibraryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            throw new ValidationException("Kullanıcı kimliği boş olamaz.");

        if (string.IsNullOrWhiteSpace(request.GameId))
            throw new ValidationException("Oyun kimliği boş olamaz.");

        var game = await _repository.GetGameByIdAsync(request.GameId);
        if (game is null)
            throw new NotFoundException($"'{request.GameId}' kodlu oyun bulunamadı.");

        return await _repository.AddGameToLibraryAsync(request.UserId, request.GameId);
    }

    public async Task<bool> RemoveFromLibraryAsync(string userId, string gameId)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(gameId))
            throw new ValidationException("Kullanıcı ve oyun kimliği zorunludur.");

        return await _repository.RemoveGameFromLibraryAsync(userId, gameId);
    }

    public async Task<GameScore> SubmitScoreAsync(SubmitScoreRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.GameId))
            throw new ValidationException("Oyun kimliği zorunludur.");

        if (request.Score < 0)
            throw new ValidationException("Skor negatif olamaz.");

        var game = await _repository.GetGameByIdAsync(request.GameId);
        if (game is null)
            throw new NotFoundException($"'{request.GameId}' kodlu oyun bulunamadı.");

        var entity = new GameScore
        {
            GameId = request.GameId,
            UserId = string.IsNullOrWhiteSpace(request.UserId) ? "default-user" : request.UserId.Trim(),
            Score = request.Score,
            PlayedAt = request.PlayedAt ?? DateTime.UtcNow
        };

        return await _repository.AddScoreAsync(entity);
    }

    public async Task<IReadOnlyList<GameScore>> GetLeaderboardAsync(string gameId, int top = 10)
    {
        if (string.IsNullOrWhiteSpace(gameId))
            throw new ValidationException("Oyun kimliği zorunludur.");

        if (top < 1 || top > 100)
            throw new ValidationException("Liderlik tablosu limiti 1 ile 100 arasında olmalıdır.");

        return await _repository.GetLeaderboardAsync(gameId, top);
    }

    public async Task<GameReview> AddReviewAsync(string gameId, CreateReviewRequest request)
    {
        if (string.IsNullOrWhiteSpace(gameId))
            throw new ValidationException("Oyun kimliği zorunludur.");

        if (string.IsNullOrWhiteSpace(request.UserName))
            throw new ValidationException("Kullanıcı adı zorunludur.");

        if (request.Rating < MinRating || request.Rating > MaxRating)
            throw new ValidationException($"Puan {MinRating} ile {MaxRating} arasında olmalıdır.");

        if (string.IsNullOrWhiteSpace(request.Comment) || request.Comment.Trim().Length < 3)
            throw new ValidationException("Yorum en az 3 karakter olmalıdır.");

        var game = await _repository.GetGameByIdAsync(gameId);
        if (game is null)
            throw new NotFoundException($"'{gameId}' kodlu oyun bulunamadı.");

        var review = new GameReview
        {
            GameId = gameId,
            UserName = request.UserName.Trim(),
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        return await _repository.AddReviewAsync(review);
    }

    public async Task<IReadOnlyList<GameReview>> GetReviewsAsync(string gameId)
    {
        if (string.IsNullOrWhiteSpace(gameId))
            throw new ValidationException("Oyun kimliği zorunludur.");

        return await _repository.GetReviewsByGameAsync(gameId);
    }

    public Task<IReadOnlyList<Campaign>> GetActiveCampaignsAsync() =>
        _repository.GetActiveCampaignsAsync();

    public async Task<Campaign> CreateCampaignAsync(CreateCampaignRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.GameId))
            throw new ValidationException("Kampanya için oyun kimliği zorunludur.");

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationException("Kampanya başlığı zorunludur.");

        if (request.DiscountPercent < MinDiscountPercent || request.DiscountPercent > MaxDiscountPercent)
            throw new ValidationException($"İndirim oranı %{MinDiscountPercent} ile %{MaxDiscountPercent} arasında olmalıdır.");

        if (request.EndsAt <= request.StartsAt)
            throw new ValidationException("Kampanya bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

        var game = await _repository.GetGameByIdAsync(request.GameId);
        if (game is null)
            throw new NotFoundException($"'{request.GameId}' kodlu oyun bulunamadı.");

        var campaign = new Campaign
        {
            GameId = request.GameId,
            Title = request.Title.Trim(),
            DiscountPercent = request.DiscountPercent,
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            IsActive = true
        };

        return await _repository.AddCampaignAsync(campaign);
    }
}
