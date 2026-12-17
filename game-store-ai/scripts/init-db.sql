-- GameStore AI PostgreSQL 16 Veritabanı Şeması, İndeksler ve Başlangıç Verileri
CREATE DATABASE sonardb;
GRANT ALL PRIVILEGES ON DATABASE gamestoredb TO postgres;
GRANT ALL PRIVILEGES ON DATABASE sonardb TO postgres;

\connect gamestoredb;

CREATE EXTENSION IF NOT EXISTS "pgcrypto";

CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    email VARCHAR(120) NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'USER' CHECK (role IN ('USER', 'ADMIN')),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS games (
    id VARCHAR(40) PRIMARY KEY,
    title VARCHAR(100) NOT NULL,
    genre VARCHAR(60) NOT NULL,
    difficulty VARCHAR(20) NOT NULL DEFAULT 'Kolay',
    description TEXT NOT NULL,
    price NUMERIC(10, 2) NOT NULL DEFAULT 0.00 CHECK (price >= 0),
    rating NUMERIC(3, 1) NOT NULL DEFAULT 4.8 CHECK (rating BETWEEN 0 AND 5),
    is_playable_in_browser BOOLEAN NOT NULL DEFAULT TRUE,
    play_route VARCHAR(80) NOT NULL DEFAULT '/play/snake'
);

CREATE TABLE IF NOT EXISTS library_items (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    game_id VARCHAR(40) NOT NULL REFERENCES games(id) ON DELETE CASCADE,
    added_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (user_id, game_id)
);

CREATE TABLE IF NOT EXISTS game_scores (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    game_id VARCHAR(40) NOT NULL REFERENCES games(id) ON DELETE CASCADE,
    score INT NOT NULL CHECK (score >= 0),
    played_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS game_reviews (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id INT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    game_id VARCHAR(40) NOT NULL REFERENCES games(id) ON DELETE CASCADE,
    rating INT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS campaigns (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    game_id VARCHAR(40) NOT NULL REFERENCES games(id) ON DELETE CASCADE,
    title VARCHAR(120) NOT NULL,
    discount_percent INT NOT NULL CHECK (discount_percent BETWEEN 1 AND 90),
    starts_at TIMESTAMPTZ NOT NULL,
    ends_at TIMESTAMPTZ NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    CHECK (ends_at > starts_at)
);

-- Performans İndeksleri
CREATE INDEX IF NOT EXISTS idx_scores_game_score ON game_scores (game_id, score DESC);
CREATE INDEX IF NOT EXISTS idx_reviews_game_created ON game_reviews (game_id, created_at DESC);
CREATE INDEX IF NOT EXISTS idx_campaigns_active_window ON campaigns (game_id, is_active, starts_at, ends_at);

-- Seed Oyunlar
INSERT INTO games (id, title, genre, difficulty, description, price, rating, is_playable_in_browser, play_route) VALUES
('snake', 'Neon Yılan (Snake)', 'Arcade / Refleks', 'Kolay', 'HTML5 Canvas üzerinde klasik yılan mekaniği ve liderlik tablosu.', 0.00, 4.8, TRUE, '/play/snake'),
('2048', '2048 Strateji Küpleri', 'Bulmaca / Matematik', 'Kolay', '2''nin kuvvetlerini birleştirerek 2048 karosuna ulaşın.', 0.00, 4.9, TRUE, '/play/2048'),
('memory', 'Hafıza Kartları', 'Zeka / Eşleştirme', 'Kolay', '8 çift sembolü en az hamlede eşleştirin.', 0.00, 4.7, TRUE, '/play/memory'),
('flappy', 'Flappy Neon', 'Refleks / Sonsuz', 'Kolay', 'Kristal sütunların arasından geçerek en yüksek skoru yapın.', 0.00, 4.6, TRUE, '/play/flappy'),
('pong', 'Pong AI', 'Spor / Klasik', 'Kolay', 'Yapay zeka rakibine karşı 5 sayı alan kazanır.', 0.00, 4.5, TRUE, '/play/pong'),
('minesweeper', 'Mayın Tarlası', 'Strateji / Mantık', 'Orta', '8x8 alanda 10 mayına basmadan tüm güvenli hücreleri açın.', 0.00, 4.8, TRUE, '/play/minesweeper'),
('breakout', 'Tuğla Kırma (Breakout)', 'Arcade / Fizik', 'Orta', 'Raketle topu yönlendirip tüm blokları parçalayın.', 0.00, 4.7, TRUE, '/play/breakout'),
('tetris', 'Blok Matrisi (Tetris)', 'Arcade / P0013', 'Orta', 'Tetromino döndürme ve satır temizleme oyunu.', 49.90, 4.9, TRUE, '/play/tetris'),
('invaders', 'Uzay Savunması', 'Aksiyon / Uzay', 'Orta', 'Yaklaşan uzaylı filosunu lazer atışlarıyla durdurun.', 29.90, 4.8, TRUE, '/play/invaders'),
('sudoku', 'Sudoku (Hızlı Mod)', 'Matematik / Bulmaca', 'Orta', '9x9 ızgarada her satır, sütun ve kutuyu tamamlayın.', 0.00, 4.9, TRUE, '/play/sudoku'),
('runner', 'Neon Koşucu (Animasyonlu)', 'Animasyon / Koşu', 'Kolay', 'Parallax synthwave şehirde parçacık efektli çift zıplama koşu oyunu.', 19.90, 4.9, TRUE, '/play/runner'),
('asteroids', 'Asteroid Avcısı (Animasyonlu)', 'Animasyon / Uzay', 'Orta', 'İtici alev efektli uzay gemisiyle dönen kristal asteroidleri parçalayın.', 39.90, 4.9, TRUE, '/play/asteroids'),
('bubble', 'Galaksi Baloncuk (Animasyonlu)', 'Animasyon / Bulmaca', 'Kolay', 'Parlayan enerji kürelerini birleştirip konfeti patlamaları oluşturun.', 0.00, 4.8, TRUE, '/play/bubble'),
('kantir', 'Kantır: Dust Arena (FPS)', 'Animasyon / FPS', 'Orta', 'Dust esintili çöl arenasında nişangahla hedefleri vurun, Headshot komboları yapın.', 79.90, 4.9, TRUE, '/play/kantir'),
('hockey2p', 'Neon Hava Hokeyi (2 Kişilik)', '2 Kişilik / Spor', 'Kolay', 'Aynı klavyede W/S ve Ok tuşlarıyla 2 kişilik neon hava hokeyi maçı.', 0.00, 4.9, TRUE, '/play/hockey2p'),
('tank2p', 'Tank Düellosu (2 Kişilik)', '2 Kişilik / Aksiyon', 'Orta', 'P1 (WASD+F) ve P2 (Oklar+Enter) siperlerin arasından plazma mermileriyle kapışır.', 59.90, 4.9, TRUE, '/play/tank2p'),
('snake2p', 'İkili Yılan Yarışı (2 Kişilik)', '2 Kişilik / Arcade', 'Kolay', 'Yeşil (WASD) ve Mavi (Oklar) yılanlar aynı arenada altın elma yarışı yapar.', 0.00, 4.8, TRUE, '/play/snake2p'),
('race3d', '3D Neon Tünel Yarışı (Three.js)', '3D / Yarış', 'Kolay', 'Gerçek Three.js 3D pistte 3 şeritli neon yarış ve elmas toplama oyunu.', 89.90, 4.9, TRUE, '/play/race3d'),
('space3d', '3D Uzay Savaşçısı (Three.js)', '3D / Aksiyon', 'Orta', 'Derin 3D yıldız alanında ikiz lazerlerle kristal hedefleri imha etme oyunu.', 99.90, 4.9, TRUE, '/play/space3d'),
('stack3d', '3D Kule Dizme (Three.js)', '3D / Bulmaca', 'Kolay', 'Kayan rengarenk 3D blokları üst üste hizalayıp kule dikin.', 0.00, 4.9, TRUE, '/play/stack3d'),
('maze3d', '3D Labirent Topu (Three.js)', '3D / Zeka', 'Orta', '3D labirentte parlayan enerji küresini altın portala ulaştırın.', 34.90, 4.8, TRUE, '/play/maze3d'),
('jump3d', '3D Gökyüzü Zıplayıcısı (Three.js)', '3D / Refleks', 'Kolay', 'Havada süzülen 3D kristal platformlardan sekerek ilerleyin.', 0.00, 4.8, TRUE, '/play/jump3d'),
('brick3d', '3D Blok Kırıcı (Three.js)', '3D / Arcade', 'Orta', '3D arenada enerji küresiyle renkli cam blokları parçalayın.', 44.90, 4.9, TRUE, '/play/brick3d'),
('snake3d', '3D Küp Yılan (Three.js)', '3D / Klasik', 'Kolay', '3D izometrik tahtada neon küp yılanla yakut elmaları toplayın.', 0.00, 4.9, TRUE, '/play/snake3d'),
('citybloxx3d', 'City Bloxx 3D (Three.js)', '3D / Şehir Kurma', 'Kolay', 'Sallanan 3D vinçten pencereli apartman katlarını üst üste bırakarak gökdelen inşa edin.', 69.90, 5.0, TRUE, '/play/citybloxx3d'),
('dino3d', 'Dino 3D: Meteor Kıyameti (Three.js)', '3D / Koşu', 'Kolay', 'Klasik Chrome Dino oyununun 3D sürümü: kaktüslerden zıpla, pterodaktillerden eğil.', 0.00, 5.0, TRUE, '/play/dino3d'),
('kafatopu3d', 'Kafa Topu 3D (2 Kişilik)', '3D / 2P Spor', 'Kolay', 'Low-poly 3D stadyumda koca kafalı oyuncularla 2 kişilik futbol maçı.', 49.90, 5.0, TRUE, '/play/kafatopu3d'),
('catisma3d', 'İkili Çatışma 3D (Gun Mayhem)', '3D / 2P Aksiyon', 'Orta', 'Havada süzülen 3D platformlarda geri itme mekaniğiyle 2 kişilik çatışma.', 64.90, 5.0, TRUE, '/play/catisma3d')
ON CONFLICT (id) DO NOTHING;

-- Örnek Kampanyalar (P0006 Kampanya Yönetimi)
INSERT INTO campaigns (game_id, title, discount_percent, starts_at, ends_at, is_active) VALUES
('tetris', 'Kış Arcade İndirimi', 30, NOW() - INTERVAL '1 day', NOW() + INTERVAL '30 days', TRUE),
('race3d', 'Three.js 3D Hafta Sonu Fırsatı', 25, NOW() - INTERVAL '1 day', NOW() + INTERVAL '14 days', TRUE),
('kantir', 'FPS Arena Lansman Kampanyası', 20, NOW() - INTERVAL '1 day', NOW() + INTERVAL '21 days', TRUE)
ON CONFLICT DO NOTHING;
