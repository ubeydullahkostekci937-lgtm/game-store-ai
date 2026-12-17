using System;
using System.Threading.Tasks;
using GameStore.Application.DTOs;
using GameStore.Application.Services;
using GameStore.Domain.Exceptions;
using GameStore.Infrastructure.Repositories;
using Xunit;

namespace GameStore.Tests;

public class GameStoreServiceTests
{
    private readonly GameStoreService _service;

    public GameStoreServiceTests()
    {
        var repository = new InMemoryGameStoreRepository();
        _service = new GameStoreService(repository);
    }

    [Fact]
    public async Task GetCatalogAsync_ShouldReturnPaginatedGamesWithActiveCampaignDiscounts()
    {
        var page = await _service.GetCatalogAsync(page: 1, pageSize: 30);
        Assert.Equal(28, page.TotalCount);

        Assert.NotEmpty(page.Items);
        Assert.Equal(1, page.Page);
        Assert.Contains(page.Items, g => g.Id == "snake" && g.IsPlayableInBrowser);
        Assert.Contains(page.Items, g => g.Id == "2048" && g.IsPlayableInBrowser);

        var tetris = Assert.Single(page.Items, g => g.Id == "tetris");
        Assert.Equal(30, tetris.ActiveDiscountPercent);
        Assert.True(tetris.FinalPrice < tetris.OriginalPrice);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 100)]
    public async Task GetCatalogAsync_WithInvalidPagination_ShouldThrowValidationException(int page, int pageSize)
    {
        await Assert.ThrowsAsync<ValidationException>(() => _service.GetCatalogAsync(page: page, pageSize: pageSize));
    }

    [Fact]
    public async Task SubmitScoreAsync_WithValidScore_ShouldPersistToLeaderboard()
    {
        var request = new SubmitScoreRequest("snake", 350, DateTime.UtcNow, "test-user");
        var saved = await _service.SubmitScoreAsync(request);

        Assert.Equal(350, saved.Score);
        var leaderboard = await _service.GetLeaderboardAsync("snake");
        Assert.Contains(leaderboard, s => s.UserId == "test-user" && s.Score == 350);
    }

    [Fact]
    public async Task SubmitScoreAsync_WithNegativeScore_ShouldThrowValidationException()
    {
        var request = new SubmitScoreRequest("snake", -10, DateTime.UtcNow, "test-user");
        await Assert.ThrowsAsync<ValidationException>(() => _service.SubmitScoreAsync(request));
    }

    [Fact]
    public async Task SubmitScoreAsync_WithUnknownGame_ShouldThrowNotFoundException()
    {
        var request = new SubmitScoreRequest("non-existent-game", 100, DateTime.UtcNow, "test-user");
        await Assert.ThrowsAsync<NotFoundException>(() => _service.SubmitScoreAsync(request));
    }

    [Fact]
    public async Task AddAndRemoveLibraryAsync_ShouldManageUserLibraryCorrectly()
    {
        var addedFirst = await _service.AddToLibraryAsync(new AddToLibraryRequest("player-1", "tetris"));
        var addedSecond = await _service.AddToLibraryAsync(new AddToLibraryRequest("player-1", "tetris"));

        Assert.True(addedFirst);
        Assert.False(addedSecond);

        var library = await _service.GetUserLibraryAsync("player-1");
        Assert.Contains(library, g => g.Id == "tetris");

        var removed = await _service.RemoveFromLibraryAsync("player-1", "tetris");
        Assert.True(removed);
    }

    [Fact]
    public async Task AddToLibraryAsync_WithUnknownGame_ShouldThrowNotFoundException()
    {
        var request = new AddToLibraryRequest("test-user", "unknown-game-id");
        await Assert.ThrowsAsync<NotFoundException>(() => _service.AddToLibraryAsync(request));
    }

    [Fact]
    public async Task AddReviewAsync_WithValidInput_ShouldPersistAndReturnInList()
    {
        var review = await _service.AddReviewAsync("snake", new CreateReviewRequest("ayse", 5, "Harika retro atmosfer!"));
        Assert.Equal("ayse", review.UserName);

        var reviews = await _service.GetReviewsAsync("snake");
        Assert.Contains(reviews, r => r.UserName == "ayse" && r.Rating == 5);
    }

    [Theory]
    [InlineData(0, "Çok kısa")]
    [InlineData(6, "Geçersiz puan")]
    [InlineData(4, "ab")]
    public async Task AddReviewAsync_WithInvalidInput_ShouldThrowValidationException(int rating, string comment)
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.AddReviewAsync("snake", new CreateReviewRequest("ayse", rating, comment)));
    }

    [Fact]
    public async Task CreateCampaignAsync_WithInvalidDateRangeOrDiscount_ShouldThrowValidationException()
    {
        var now = DateTime.UtcNow;
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.CreateCampaignAsync(new CreateCampaignRequest("tetris", "Hatalı İndirim", 95, now, now.AddDays(5))));

        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.CreateCampaignAsync(new CreateCampaignRequest("tetris", "Ters Tarih", 20, now.AddDays(5), now)));
    }
}
