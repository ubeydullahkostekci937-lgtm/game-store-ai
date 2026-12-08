using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using Npgsql;

namespace GameStore.Infrastructure.Repositories;

/// <summary>
/// PostgreSQL 16 (docker-compose.yml içindeki gamestoredb) için gerçek SQL repository.
/// Kullanmak için GameStore.Infrastructure projesine `dotnet add package Npgsql` ekleyin.
/// </summary>
public class PostgresGameStoreRepository : IGameStoreRepository
{
    private readonly string _connectionString;

    public PostgresGameStoreRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<Game>> GetAllGamesAsync()
    {
        var list = new List<Game>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT id, title, genre, description, price, is_playable_in_browser, play_route, rating FROM games ORDER BY rating DESC", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Game
            {
                Id = reader.GetString(0),
                Title = reader.GetString(1),
                Genre = reader.GetString(2),
                Description = reader.GetString(3),
                Price = reader.GetDecimal(4),
                IsPlayableInBrowser = reader.GetBoolean(5),
                PlayRoute = reader.GetString(6),
                Rating = Convert.ToDouble(reader.GetDecimal(7))
            });
        }
        return list;
    }

    public async Task<Game?> GetGameByIdAsync(string gameId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT id, title, genre, description, price, is_playable_in_browser, play_route, rating FROM games WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", gameId);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;
        return new Game
        {
            Id = reader.GetString(0),
            Title = reader.GetString(1),
            Genre = reader.GetString(2),
            Description = reader.GetString(3),
            Price = reader.GetDecimal(4),
            IsPlayableInBrowser = reader.GetBoolean(5),
            PlayRoute = reader.GetString(6),
            Rating = Convert.ToDouble(reader.GetDecimal(7))
        };
    }

    public async Task<IReadOnlyList<Game>> GetUserLibraryAsync(string userId)
    {
        var list = new List<Game>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT g.id, g.title, g.genre, g.description, g.price, g.is_playable_in_browser, g.play_route, g.rating
            FROM library_items l
            JOIN games g ON g.id = l.game_id
            JOIN users u ON u.id = l.user_id
            WHERE u.username = @username", conn);
        cmd.Parameters.AddWithValue("username", userId);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Game
            {
                Id = reader.GetString(0),
                Title = reader.GetString(1),
                Genre = reader.GetString(2),
                Description = reader.GetString(3),
                Price = reader.GetDecimal(4),
                IsPlayableInBrowser = reader.GetBoolean(5),
                PlayRoute = reader.GetString(6),
                Rating = Convert.ToDouble(reader.GetDecimal(7))
            });
        }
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

    public async Task<GameScore> AddScoreAsync(GameScore score)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO game_scores (user_id, game_id, score, played_at)
            SELECT id, @gameId, @score, @playedAt FROM users WHERE username = @username", conn);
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
}
