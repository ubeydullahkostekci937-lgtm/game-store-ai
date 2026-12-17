using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using Npgsql;

namespace GameStore.Infrastructure.Repositories;

/// <summary>
/// PostgreSQL 16 (gamestoredb) için tamamen parametreli SQL sorguları kullanan repository.
/// </summary>
public class PostgresGameStoreRepository : IGameStoreRepository
{
    private readonly string _connectionString;

    public PostgresGameStoreRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<(IReadOnlyList<Game> Items, int TotalCount)> GetGamesPagedAsync(
        string? genre = null,
        string? search = null,
        int page = 1,
        int pageSize = 20)
    {
        var list = new List<Game>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var genrePattern = string.IsNullOrWhiteSpace(genre) ? null : $"%{genre.Trim()}%";
        var searchPattern = string.IsNullOrWhiteSpace(search) ? null : $"%{search.Trim()}%";

        await using var countCmd = new NpgsqlCommand(@"
            SELECT COUNT(*) FROM games
            WHERE (@genre IS NULL OR genre ILIKE @genre)
              AND (@search IS NULL OR title ILIKE @search OR description ILIKE @search)", conn);
        countCmd.Parameters.AddWithValue("genre", (object?)genrePattern ?? DBNull.Value);
        countCmd.Parameters.AddWithValue("search", (object?)searchPattern ?? DBNull.Value);
        var totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync());

        await using var cmd = new NpgsqlCommand(@"
            SELECT id, title, genre, difficulty, description, price, is_playable_in_browser, play_route, rating
            FROM games
            WHERE (@genre IS NULL OR genre ILIKE @genre)
              AND (@search IS NULL OR title ILIKE @search OR description ILIKE @search)
            ORDER BY rating DESC, title ASC
            LIMIT @limit OFFSET @offset", conn);
        cmd.Parameters.AddWithValue("genre", (object?)genrePattern ?? DBNull.Value);
        cmd.Parameters.AddWithValue("search", (object?)searchPattern ?? DBNull.Value);
        cmd.Parameters.AddWithValue("limit", pageSize);
        cmd.Parameters.AddWithValue("offset", (page - 1) * pageSize);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapGame(reader));

        return (list, totalCount);
    }

    public async Task<Game?> GetGameByIdAsync(string gameId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT id, title, genre, difficulty, description, price, is_playable_in_browser, play_route, rating
            FROM games WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", gameId);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapGame(reader) : null;
    }

    public async Task<IReadOnlyList<Game>> GetUserLibraryAsync(string userId)
    {
        var list = new List<Game>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT g.id, g.title, g.genre, g.difficulty, g.description, g.price, g.is_playable_in_browser, g.play_route, g.rating
            FROM library_items l
            JOIN games g ON g.id = l.game_id
            JOIN users u ON u.id = l.user_id
            WHERE u.username = @username", conn);
        cmd.Parameters.AddWithValue("username", userId);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapGame(reader));
        return list;
    }

    public async Task<bool> AddGameToLibraryAsync(string userId, string gameId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO library_items (user_id, game_id)
            SELECT id, @gameId FROM users WHERE username = @username
            ON CONFLICT (user_id, game_id) DO NOTHING", conn);
        cmd.Parameters.AddWithValue("username", userId);
        cmd.Parameters.AddWithValue("gameId", gameId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> RemoveGameFromLibraryAsync(string userId, string gameId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            DELETE FROM library_items
            WHERE game_id = @gameId
              AND user_id = (SELECT id FROM users WHERE username = @username)", conn);
        cmd.Parameters.AddWithValue("username", userId);
        cmd.Parameters.AddWithValue("gameId", gameId);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<GameScore> AddScoreAsync(GameScore score)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO game_scores (id, user_id, game_id, score, played_at)
            SELECT @id, id, @gameId, @score, @playedAt FROM users WHERE username = @username", conn);
        cmd.Parameters.AddWithValue("id", score.Id);
        cmd.Parameters.AddWithValue("username", score.UserId);
        cmd.Parameters.AddWithValue("gameId", score.GameId);
        cmd.Parameters.AddWithValue("score", score.Score);
        cmd.Parameters.AddWithValue("playedAt", score.PlayedAt);
        await cmd.ExecuteNonQueryAsync();
        return score;
    }

    public async Task<IReadOnlyList<GameScore>> GetLeaderboardAsync(string gameId, int top = 10)
    {
        var list = new List<GameScore>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT s.id, u.username, s.game_id, s.score, s.played_at
            FROM game_scores s
            JOIN users u ON u.id = s.user_id
            WHERE s.game_id = @gameId
            ORDER BY s.score DESC
            LIMIT @top", conn);
        cmd.Parameters.AddWithValue("gameId", gameId);
        cmd.Parameters.AddWithValue("top", top);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new GameScore
            {
                Id = reader.GetGuid(0),
                UserId = reader.GetString(1),
                GameId = reader.GetString(2),
                Score = reader.GetInt32(3),
                PlayedAt = reader.GetDateTime(4)
            });
        }
        return list;
    }

    public async Task<GameReview> AddReviewAsync(GameReview review)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO game_reviews (id, user_id, game_id, rating, comment, created_at)
            SELECT @id, id, @gameId, @rating, @comment, @createdAt FROM users WHERE username = @username", conn);
        cmd.Parameters.AddWithValue("id", review.Id);
        cmd.Parameters.AddWithValue("username", review.UserName);
        cmd.Parameters.AddWithValue("gameId", review.GameId);
        cmd.Parameters.AddWithValue("rating", review.Rating);
        cmd.Parameters.AddWithValue("comment", review.Comment);
        cmd.Parameters.AddWithValue("createdAt", review.CreatedAt);
        await cmd.ExecuteNonQueryAsync();
        return review;
    }

    public async Task<IReadOnlyList<GameReview>> GetReviewsByGameAsync(string gameId)
    {
        var list = new List<GameReview>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT r.id, r.game_id, u.username, r.rating, r.comment, r.created_at
            FROM game_reviews r
            JOIN users u ON u.id = r.user_id
            WHERE r.game_id = @gameId
            ORDER BY r.created_at DESC", conn);
        cmd.Parameters.AddWithValue("gameId", gameId);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new GameReview
            {
                Id = reader.GetGuid(0),
                GameId = reader.GetString(1),
                UserName = reader.GetString(2),
                Rating = reader.GetInt32(3),
                Comment = reader.GetString(4),
                CreatedAt = reader.GetDateTime(5)
            });
        }
        return list;
    }

    public async Task<IReadOnlyList<Campaign>> GetActiveCampaignsAsync()
    {
        var list = new List<Campaign>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT id, game_id, title, discount_percent, starts_at, ends_at, is_active
            FROM campaigns
            WHERE is_active = TRUE AND NOW() BETWEEN starts_at AND ends_at
            ORDER BY discount_percent DESC", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Campaign
            {
                Id = reader.GetGuid(0),
                GameId = reader.GetString(1),
                Title = reader.GetString(2),
                DiscountPercent = reader.GetInt32(3),
                StartsAt = reader.GetDateTime(4),
                EndsAt = reader.GetDateTime(5),
                IsActive = reader.GetBoolean(6)
            });
        }
        return list;
    }

    public async Task<Campaign> AddCampaignAsync(Campaign campaign)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO campaigns (id, game_id, title, discount_percent, starts_at, ends_at, is_active)
            VALUES (@id, @gameId, @title, @discountPercent, @startsAt, @endsAt, @isActive)", conn);
        cmd.Parameters.AddWithValue("id", campaign.Id);
        cmd.Parameters.AddWithValue("gameId", campaign.GameId);
        cmd.Parameters.AddWithValue("title", campaign.Title);
        cmd.Parameters.AddWithValue("discountPercent", campaign.DiscountPercent);
        cmd.Parameters.AddWithValue("startsAt", campaign.StartsAt);
        cmd.Parameters.AddWithValue("endsAt", campaign.EndsAt);
        cmd.Parameters.AddWithValue("isActive", campaign.IsActive);
        await cmd.ExecuteNonQueryAsync();
        return campaign;
    }

    private static Game MapGame(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetString(0),
        Title = reader.GetString(1),
        Genre = reader.GetString(2),
        Difficulty = reader.GetString(3),
        Description = reader.GetString(4),
        Price = reader.GetDecimal(5),
        IsPlayableInBrowser = reader.GetBoolean(6),
        PlayRoute = reader.GetString(7),
        Rating = Convert.ToDouble(reader.GetDecimal(8))
    };
}
