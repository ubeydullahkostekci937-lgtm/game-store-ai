using System.Collections.Generic;
using System.Threading.Tasks;
using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces;

public interface IGameStoreRepository
{
    Task<(IReadOnlyList<Game> Items, int TotalCount)> GetGamesPagedAsync(
        string? genre = null,
        string? search = null,
        int page = 1,
        int pageSize = 20);

    Task<Game?> GetGameByIdAsync(string gameId);
    Task<IReadOnlyList<Game>> GetUserLibraryAsync(string userId);
    Task<bool> AddGameToLibraryAsync(string userId, string gameId);
    Task<bool> RemoveGameFromLibraryAsync(string userId, string gameId);
    Task<GameScore> AddScoreAsync(GameScore score);
    Task<IReadOnlyList<GameScore>> GetLeaderboardAsync(string gameId, int top = 10);
    Task<GameReview> AddReviewAsync(GameReview review);
    Task<IReadOnlyList<GameReview>> GetReviewsByGameAsync(string gameId);
    Task<IReadOnlyList<Campaign>> GetActiveCampaignsAsync();
    Task<Campaign> AddCampaignAsync(Campaign campaign);
}
