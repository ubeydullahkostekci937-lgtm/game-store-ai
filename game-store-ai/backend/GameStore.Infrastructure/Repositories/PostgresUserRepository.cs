using System.Collections.Generic;
using System.Threading.Tasks;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using Npgsql;

namespace GameStore.Infrastructure.Repositories;

/// <summary>
/// PostgreSQL 16 için parametreli sorgularla (SQL Injection korumalı) kullanıcı deposu.
/// </summary>
public class PostgresUserRepository : IUserRepository
{
    private readonly string _connectionString;

    public PostgresUserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<UserAccount?> FindByEmailOrUsernameAsync(string emailOrUsername)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT id, username, email, password_hash, role, created_at
            FROM users
            WHERE LOWER(email) = LOWER(@key) OR LOWER(username) = LOWER(@key)
            LIMIT 1", conn);
        cmd.Parameters.AddWithValue("key", emailOrUsername);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new UserAccount
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            Email = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            Role = reader.GetString(4),
            CreatedAt = reader.GetDateTime(5)
        };
    }

    public async Task<bool> ExistsAsync(string username, string email)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            SELECT EXISTS(
                SELECT 1 FROM users
                WHERE LOWER(username) = LOWER(@username) OR LOWER(email) = LOWER(@email)
            )", conn);
        cmd.Parameters.AddWithValue("username", username);
        cmd.Parameters.AddWithValue("email", email);
        var result = await cmd.ExecuteScalarAsync();
        return result is bool exists && exists;
    }

    public async Task<UserAccount> AddAsync(UserAccount user)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO users (username, email, password_hash, role, created_at)
            VALUES (@username, @email, @passwordHash, @role, @createdAt)
            RETURNING id", conn);
        cmd.Parameters.AddWithValue("username", user.Username);
        cmd.Parameters.AddWithValue("email", user.Email);
        cmd.Parameters.AddWithValue("passwordHash", user.PasswordHash);
        cmd.Parameters.AddWithValue("role", user.Role);
        cmd.Parameters.AddWithValue("createdAt", user.CreatedAt);

        user.Id = (int)(await cmd.ExecuteScalarAsync() ?? 0);
        return user;
    }

    public async Task<IReadOnlyList<UserAccount>> GetAllAsync()
    {
        var list = new List<UserAccount>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT id, username, email, password_hash, role, created_at FROM users ORDER BY id ASC", conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new UserAccount
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Email = reader.GetString(2),
                PasswordHash = reader.GetString(3),
                Role = reader.GetString(4),
                CreatedAt = reader.GetDateTime(5)
            });
        }
        return list;
    }
}
