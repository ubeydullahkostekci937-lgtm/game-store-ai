using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameStore.Application.Interfaces;
using GameStore.Application.Services;
using GameStore.Domain.Entities;

namespace GameStore.Infrastructure.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly object _sync = new();
    private readonly List<UserAccount> _users = new();
    private int _nextId = 1;

    public InMemoryUserRepository(string? seedAdminPassword = null, string? seedUserPassword = null)
    {
        if (!string.IsNullOrWhiteSpace(seedAdminPassword))
        {
            _users.Add(new UserAccount
            {
                Id = _nextId++,
                Username = "admin",
                Email = "admin@gamestore.local",
                PasswordHash = AuthService.HashPassword(seedAdminPassword),
                Role = "ADMIN",
                CreatedAt = DateTime.UtcNow
            });
        }

        if (!string.IsNullOrWhiteSpace(seedUserPassword))
        {
            _users.Add(new UserAccount
            {
                Id = _nextId++,
                Username = "ubeydullah",
                Email = "ubeydullah@gamestore.local",
                PasswordHash = AuthService.HashPassword(seedUserPassword),
                Role = "USER",
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    public Task<UserAccount?> FindByEmailOrUsernameAsync(string emailOrUsername)
    {
        lock (_sync)
        {
            var user = _users.FirstOrDefault(u =>
                u.Email.Equals(emailOrUsername, StringComparison.OrdinalIgnoreCase) ||
                u.Username.Equals(emailOrUsername, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user);
        }
    }

    public Task<bool> ExistsAsync(string username, string email)
    {
        lock (_sync)
        {
            var exists = _users.Any(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(exists);
        }
    }

    public Task<UserAccount> AddAsync(UserAccount user)
    {
        lock (_sync)
        {
            user.Id = _nextId++;
            _users.Add(user);
            return Task.FromResult(user);
        }
    }

    public Task<IReadOnlyList<UserAccount>> GetAllAsync()
    {
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<UserAccount>>(_users.ToList());
        }
    }
}
