CREATE DATABASE IF NOT EXISTS GuzellikSalonuDB
    CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE GuzellikSalonuDB;

CREATE TABLE IF NOT EXISTS Musteriler (
    MusteriId INT AUTO_INCREMENT PRIMARY KEY,
    AdSoyad VARCHAR(120) NOT NULL,
    Telefon VARCHAR(30) NOT NULL DEFAULT '',
    KayitTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_musteriler_adsoyad (AdSoyad),
    INDEX idx_musteriler_telefon (Telefon)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS Hizmetler (
    HizmetId INT AUTO_INCREMENT PRIMARY KEY,
    HizmetAdi VARCHAR(120) NOT NULL,
    Ucret DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    SureDakika INT NOT NULL DEFAULT 30,
    INDEX idx_hizmetler_ad (HizmetAdi)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS Randevular (
    RandevuId INT AUTO_INCREMENT PRIMARY KEY,
    MusteriId INT NOT NULL,
    HizmetId INT NOT NULL,
    RandevuTarihi DATETIME NOT NULL,
    Durum VARCHAR(20) NOT NULL DEFAULT 'Bekliyor',
    CONSTRAINT fk_randevular_musteri FOREIGN KEY (MusteriId)
        REFERENCES Musteriler(MusteriId) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_randevular_hizmet FOREIGN KEY (HizmetId)
        REFERENCES Hizmetler(HizmetId) ON UPDATE CASCADE ON DELETE RESTRICT,
    INDEX idx_randevular_musteri (MusteriId),
    INDEX idx_randevular_hizmet (HizmetId),
    INDEX idx_randevular_tarih_durum (RandevuTarihi, Durum)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Örnek müşteriler. Aynı ad varsa yeniden eklenmez.
INSERT INTO Musteriler (AdSoyad, Telefon)
SELECT ornek.AdSoyad, ornek.Telefon
FROM (
    SELECT 'Deniz Yılmaz' AS AdSoyad, '00000000001' AS Telefon
    UNION ALL SELECT 'Ece Demir', '00000000002'
    UNION ALL SELECT 'Ada Kaya', '00000000003'
) AS ornek
LEFT JOIN Musteriler AS mevcut ON mevcut.AdSoyad = ornek.AdSoyad
WHERE mevcut.MusteriId IS NULL;

-- Örnek hizmetler. Aynı ad varsa yeniden eklenmez.
INSERT INTO Hizmetler (HizmetAdi, Ucret, SureDakika)
SELECT ornek.HizmetAdi, ornek.Ucret, ornek.SureDakika
FROM (
    SELECT 'Saç kesimi' AS HizmetAdi, 450.00 AS Ucret, 45 AS SureDakika
    UNION ALL SELECT 'Fön', 250.00, 30
    UNION ALL SELECT 'Manikür', 350.00, 40
) AS ornek
LEFT JOIN Hizmetler AS mevcut ON mevcut.HizmetAdi = ornek.HizmetAdi
WHERE mevcut.HizmetId IS NULL;
