using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;

namespace GameStore.Infrastructure.Repositories;

/// <summary>
/// PostgreSQL bağlantısı tanımlı olmadığında veya xUnit testlerinde kullanılan
/// thread-safe, 28 oyunluk tam katalog içeren bellek içi depo.
/// </summary>
public class InMemoryGameStoreRepository : IGameStoreRepository
{
    private readonly object _sync = new();

    private readonly List<Game> _games = new()
    {
        new Game { Id = "snake", Title = "Neon Yılan (Snake)", Genre = "Arcade / Refleks", Difficulty = "Kolay", Description = "HTML5 Canvas üzerinde klasik yılan mekaniği ve liderlik tablosu.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/snake", Rating = 4.8 },
        new Game { Id = "2048", Title = "2048 Strateji Küpleri", Genre = "Bulmaca / Matematik", Difficulty = "Kolay", Description = "2'nin kuvvetlerini birleştirerek 2048 karosuna ulaşın.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/2048", Rating = 4.9 },
        new Game { Id = "memory", Title = "Hafıza Kartları", Genre = "Zeka / Eşleştirme", Difficulty = "Kolay", Description = "8 çift sembolü en az hamlede eşleştirin.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/memory", Rating = 4.7 },
        new Game { Id = "flappy", Title = "Flappy Neon", Genre = "Refleks / Sonsuz", Difficulty = "Kolay", Description = "Kristal sütunların arasından geçerek en yüksek skoru yapın.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/flappy", Rating = 4.6 },
        new Game { Id = "pong", Title = "Pong AI", Genre = "Spor / Klasik", Difficulty = "Kolay", Description = "Yapay zeka rakibine karşı 5 sayı alan kazanır.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/pong", Rating = 4.5 },
        new Game { Id = "minesweeper", Title = "Mayın Tarlası", Genre = "Strateji / Mantık", Difficulty = "Orta", Description = "8x8 alanda 10 mayına basmadan tüm güvenli hücreleri açın.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/minesweeper", Rating = 4.8 },
        new Game { Id = "breakout", Title = "Tuğla Kırma (Breakout)", Genre = "Arcade / Fizik", Difficulty = "Orta", Description = "Raketle topu yönlendirip tüm blokları parçalayın.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/breakout", Rating = 4.7 },
        new Game { Id = "tetris", Title = "Blok Matrisi (Tetris)", Genre = "Arcade / P0013", Difficulty = "Orta", Description = "Tetromino döndürme ve satır temizleme oyunu.", Price = 49.90m, IsPlayableInBrowser = true, PlayRoute = "/play/tetris", Rating = 4.9 },
        new Game { Id = "invaders", Title = "Uzay Savunması", Genre = "Aksiyon / Uzay", Difficulty = "Orta", Description = "Yaklaşan uzaylı filosunu lazer atışlarıyla durdurun.", Price = 29.90m, IsPlayableInBrowser = true, PlayRoute = "/play/invaders", Rating = 4.8 },
        new Game { Id = "sudoku", Title = "Sudoku (Hızlı Mod)", Genre = "Matematik / Bulmaca", Difficulty = "Orta", Description = "9x9 ızgarada her satır, sütun ve kutuyu tamamlayın.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/sudoku", Rating = 4.9 },
        new Game { Id = "runner", Title = "Neon Koşucu (Animasyonlu)", Genre = "Animasyon / Koşu", Difficulty = "Kolay", Description = "Parallax synthwave şehirde parçacık efektli çift zıplama koşu oyunu.", Price = 19.90m, IsPlayableInBrowser = true, PlayRoute = "/play/runner", Rating = 4.9 },
        new Game { Id = "asteroids", Title = "Asteroid Avcısı (Animasyonlu)", Genre = "Animasyon / Uzay", Difficulty = "Orta", Description = "İtici alev efektli uzay gemisiyle dönen kristal asteroidleri parçalayın.", Price = 39.90m, IsPlayableInBrowser = true, PlayRoute = "/play/asteroids", Rating = 4.9 },
        new Game { Id = "bubble", Title = "Galaksi Baloncuk (Animasyonlu)", Genre = "Animasyon / Bulmaca", Difficulty = "Kolay", Description = "Parlayan enerji kürelerini birleştirip konfeti patlamaları oluşturun.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/bubble", Rating = 4.8 },
        new Game { Id = "kantir", Title = "Kantır: Dust Arena (FPS)", Genre = "Animasyon / FPS", Difficulty = "Orta", Description = "Dust esintili çöl arenasında nişangahla hedefleri vurun, Headshot komboları yapın.", Price = 79.90m, IsPlayableInBrowser = true, PlayRoute = "/play/kantir", Rating = 4.9 },
        new Game { Id = "hockey2p", Title = "Neon Hava Hokeyi (2 Kişilik)", Genre = "2 Kişilik / Spor", Difficulty = "Kolay", Description = "Aynı klavyede W/S ve Ok tuşlarıyla 2 kişilik neon hava hokeyi maçı.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/hockey2p", Rating = 4.9 },
        new Game { Id = "tank2p", Title = "Tank Düellosu (2 Kişilik)", Genre = "2 Kişilik / Aksiyon", Difficulty = "Orta", Description = "P1 (WASD+F) ve P2 (Oklar+Enter) siperlerin arasından plazma mermileriyle kapışır.", Price = 59.90m, IsPlayableInBrowser = true, PlayRoute = "/play/tank2p", Rating = 4.9 },
        new Game { Id = "snake2p", Title = "İkili Yılan Yarışı (2 Kişilik)", Genre = "2 Kişilik / Arcade", Difficulty = "Kolay", Description = "Yeşil (WASD) ve Mavi (Oklar) yılanlar aynı arenada altın elma yarışı yapar.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/snake2p", Rating = 4.8 },
        new Game { Id = "race3d", Title = "3D Neon Tünel Yarışı (Three.js)", Genre = "3D / Yarış", Difficulty = "Kolay", Description = "Gerçek Three.js 3D pistte 3 şeritli neon yarış ve elmas toplama oyunu.", Price = 89.90m, IsPlayableInBrowser = true, PlayRoute = "/play/race3d", Rating = 4.9 },
        new Game { Id = "space3d", Title = "3D Uzay Savaşçısı (Three.js)", Genre = "3D / Aksiyon", Difficulty = "Orta", Description = "Derin 3D yıldız alanında ikiz lazerlerle kristal hedefleri imha etme oyunu.", Price = 99.90m, IsPlayableInBrowser = true, PlayRoute = "/play/space3d", Rating = 4.9 },
        new Game { Id = "stack3d", Title = "3D Kule Dizme (Three.js)", Genre = "3D / Bulmaca", Difficulty = "Kolay", Description = "Kayan rengarenk 3D blokları üst üste hizalayıp kule dikin.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/stack3d", Rating = 4.9 },
        new Game { Id = "maze3d", Title = "3D Labirent Topu (Three.js)", Genre = "3D / Zeka", Difficulty = "Orta", Description = "3D labirentte parlayan enerji küresini altın portala ulaştırın.", Price = 34.90m, IsPlayableInBrowser = true, PlayRoute = "/play/maze3d", Rating = 4.8 },
        new Game { Id = "jump3d", Title = "3D Gökyüzü Zıplayıcısı (Three.js)", Genre = "3D / Refleks", Difficulty = "Kolay", Description = "Havada süzülen 3D kristal platformlardan sekerek ilerleyin.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/jump3d", Rating = 4.8 },
        new Game { Id = "brick3d", Title = "3D Blok Kırıcı (Three.js)", Genre = "3D / Arcade", Difficulty = "Orta", Description = "3D arenada enerji küresiyle renkli cam blokları parçalayın.", Price = 44.90m, IsPlayableInBrowser = true, PlayRoute = "/play/brick3d", Rating = 4.9 },
        new Game { Id = "snake3d", Title = "3D Küp Yılan (Three.js)", Genre = "3D / Klasik", Difficulty = "Kolay", Description = "3D izometrik tahtada neon küp yılanla yakut elmaları toplayın.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/snake3d", Rating = 4.9 },
        new Game { Id = "citybloxx3d", Title = "City Bloxx 3D (Three.js)", Genre = "3D / Şehir Kurma", Difficulty = "Kolay", Description = "Sallanan 3D vinçten pencereli apartman katlarını üst üste bırakarak gökdelen inşa edin.", Price = 69.90m, IsPlayableInBrowser = true, PlayRoute = "/play/citybloxx3d", Rating = 5.0 },
        new Game { Id = "dino3d", Title = "Dino 3D: Meteor Kıyameti (Three.js)", Genre = "3D / Koşu", Difficulty = "Kolay", Description = "Klasik Chrome Dino oyununun 3D sürümü: kaktüslerden zıpla, pterodaktillerden eğil.", Price = 0m, IsPlayableInBrowser = true, PlayRoute = "/play/dino3d", Rating = 5.0 },
        new Game { Id = "kafatopu3d", Title = "Kafa Topu 3D (2 Kişilik)", Genre = "3D / 2P Spor", Difficulty = "Kolay", Description = "Low-poly 3D stadyumda koca kafalı oyuncularla 2 kişilik futbol maçı.", Price = 49.90m, IsPlayableInBrowser = true, PlayRoute = "/play/kafatopu3d", Rating = 5.0 },
        new Game { Id = "catisma3d", Title = "İkili Çatışma 3D (Gun Mayhem)", Genre = "3D / 2P Aksiyon", Difficulty = "Orta", Description = "Havada süzülen 3D platformlarda geri itme mekaniğiyle 2 kişilik çatışma.", Price = 64.90m, IsPlayableInBrowser = true, PlayRoute = "/play/catisma3d", Rating = 5.0 }
    };

    private readonly List<LibraryItem> _library = new()
    {
        new LibraryItem { UserId = "default-user", GameId = "snake" },
        new LibraryItem { UserId = "default-user", GameId = "2048" },
        new LibraryItem { UserId = "default-user", GameId = "dino3d" }
    };

    private readonly List<GameScore> _scores = new()
    {
        new GameScore { UserId = "ubeydullah", GameId = "snake", Score = 180 },
        new GameScore { UserId = "ubeydullah", GameId = "2048", Score = 2048 },
        new GameScore { UserId = "furkanosman", GameId = "dino3d", Score = 1420 },
        new GameScore { UserId = "muratilhan", GameId = "kantir", Score = 960 }
    };

    private readonly List<GameReview> _reviews = new()
    {
        new GameReview { GameId = "snake", UserName = "ubeydullah", Rating = 5, Comment = "Akıcı kontroller ve anlık skor kaydı çok iyi." },
        new GameReview { GameId = "2048", UserName = "furkanosman", Rating = 5, Comment = "Klavye tepkisi harika, bağımlılık yapıyor." },
        new GameReview { GameId = "dino3d", UserName = "muratilhan", Rating = 5, Comment = "Three.js meteor efekti ve 3D kamera çok keyifli." }
    };

    private readonly List<Campaign> _campaigns = new()
    {
        new Campaign
        {
            GameId = "tetris",
            Title = "Kış Arcade İndirimi",
            DiscountPercent = 30,
            StartsAt = DateTime.UtcNow.AddDays(-1),
            EndsAt = DateTime.UtcNow.AddDays(30),
            IsActive = true
        },
        new Campaign
        {
            GameId = "race3d",
            Title = "Three.js 3D Hafta Sonu Fırsatı",
            DiscountPercent = 25,
            StartsAt = DateTime.UtcNow.AddDays(-1),
            EndsAt = DateTime.UtcNow.AddDays(14),
            IsActive = true
        },
        new Campaign
        {
            GameId = "kantir",
            Title = "FPS Arena Lansman Kampanyası",
            DiscountPercent = 20,
            StartsAt = DateTime.UtcNow.AddDays(-1),
            EndsAt = DateTime.UtcNow.AddDays(21),
            IsActive = true
        }
    };

    public Task<(IReadOnlyList<Game> Items, int TotalCount)> GetGamesPagedAsync(
        string? genre = null,
        string? search = null,
        int page = 1,
        int pageSize = 20)
    {
        lock (_sync)
        {
            IEnumerable<Game> query = _games;

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(g => g.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(g =>
                    g.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    g.Description.Contains(search, StringComparison.OrdinalIgnoreCase));

            var filtered = query.OrderByDescending(g => g.Rating).ThenBy(g => g.Title).ToList();
            var paged = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult<(IReadOnlyList<Game>, int)>((paged, filtered.Count));
        }
    }

    public Task<Game?> GetGameByIdAsync(string gameId)
    {
        lock (_sync)
        {
            return Task.FromResult(_games.FirstOrDefault(g => g.Id == gameId));
        }
    }

    public Task<IReadOnlyList<Game>> GetUserLibraryAsync(string userId)
    {
        lock (_sync)
        {
            var ownedIds = _library
                .Where(x => x.UserId == userId)
                .Select(x => x.GameId)
                .ToHashSet();

            var games = _games.Where(g => ownedIds.Contains(g.Id)).ToList();
            return Task.FromResult<IReadOnlyList<Game>>(games);
        }
    }

    public Task<bool> AddGameToLibraryAsync(string userId, string gameId)
    {
        lock (_sync)
        {
            if (_library.Any(x => x.UserId == userId && x.GameId == gameId))
                return Task.FromResult(false);

            _library.Add(new LibraryItem { UserId = userId, GameId = gameId });
            return Task.FromResult(true);
        }
    }

    public Task<bool> RemoveGameFromLibraryAsync(string userId, string gameId)
    {
        lock (_sync)
        {
            var removed = _library.RemoveAll(x => x.UserId == userId && x.GameId == gameId);
            return Task.FromResult(removed > 0);
        }
    }

    public Task<GameScore> AddScoreAsync(GameScore score)
    {
        lock (_sync)
        {
            _scores.Add(score);
            return Task.FromResult(score);
        }
    }

    public Task<IReadOnlyList<GameScore>> GetLeaderboardAsync(string gameId, int top = 10)
    {
        lock (_sync)
        {
            var list = _scores
                .Where(s => s.GameId == gameId)
                .OrderByDescending(s => s.Score)
                .Take(top)
                .ToList();

            return Task.FromResult<IReadOnlyList<GameScore>>(list);
        }
    }

    public Task<GameReview> AddReviewAsync(GameReview review)
    {
        lock (_sync)
        {
            _reviews.Add(review);
            var game = _games.FirstOrDefault(g => g.Id == review.GameId);
            if (game is not null)
            {
                var avg = _reviews.Where(r => r.GameId == review.GameId).Average(r => r.Rating);
                game.Rating = Math.Round(avg, 1);
            }
            return Task.FromResult(review);
        }
    }

    public Task<IReadOnlyList<GameReview>> GetReviewsByGameAsync(string gameId)
    {
        lock (_sync)
        {
            var list = _reviews
                .Where(r => r.GameId == gameId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
            return Task.FromResult<IReadOnlyList<GameReview>>(list);
        }
    }

    public Task<IReadOnlyList<Campaign>> GetActiveCampaignsAsync()
    {
        lock (_sync)
        {
            var now = DateTime.UtcNow;
            var active = _campaigns.Where(c => c.IsCurrentlyActive(now)).ToList();
            return Task.FromResult<IReadOnlyList<Campaign>>(active);
        }
    }

    public Task<Campaign> AddCampaignAsync(Campaign campaign)
    {
        lock (_sync)
        {
            _campaigns.Add(campaign);
            return Task.FromResult(campaign);
        }
    }
}
