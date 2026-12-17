using System.Threading.Tasks;
using GameStore.Application.DTOs;
using GameStore.Application.Services;
using GameStore.Domain.Exceptions;
using GameStore.Infrastructure.Repositories;
using Xunit;

namespace GameStore.Tests;

public class AuthServiceTests
{
    private const string TestSigningSecret = "unit-test-only-signing-secret-at-least-32-chars!";

    [Fact]
    public void HashPassword_ShouldGenerateUniqueSaltsAndVerifyCorrectly()
    {
        var hash1 = AuthService.HashPassword("StrongPass!2026");
        var hash2 = AuthService.HashPassword("StrongPass!2026");

        Assert.NotEqual(hash1, hash2);
        Assert.True(AuthService.VerifyPassword("StrongPass!2026", hash1));
        Assert.False(AuthService.VerifyPassword("WrongPass!2026", hash1));
    }

    [Fact]
    public async Task RegisterAndLoginAsync_ShouldIssueVerifiableSignedJwt()
    {
        var repo = new InMemoryUserRepository();
        var auth = new AuthService(repo, TestSigningSecret);

        var registered = await auth.RegisterAsync(new RegisterRequest("mehmet", "mehmet@example.com", "SecurePass123!"));
        Assert.Equal("USER", registered.Role);
        Assert.NotEmpty(registered.AccessToken);

        var principal = auth.ValidateToken($"Bearer {registered.AccessToken}");
        Assert.NotNull(principal);
        Assert.Equal("mehmet", principal!.Username);
        Assert.Equal("USER", principal.Role);

        // Kurcalanmış token reddedilmeli
        var tampered = registered.AccessToken + "tampered";
        Assert.Null(auth.ValidateToken(tampered));
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUser_ShouldThrowConflictException()
    {
        var repo = new InMemoryUserRepository();
        var auth = new AuthService(repo, TestSigningSecret);

        await auth.RegisterAsync(new RegisterRequest("zeynep", "zeynep@example.com", "SecurePass123!"));
        await Assert.ThrowsAsync<ConflictException>(() =>
            auth.RegisterAsync(new RegisterRequest("zeynep", "other@example.com", "SecurePass123!")));
    }

    [Fact]
    public async Task LoginAsync_NonAdminCallingAdminLogin_ShouldThrowForbiddenDomainException()
    {
        var repo = new InMemoryUserRepository();
        var auth = new AuthService(repo, TestSigningSecret);
        await auth.RegisterAsync(new RegisterRequest("normaluser", "normal@example.com", "SecurePass123!"));

        await Assert.ThrowsAsync<ForbiddenDomainException>(() =>
            auth.LoginAsync(new LoginRequest("normaluser", "SecurePass123!"), requireAdmin: true));
    }
}
