using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace GameStore.Application.Services;

public record UserAccount(int Id, string Username, string Email, string PasswordHash, string Role, DateTime CreatedAt);
public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string EmailOrUsername, string Password);
public record AuthResponse(int UserId, string Username, string Email, string Role, string AccessToken);

public class AuthService
{
    private readonly List<UserAccount> _users = new()
    {
        new UserAccount(1, "admin", "admin@gamestore.local", HashPassword("Admin123!"), "ADMIN", DateTime.UtcNow),
        new UserAccount(2, "ubeydullah", "ubeydullah@gamestore.local", HashPassword("User123!"), "USER", DateTime.UtcNow)
    };

    public static string HashPassword(string plain)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plain));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public AuthResponse Register(RegisterRequest req)
    {
        if (_users.Any(u => u.Email.Equals(req.Email, StringComparison.OrdinalIgnoreCase) ||
                            u.Username.Equals(req.Username, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Bu kullanıcı adı veya e-posta zaten kayıtlı.");

        var user = new UserAccount(_users.Count + 1, req.Username, req.Email.ToLowerInvariant(), HashPassword(req.Password), "USER", DateTime.UtcNow);
        _users.Add(user);
        return CreateTokenResponse(user);
    }

    public AuthResponse? Login(LoginRequest req, bool requireAdmin = false)
    {
        var hash = HashPassword(req.Password);
        var user = _users.FirstOrDefault(u =>
            (u.Email.Equals(req.EmailOrUsername, StringComparison.OrdinalIgnoreCase) ||
             u.Username.Equals(req.EmailOrUsername, StringComparison.OrdinalIgnoreCase)) &&
            u.PasswordHash == hash);

        if (user is null) return null;
        if (requireAdmin && !string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase)) return null;
        return CreateTokenResponse(user);
    }

    public IReadOnlyList<object> ListUsersForAdmin() =>
        _users.Select(u => (object)new { u.Id, u.Username, u.Email, u.Role, u.CreatedAt }).ToList();

    private static AuthResponse CreateTokenResponse(UserAccount user)
    {
        var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user.Id}:{user.Username}:{user.Role}:{DateTime.UtcNow:O}"));
        return new AuthResponse(user.Id, user.Username, user.Email, user.Role, $"gs_tok_{payload}");
    }
}
