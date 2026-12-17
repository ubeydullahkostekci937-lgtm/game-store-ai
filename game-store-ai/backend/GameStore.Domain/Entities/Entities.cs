using System;

namespace GameStore.Domain.Entities;

public class UserAccount
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "USER";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Game
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Difficulty { get; set; } = "Kolay";
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsPlayableInBrowser { get; set; }
    public string PlayRoute { get; set; } = string.Empty;
    public double Rating { get; set; }
}

public class LibraryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "default-user";
    public string GameId { get; set; } = string.Empty;
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

public class GameScore
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "default-user";
    public string GameId { get; set; } = string.Empty;
    public int Score { get; set; }
    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;
}

public class GameReview
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string GameId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Campaign
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string GameId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool IsActive { get; set; } = true;

    public bool IsCurrentlyActive(DateTime utcNow) =>
        IsActive && utcNow >= StartsAt && utcNow <= EndsAt;

    public decimal CalculateDiscountedPrice(decimal basePrice)
    {
        if (basePrice <= 0 || DiscountPercent <= 0)
            return basePrice;

        var discounted = basePrice * (1m - (DiscountPercent / 100m));
        return Math.Round(discounted, 2, MidpointRounding.AwayFromZero);
    }
}
