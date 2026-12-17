using System;
using System.Collections.Generic;

namespace GameStore.Application.DTOs;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public record GameCatalogItemDto(
    string Id,
    string Title,
    string Genre,
    string Difficulty,
    string Description,
    decimal OriginalPrice,
    decimal FinalPrice,
    int? ActiveDiscountPercent,
    string? ActiveCampaignTitle,
    bool IsPlayableInBrowser,
    string PlayRoute,
    double Rating);

public record AddToLibraryRequest(string UserId, string GameId);
public record SubmitScoreRequest(string GameId, int Score, DateTime? PlayedAt, string UserId = "default-user");
public record CreateReviewRequest(string UserName, int Rating, string Comment);
public record CreateCampaignRequest(string GameId, string Title, int DiscountPercent, DateTime StartsAt, DateTime EndsAt);
public record ReviewSummaryRequest(string GameId, List<string> Reviews);
public record GameRecommendationRequest(string UserId, List<string> FavoriteGenres, int RecentSnakeScore, int Recent2048Score);

public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string EmailOrUsername, string Password);
public record AuthResponse(int UserId, string Username, string Email, string Role, string AccessToken, DateTime ExpiresAtUtc);
public record UserSummaryDto(int Id, string Username, string Email, string Role, DateTime CreatedAt);
public record AuthenticatedPrincipal(int UserId, string Username, string Role);

public record ApiErrorDetail(string Kind, string Message);
public record ApiErrorResponse(ApiErrorDetail Error, string RequestId);
