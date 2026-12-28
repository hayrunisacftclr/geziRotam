-- ============================================================================
-- DOSYA: 02_Queries_and_Operations.sql
-- PROJE: GeziRotam - Şehir İçi Gezi Rotaları ve Lokasyon Yönetim Sistemi
-- AMAÇ : Proje gereksinimlerini gerçekleştiren temel CRUD, JOIN, GROUP BY ve
--        filtreleme SQL sorguları
-- ============================================================================

USE [GeziRotamDb];
GO

-- 1. Şehir Özeti: Her şehirdeki aktif turistik mekan, restoran ve yöresel yemek sayıları
SELECT
    c.CityID,
    c.CityName,
    COUNT(DISTINCT CASE WHEN p.IsActive = 1 AND p.Category <> N'Restoran' THEN p.PlaceID END) AS TuristikMekanSayisi,
    COUNT(DISTINCT CASE WHEN p.IsActive = 1 AND p.Category =  N'Restoran' THEN p.PlaceID END) AS RestoranSayisi,
    COUNT(DISTINCT f.FoodID) AS YoreselYemekSayisi
FROM dbo.Cities c
LEFT JOIN dbo.Places p ON p.CityID = c.CityID
LEFT JOIN dbo.Foods  f ON f.CityID = c.CityID
GROUP BY c.CityID, c.CityName
ORDER BY c.CityID;
GO

-- 2. Belirli bir şehrin (İstanbul) aktif turistik mekanlarını kategoriye göre filtreleme
SELECT
    p.PlaceID,
    c.CityName,
    p.PlaceName,
    p.Category,
    CASE WHEN p.EntranceFee = 0 THEN N'Ücretsiz' ELSE CONCAT(FORMAT(p.EntranceFee, 'N0'), N' TL') END AS GirisUcreti,
    p.Address
FROM dbo.Places p
INNER JOIN dbo.Cities c ON c.CityID = p.CityID
WHERE c.CityName = N'İstanbul'
  AND p.IsActive = 1
  AND p.Category <> N'Restoran'
ORDER BY p.EntranceFee ASC, p.PlaceName ASC;
GO

-- 3. Şehir bazlı meşhur restoranları listeleme (Category = 'Restoran')
SELECT
    c.CityName,
    p.PlaceName AS RestoranAdi,
    p.Address
FROM dbo.Places p
INNER JOIN dbo.Cities c ON c.CityID = p.CityID
WHERE p.IsActive = 1
  AND p.Category = N'Restoran'
ORDER BY c.CityID, p.PlaceName;
GO

-- 4. Şehir bazlı yöresel lezzetleri listeleme
SELECT
    c.CityName,
    f.FoodName,
    f.Description
FROM dbo.Foods f
INNER JOIN dbo.Cities c ON c.CityID = f.CityID
ORDER BY c.CityID, f.FoodID;
GO

-- 5. Kullanıcının (gezgin@gezirotam.com) kişisel gezi rotasını durak sırasına göre getirme
SELECT
    u.FullName,
    ur.StopOrder AS DurakNo,
    c.CityName,
    p.PlaceName,
    p.Category,
    p.EntranceFee
FROM dbo.UserRoutes ur
INNER JOIN dbo.Users  u ON u.UserID  = ur.UserID
INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
INNER JOIN dbo.Cities c ON c.CityID  = p.CityID
WHERE u.Email = N'gezgin@gezirotam.com'
  AND p.IsActive = 1
ORDER BY ur.StopOrder ASC;
GO

-- 6. Kullanıcının gezi rotasındaki toplam durak sayısı ve tahmini giriş ücreti özeti
SELECT
    u.FullName,
    u.Email,
    COUNT(ur.RouteID) AS ToplamDurak,
    ISNULL(SUM(p.EntranceFee), 0) AS TahminiToplamGirisUcreti
FROM dbo.Users u
LEFT JOIN dbo.UserRoutes ur ON ur.UserID = u.UserID
LEFT JOIN dbo.Places     p  ON p.PlaceID = ur.PlaceID AND p.IsActive = 1
GROUP BY u.UserID, u.FullName, u.Email;
GO

-- 7. Şehir ve mekan arama sorgusu (Ana sayfa arama çubuğu senaryosu)
DECLARE @Arama NVARCHAR(100) = N'Harput';

SELECT
    c.CityName,
    p.PlaceName,
    p.Category,
    p.EntranceFee
FROM dbo.Places p
INNER JOIN dbo.Cities c ON c.CityID = p.CityID
WHERE p.IsActive = 1
  AND (
      p.PlaceName   LIKE N'%' + @Arama + N'%'
      OR p.Category LIKE N'%' + @Arama + N'%'
      OR c.CityName LIKE N'%' + @Arama + N'%'
  )
ORDER BY c.CityID, p.PlaceName;
GO

-- 8. En çok kullanıcı rotasına eklenen popüler mekanlar analizi
SELECT
    c.CityName,
    p.PlaceName,
    p.Category,
    COUNT(ur.RouteID) AS RotayaEklenmeSayisi
FROM dbo.Places p
INNER JOIN dbo.Cities c ON c.CityID = p.CityID
LEFT JOIN dbo.UserRoutes ur ON ur.PlaceID = p.PlaceID
WHERE p.IsActive = 1
GROUP BY c.CityName, p.PlaceName, p.Category
HAVING COUNT(ur.RouteID) > 0
ORDER BY RotayaEklenmeSayisi DESC, p.PlaceName ASC;
GO

-- 9. FR-05: Kullanıcı Kayıt (INSERT) ve E-posta/Şifre ile Giriş Doğrulama (SELECT)
INSERT INTO dbo.Users (FullName, Email, Password, Role)
VALUES (N'Yeni Gezgin', N'yeni.gezgin@gezirotam.com', N'123456', N'User');

SELECT UserID, FullName, Email, Role
FROM dbo.Users
WHERE Email = N'gezgin@gezirotam.com'
  AND Password = N'123456';
GO

-- 10. FR-09: Admin Yeni Mekan Ekleme (INSERT) ve Mekan Bilgisi Güncelleme (UPDATE)
INSERT INTO dbo.Places (CityID, PlaceName, Category, Description, Address, EntranceFee, ImageUrl, IsActive)
VALUES (
    1,
    N'Dolmabahçe Sarayı',
    N'Müze',
    N'Boğaz kıyısında Osmanlı İmparatorluğu''nun son dönem yönetim merkezi olan tarihi saray.',
    N'Vişnezade, Dolmabahçe Cd., 34357 Beşiktaş/İstanbul',
    850.00,
    N'/görseller/dolmabahce-sarayi.jpg',
    1
);

UPDATE dbo.Places
SET EntranceFee = 700.00,
    Description = N'14. yüzyıldan kalma kule; yenilenen seyir terasıyla Haliç ve Boğaz manzarası sunar.'
WHERE PlaceID = 1;
GO

-- 11. FR-10: Admin Mekan Pasife Alma (Soft Delete - IsActive = 0) ve Tekrar Aktif Etme
UPDATE dbo.Places
SET IsActive = 0
WHERE PlaceID = 4;

UPDATE dbo.Places
SET IsActive = 1
WHERE PlaceID = 4;
GO

-- 12. FR-11: Admin Yöresel Yemek Ekleme (INSERT), Güncelleme (UPDATE) ve Silme (DELETE)
INSERT INTO dbo.Foods (CityID, FoodName, Description, ImageUrl)
VALUES (6, N'Gömme', N'Kıymalı iç harç ve el açması yufkalarla taş fırında pişirilen yöresel Elazığ böreği.', N'/görseller/gomme.jpg');

UPDATE dbo.Foods
SET Description = N'El açması yufkalar ve kavrulmuş kıymalı harçla hazırlanan geleneksel Elazığ yemeği.'
WHERE FoodName = N'Gömme';

DELETE FROM dbo.Foods
WHERE FoodName = N'Gömme';
GO
