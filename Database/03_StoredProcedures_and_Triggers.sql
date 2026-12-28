-- ============================================================================
-- DOSYA: 03_StoredProcedures_and_Triggers.sql
-- PROJE: GeziRotam - Şehir İçi Gezi Rotaları ve Lokasyon Yönetim Sistemi
-- AMAÇ : Kritik iş operasyonları için Saklı Yordamlar (Stored Procedures),
--        Tetikleyiciler (Triggers) ve doğrulanabilir test senaryoları
-- ============================================================================

USE [GeziRotamDb];
GO

-- ============================================================================
-- 9.1 SAKLI YORDAMLAR (STORED PROCEDURES)
-- ============================================================================

-- 9.1.1 Saklı Yordam 1: Kullanıcının gezi rotasına güvenli şekilde durak ekleme
--       * Kullanıcının varlığını doğrular
--       * Mekanın aktif (IsActive = 1) olduğunu doğrular
--       * Aynı mekanın mükerrer eklenmesini engeller
--       * Bir sonraki StopOrder değerini atomik olarak hesaplayıp ekler
CREATE OR ALTER PROCEDURE dbo.sp_AddPlaceToUserRoute
    @UserID  INT,
    @PlaceID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID)
        BEGIN
            THROW 50001, N'Belirtilen kullanıcı bulunamadı.', 1;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Places WHERE PlaceID = @PlaceID AND IsActive = 1)
        BEGIN
            THROW 50002, N'Seçilen mekan bulunamadı veya şu anda aktif değil.', 1;
        END

        IF EXISTS (SELECT 1 FROM dbo.UserRoutes WHERE UserID = @UserID AND PlaceID = @PlaceID)
        BEGIN
            THROW 50003, N'Bu mekan zaten gezi rotanızda bulunuyor.', 1;
        END

        DECLARE @NextOrder INT;
        SELECT @NextOrder = ISNULL(MAX(StopOrder), 0) + 1
        FROM dbo.UserRoutes WITH (UPDLOCK, HOLDLOCK)
        WHERE UserID = @UserID;

        INSERT INTO dbo.UserRoutes (UserID, PlaceID, StopOrder)
        VALUES (@UserID, @PlaceID, @NextOrder);

        DECLARE @NewRouteID INT = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT
            ur.RouteID,
            ur.UserID,
            ur.PlaceID,
            ur.StopOrder,
            p.PlaceName,
            c.CityName
        FROM dbo.UserRoutes ur
        INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
        INNER JOIN dbo.Cities c ON c.CityID  = p.CityID
        WHERE ur.RouteID = @NewRouteID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- 9.1.2 Saklı Yordam 2: Kullanıcının rotasındaki bir durağı yukarı veya aşağı taşıma
--       * @Direction: 'UP' veya 'DOWN'
--       * Komşu durakla StopOrder değerini atomik olarak takas eder
CREATE OR ALTER PROCEDURE dbo.sp_MoveUserRouteStop
    @UserID    INT,
    @RouteID   INT,
    @Direction NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CurrentOrder INT;
        SELECT @CurrentOrder = ur.StopOrder
        FROM dbo.UserRoutes ur
        INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
        WHERE ur.RouteID = @RouteID
          AND ur.UserID  = @UserID
          AND p.IsActive = 1;

        IF @CurrentOrder IS NULL
        BEGIN
            THROW 50004, N'Taşınacak rota durağı bulunamadı.', 1;
        END

        DECLARE @NeighborRouteID INT = NULL;
        DECLARE @NeighborOrder   INT = NULL;

        IF UPPER(@Direction) = N'UP'
        BEGIN
            SELECT TOP 1
                @NeighborRouteID = ur.RouteID,
                @NeighborOrder   = ur.StopOrder
            FROM dbo.UserRoutes ur
            INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
            WHERE ur.UserID = @UserID
              AND p.IsActive = 1
              AND ur.StopOrder < @CurrentOrder
            ORDER BY ur.StopOrder DESC, ur.RouteID DESC;
        END
        ELSE IF UPPER(@Direction) = N'DOWN'
        BEGIN
            SELECT TOP 1
                @NeighborRouteID = ur.RouteID,
                @NeighborOrder   = ur.StopOrder
            FROM dbo.UserRoutes ur
            INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
            WHERE ur.UserID = @UserID
              AND p.IsActive = 1
              AND ur.StopOrder > @CurrentOrder
            ORDER BY ur.StopOrder ASC, ur.RouteID ASC;
        END
        ELSE
        BEGIN
            THROW 50005, N'Geçersiz yön parametresi. UP veya DOWN gönderiniz.', 1;
        END

        IF @NeighborRouteID IS NOT NULL
        BEGIN
            UPDATE dbo.UserRoutes SET StopOrder = @NeighborOrder WHERE RouteID = @RouteID;
            UPDATE dbo.UserRoutes SET StopOrder = @CurrentOrder  WHERE RouteID = @NeighborRouteID;
        END

        COMMIT TRANSACTION;

        SELECT
            ur.RouteID,
            ur.StopOrder,
            p.PlaceName,
            c.CityName
        FROM dbo.UserRoutes ur
        INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
        INNER JOIN dbo.Cities c ON c.CityID  = p.CityID
        WHERE ur.UserID = @UserID
          AND p.IsActive = 1
        ORDER BY ur.StopOrder ASC, ur.RouteID ASC;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================================
-- 9.2 TETİKLEYİCİLER (TRIGGERS)
-- ============================================================================

-- 9.2.1 Tetikleyici 1: Bir durak rotadan silindiğinde kalan durakların
--       StopOrder değerlerini otomatik 1, 2, 3... olarak yeniden sıralar
CREATE OR ALTER TRIGGER dbo.trg_UserRoutes_AfterDelete_Reorder
ON dbo.UserRoutes
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH AffectedUsers AS (
        SELECT DISTINCT UserID FROM deleted
    ),
    Renumbered AS (
        SELECT
            ur.RouteID,
            ROW_NUMBER() OVER (PARTITION BY ur.UserID ORDER BY ur.StopOrder ASC, ur.RouteID ASC) AS NewOrder
        FROM dbo.UserRoutes ur
        INNER JOIN AffectedUsers au ON au.UserID = ur.UserID
    )
    UPDATE ur
    SET ur.StopOrder = r.NewOrder
    FROM dbo.UserRoutes ur
    INNER JOIN Renumbered r ON r.RouteID = ur.RouteID
    WHERE ur.StopOrder <> r.NewOrder;
END
GO

-- 9.2.2 Tetikleyici 2: Bir mekan pasife alındığında (IsActive: 1 -> 0),
--       aktif kullanıcı rotalarından bu pasif mekanı otomatik kaldırır
--       (Silme işlemi Trigger 1'i tetikleyerek durak sıralamasını da düzeltir)
CREATE OR ALTER TRIGGER dbo.trg_Places_AfterUpdate_Deactivate
ON dbo.Places
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(IsActive)
        RETURN;

    DELETE ur
    FROM dbo.UserRoutes ur
    INNER JOIN inserted i ON i.PlaceID = ur.PlaceID
    INNER JOIN deleted  d ON d.PlaceID = i.PlaceID
    WHERE d.IsActive = 1
      AND i.IsActive = 0;
END
GO

-- ============================================================================
-- 9.1.3 & 9.2.3 TEST SENARYOLARI (SSMS'te adım adım çalıştırılabilir)
-- ============================================================================
/*
-- TEST 1 (Stored Procedure - sp_AddPlaceToUserRoute):
DECLARE @UserID INT = (SELECT TOP 1 UserID FROM dbo.Users WHERE Email = N'gezgin@gezirotam.com');
DECLARE @PlaceID INT = (SELECT TOP 1 PlaceID FROM dbo.Places WHERE PlaceName = N'Emirgan Korusu');

-- Yeni durak ekleme (otomatik sıradaki StopOrder ile)
EXEC dbo.sp_AddPlaceToUserRoute @UserID = @UserID, @PlaceID = @PlaceID;

-- Güncel rotayı kontrol et
SELECT ur.RouteID, ur.StopOrder, p.PlaceName
FROM dbo.UserRoutes ur
INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
WHERE ur.UserID = @UserID
ORDER BY ur.StopOrder;

-- TEST 2 (Trigger - trg_UserRoutes_AfterDelete_Reorder):
-- 2. sıradaki durağı sil -> 3. ve 4. durakların otomatik 2 ve 3 olduğunu doğrula
DELETE FROM dbo.UserRoutes WHERE UserID = @UserID AND StopOrder = 2;

SELECT ur.RouteID, ur.StopOrder, p.PlaceName
FROM dbo.UserRoutes ur
INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
WHERE ur.UserID = @UserID
ORDER BY ur.StopOrder;

-- TEST 3 (Trigger - trg_Places_AfterUpdate_Deactivate):
-- Emirgan Korusu'nu pasife al -> UserRoutes'tan otomatik silindiğini gör, sonra tekrar aktif et
UPDATE dbo.Places SET IsActive = 0 WHERE PlaceID = @PlaceID;

SELECT ur.RouteID, ur.StopOrder, p.PlaceName
FROM dbo.UserRoutes ur
INNER JOIN dbo.Places p ON p.PlaceID = ur.PlaceID
WHERE ur.UserID = @UserID
ORDER BY ur.StopOrder;

-- Mekanı tekrar aktif hale getir
UPDATE dbo.Places SET IsActive = 1 WHERE PlaceID = @PlaceID;
*/
