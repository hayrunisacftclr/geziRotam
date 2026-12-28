-- ============================================================================
-- DOSYA: 04_Transactions_Commit_Rollback.sql
-- PROJE: GeziRotam - Şehir İçi Gezi Rotaları ve Lokasyon Yönetim Sistemi
-- AMAÇ : Çok adımlı atomik işlem için Transaction Yönetimi (TRY...CATCH,
--        COMMIT ve ROLLBACK) - Başarılı Senaryo ve Hata Senaryosu Testleri
-- ============================================================================
-- İŞ SENARYOSU:
-- Sisteme yeni bir şehir eklendiğinde, o şehrin ilk turistik mekanı ve ilk
-- meşhur yöresel yemeğinin de aynı atomik işlem içinde eklenmesi gerekir.
-- Adımlardan herhangi birinde kısıtlama (CHECK/FK/UNIQUE) hatası oluşursa
-- şehir dahil tüm eklemeler ROLLBACK edilerek yarım kalmış veri engellenir.
-- ============================================================================

USE [GeziRotamDb];
GO

-- ============================================================================
-- 10.3 BAŞARILI SENARYO TESTİ (COMMIT)
-- ============================================================================
PRINT N'=== 10.3 BAŞARILI TRANSACTION TESTİ (COMMIT) ===';

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Adım: Yeni şehir ekle
    INSERT INTO dbo.Cities (CityName, Description, ImageUrl)
    VALUES (
        N'Antalya (Transaction Test)',
        N'Akdeniz kıyısında antik kentleri, koyları ve şelaleleriyle ünlü turizm şehri.',
        N'/görseller/antalya.jpg'
    );

    DECLARE @NewCityID INT = SCOPE_IDENTITY();

    -- 2. Adım: Aynı şehrin ilk turistik mekanını ekle (geçerli değerler)
    INSERT INTO dbo.Places (CityID, PlaceName, Category, Description, Address, EntranceFee, ImageUrl, IsActive)
    VALUES (
        @NewCityID,
        N'Kaleiçi',
        N'Tarihi',
        N'Osmanlı ve Roma dönemi surları içinde dar sokakları ve yat limanıyla tarihi merkez.',
        N'Selçuk Mahallesi, 07100 Muratpaşa/Antalya',
        0.00,
        N'/görseller/kaleici.jpg',
        1
    );

    -- 3. Adım: Aynı şehrin ilk yöresel yemeğini ekle
    INSERT INTO dbo.Foods (CityID, FoodName, Description, ImageUrl)
    VALUES (
        @NewCityID,
        N'Antalya Piyazı',
        N'Tahinli özel sosu, haşlanmış fasulye ve yumurta ile hazırlanan coğrafi işaretli lezzet.',
        N'/görseller/antalya-piyazi.jpg'
    );

    COMMIT TRANSACTION;
    PRINT N'BAŞARILI: Şehir, mekan ve yemek kayıtları tek transaction içinde COMMIT edildi.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'HATA: ' + ERROR_MESSAGE();
END CATCH;

-- COMMIT sonrası doğrulama (3 tabloda da kayıtların oluştuğu görülür)
SELECT c.CityID, c.CityName, p.PlaceName, p.EntranceFee, f.FoodName
FROM dbo.Cities c
INNER JOIN dbo.Places p ON p.CityID = c.CityID
INNER JOIN dbo.Foods  f ON f.CityID = c.CityID
WHERE c.CityName = N'Antalya (Transaction Test)';

-- Demo verilerini temiz tutmak için test kaydını sil (isteğe bağlı: ekran görüntüsünden sonra çalıştırın)
DELETE FROM dbo.Places WHERE CityID IN (SELECT CityID FROM dbo.Cities WHERE CityName = N'Antalya (Transaction Test)');
DELETE FROM dbo.Cities WHERE CityName = N'Antalya (Transaction Test)';
GO

-- ============================================================================
-- 10.4 HATA SENARYOSU VE ROLLBACK TESTİ
-- ============================================================================
PRINT N'=== 10.4 HATA SENARYOSU VE ROLLBACK TESTİ ===';

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Adım: Yeni şehir başarıyla eklenir
    INSERT INTO dbo.Cities (CityName, Description, ImageUrl)
    VALUES (
        N'Bursa (Rollback Test)',
        N'Bu kayıt 2. adımdaki hata nedeniyle ROLLBACK ile geri alınacaktır.',
        N'/görseller/bursa.jpg'
    );

    DECLARE @RollbackCityID INT = SCOPE_IDENTITY();

    -- 2. Adım: Kasıtlı olarak negatif giriş ücreti (-150 TL) gönderilir
    --          CK_Places_EntranceFee (EntranceFee >= 0) kısıtlaması ihlal edilir!
    INSERT INTO dbo.Places (CityID, PlaceName, Category, Description, Address, EntranceFee, ImageUrl, IsActive)
    VALUES (
        @RollbackCityID,
        N'Ulu Camii',
        N'Tarihi',
        N'Negatif giriş ücreti ile CHECK kısıtlaması hatası testi.',
        N'Nalbantoğlu, Atatürk Cd., 16010 Osmangazi/Bursa',
        -150.00,
        N'/görseller/ulu-camii.jpg',
        1
    );

    -- 3. Adım: Hata oluştuğu için buraya hiç ulaşılmaz
    INSERT INTO dbo.Foods (CityID, FoodName, Description, ImageUrl)
    VALUES (
        @RollbackCityID,
        N'İskender Kebabı',
        N'Tereyağlı ve domates soslu klasik Bursa lezzeti.',
        N'/görseller/iskender-kebabi.jpg'
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'ROLLBACK GERÇEKLEŞTİ! Yakalanan Hata Kodu: ' + CAST(ERROR_NUMBER() AS NVARCHAR(20));
    PRINT N'Hata Mesajı: ' + ERROR_MESSAGE();
END CATCH;

-- ROLLBACK sonrası doğrulama: 1. adımda eklenen şehir dahil HİÇBİR kayıt kalmamıştır (0 satır dönmeli!)
SELECT COUNT(*) AS RollbackSonrasiSehirSayisi
FROM dbo.Cities
WHERE CityName = N'Bursa (Rollback Test)';

SELECT COUNT(*) AS RollbackSonrasiMekanSayisi
FROM dbo.Places
WHERE PlaceName = N'Ulu Camii';
GO
