using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GameStore.Application.DTOs;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;

namespace GameStore.Application.Services;

/// <summary>
/// Güvenli kimlik doğrulama servisi:
/// - Parolalar tuzlanmış PBKDF2-SHA256 (100.000 iterasyon) ile özetlenir.
/// - Erişim belirteçleri HMAC-SHA256 imzalı standart JWT (header.payload.signature) formatındadır.
/// - Sabit süreli (constant-time) karşılaştırma ile zamanlama saldırıları önlenir.
/// </summary>
public class AuthService
{
    private const int Pbkdf2Iterations = 100_000;
    private const int SaltSizeBytes = 16;
    private const int HashSizeBytes = 32;
    private const int MinPasswordLength = 8;

    private readonly IUserRepository _userRepository;
    private readonly byte[] _jwtSecretBytes;
    private readonly TimeSpan _tokenLifetime;

    public AuthService(
        IUserRepository userRepository,
        string? jwtSecret = null,
        int tokenExpirationMinutes = 120)
    {
        _userRepository = userRepository;
        var resolvedSecret = string.IsNullOrWhiteSpace(jwtSecret)
            ? Convert.ToHexString(RandomNumberGenerator.GetBytes(32))
            : jwtSecret;
        _jwtSecretBytes = Encoding.UTF8.GetBytes(resolvedSecret);
        _tokenLifetime = TimeSpan.FromMinutes(Math.Clamp(tokenExpirationMinutes, 5, 1440));
    }

    public static string HashPassword(string plainPassword)
    {
        if (string.IsNullOrEmpty(plainPassword))
            throw new ValidationException("Parola boş olamaz.");

        var salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            plainPassword,
            salt,
            Pbkdf2Iterations,
            HashAlgorithmName.SHA256,
            HashSizeBytes);

        return $"pbkdf2-sha256${Pbkdf2Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string plainPassword, string storedHash)
    {
        if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
            return false;

        var parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out var iterations))
            return false;

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expectedHash = Convert.FromBase64String(parts[3]);
            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                plainPassword,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || req.Username.Trim().Length < 3)
            throw new ValidationException("Kullanıcı adı en az 3 karakter olmalıdır.");

        if (string.IsNullOrWhiteSpace(req.Email) || !req.Email.Contains('@'))
            throw new ValidationException("Geçerli bir e-posta adresi giriniz.");

        if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < MinPasswordLength)
            throw new ValidationException($"Parola en az {MinPasswordLength} karakter olmalıdır.");

        var normalizedUser = req.Username.Trim();
        var normalizedEmail = req.Email.Trim().ToLowerInvariant();

        if (await _userRepository.ExistsAsync(normalizedUser, normalizedEmail))
            throw new ConflictException("Bu kullanıcı adı veya e-posta zaten kayıtlı.");

        var created = await _userRepository.AddAsync(new UserAccount
        {
            Username = normalizedUser,
            Email = normalizedEmail,
            PasswordHash = HashPassword(req.Password),
            Role = "USER",
            CreatedAt = DateTime.UtcNow
        });

        return CreateTokenResponse(created);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req, bool requireAdmin = false)
    {
        if (string.IsNullOrWhiteSpace(req.EmailOrUsername) || string.IsNullOrWhiteSpace(req.Password))
            throw new ValidationException("Kullanıcı adı/e-posta ve parola zorunludur.");

        var user = await _userRepository.FindByEmailOrUsernameAsync(req.EmailOrUsername.Trim());
        if (user is null || !VerifyPassword(req.Password, user.PasswordHash))
            throw new UnauthorizedDomainException("Geçersiz kimlik bilgileri.");

        if (requireAdmin && !string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenDomainException("Bu işlem için yönetici (ADMIN) yetkisi gereklidir.");

        return CreateTokenResponse(user);
    }

    public async Task<IReadOnlyList<UserSummaryDto>> ListUsersForAdminAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users
            .Select(u => new UserSummaryDto(u.Id, u.Username, u.Email, u.Role, u.CreatedAt))
            .ToList();
    }

    public AuthenticatedPrincipal? ValidateToken(string? bearerToken)
    {
        if (string.IsNullOrWhiteSpace(bearerToken))
            return null;

        var token = bearerToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? bearerToken["Bearer ".Length..].Trim()
            : bearerToken.Trim();

        var segments = token.Split('.');
        if (segments.Length != 3)
            return null;

        var signingInput = $"{segments[0]}.{segments[1]}";
        var expectedSignature = ComputeHmacSha256Base64Url(signingInput);

        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(segments[2]),
                Encoding.UTF8.GetBytes(expectedSignature)))
            return null;

        try
        {
            var payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(segments[1]));
            using var doc = JsonDocument.Parse(payloadJson);
            var root = doc.RootElement;

            var exp = root.GetProperty("exp").GetInt64();
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= exp)
                return null;

            var userId = root.GetProperty("sub").GetInt32();
            var username = root.GetProperty("unique_name").GetString() ?? string.Empty;
            var role = root.GetProperty("role").GetString() ?? "USER";

            return new AuthenticatedPrincipal(userId, username, role);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private AuthResponse CreateTokenResponse(UserAccount user)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.Add(_tokenLifetime);

        var header = Base64UrlEncode(Encoding.UTF8.GetBytes("{"alg":"HS256","typ":"JWT"}"));
        var payloadObj = new
        {
            sub = user.Id,
            unique_name = user.Username,
            role = user.Role,
            iat = new DateTimeOffset(now).ToUnixTimeSeconds(),
            exp = new DateTimeOffset(expiresAt).ToUnixTimeSeconds()
        };
        var payload = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payloadObj)));
        var signature = ComputeHmacSha256Base64Url($"{header}.{payload}");

        return new AuthResponse(
            user.Id,
            user.Username,
            user.Email,
            user.Role,
            $"{header}.{payload}.{signature}",
            expiresAt);
    }

    private string ComputeHmacSha256Base64Url(string input)
    {
        using var hmac = new HMACSHA256(_jwtSecretBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }
        return Convert.FromBase64String(padded);
    }
}
