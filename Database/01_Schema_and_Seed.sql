-- ============================================================================
-- DOSYA: 01_Schema_and_Seed.sql
-- PROJE: GeziRotam - Şehir İçi Gezi Rotaları ve Lokasyon Yönetim Sistemi
-- AMAÇ : 3NF / BCNF uyumlu 5 tabloluk SQL Server şeması, PK/FK/UNIQUE/CHECK
--        kısıtlamaları ve başlangıç verileri (Seed Data)
-- ============================================================================

IF DB_ID(N'GeziRotamDb') IS NULL
BEGIN
    CREATE DATABASE [GeziRotamDb];
END
GO

USE [GeziRotamDb];
GO

-- 1. Cities Tablosu
IF OBJECT_ID(N'dbo.Cities', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cities (
        CityID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cities PRIMARY KEY,
        CityName    NVARCHAR(100)     NOT NULL CONSTRAINT UQ_Cities_CityName UNIQUE,
        Description NVARCHAR(1000)    NOT NULL,
        ImageUrl    NVARCHAR(255)     NOT NULL
    );
END
GO

-- 2. Places Tablosu
IF OBJECT_ID(N'dbo.Places', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Places (
        PlaceID     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Places PRIMARY KEY,
        CityID      INT               NOT NULL,
        PlaceName   NVARCHAR(150)     NOT NULL,
        Category    NVARCHAR(50)      NOT NULL,
        Description NVARCHAR(1000)    NOT NULL,
        Address     NVARCHAR(300)     NOT NULL,
        EntranceFee DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Places_EntranceFee DEFAULT (0),
        ImageUrl    NVARCHAR(255)     NOT NULL,
        IsActive    BIT               NOT NULL CONSTRAINT DF_Places_IsActive DEFAULT (1),
        CONSTRAINT FK_Places_Cities      FOREIGN KEY (CityID) REFERENCES dbo.Cities(CityID),
        CONSTRAINT CK_Places_EntranceFee CHECK (EntranceFee >= 0),
        CONSTRAINT CK_Places_Category    CHECK (Category IN (N'Tarihi', N'Müze', N'Doğa', N'Restoran'))
    );
END
GO

-- 3. Foods Tablosu
IF OBJECT_ID(N'dbo.Foods', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Foods (
        FoodID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Foods PRIMARY KEY,
        CityID      INT               NOT NULL,
        FoodName    NVARCHAR(150)     NOT NULL,
        Description NVARCHAR(1000)    NOT NULL,
        ImageUrl    NVARCHAR(255)     NOT NULL,
        CONSTRAINT FK_Foods_Cities FOREIGN KEY (CityID) REFERENCES dbo.Cities(CityID) ON DELETE CASCADE
    );
END
GO

-- 4. Users Tablosu
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        FullName NVARCHAR(120)     NOT NULL,
        Email    NVARCHAR(150)     NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
        Password NVARCHAR(200)     NOT NULL,
        Role     NVARCHAR(20)      NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'User'),
        CONSTRAINT CK_Users_Role CHECK (Role IN (N'User', N'Admin'))
    );
END
GO

-- 5. UserRoutes Tablosu (Kullanıcı - Mekan Many-to-Many Ara Tablo)
IF OBJECT_ID(N'dbo.UserRoutes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserRoutes (
        RouteID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserRoutes PRIMARY KEY,
        UserID    INT               NOT NULL,
        PlaceID   INT               NOT NULL,
        StopOrder INT               NOT NULL,
        CONSTRAINT UQ_UserRoutes_User_Place UNIQUE (UserID, PlaceID),
        CONSTRAINT FK_UserRoutes_Users      FOREIGN KEY (UserID)  REFERENCES dbo.Users(UserID)   ON DELETE CASCADE,
        CONSTRAINT FK_UserRoutes_Places     FOREIGN KEY (PlaceID) REFERENCES dbo.Places(PlaceID) ON DELETE CASCADE,
        CONSTRAINT CK_UserRoutes_StopOrder  CHECK (StopOrder >= 1)
    );
END
GO

-- Mevcut veritabanında CHECK kısıtlamaları yoksa ekle
IF OBJECT_ID(N'dbo.CK_Places_EntranceFee', N'C') IS NULL
    ALTER TABLE dbo.Places ADD CONSTRAINT CK_Places_EntranceFee CHECK (EntranceFee >= 0);
IF OBJECT_ID(N'dbo.CK_Places_Category', N'C') IS NULL
    ALTER TABLE dbo.Places ADD CONSTRAINT CK_Places_Category CHECK (Category IN (N'Tarihi', N'Müze', N'Doğa', N'Restoran'));
IF OBJECT_ID(N'dbo.CK_Users_Role', N'C') IS NULL
    ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN (N'User', N'Admin'));
IF OBJECT_ID(N'dbo.CK_UserRoutes_StopOrder', N'C') IS NULL
    ALTER TABLE dbo.UserRoutes ADD CONSTRAINT CK_UserRoutes_StopOrder CHECK (StopOrder >= 1);
GO

-- ============================================================================
-- Başlangıç Verileri (Seed Data)
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Cities)
BEGIN
    INSERT INTO dbo.Cities (CityName, Description, ImageUrl) VALUES
    (N'İstanbul',  N'İki kıtayı birleştiren tarihi yarımadası, Boğaz manzarası ve canlı sokak kültürüyle keşfedilmeyi bekleyen eşsiz metropol.', N'/görseller/istanbul.jpg'),
    (N'Ankara',    N'Cumhuriyet tarihinin kalbi, köklü Anadolu medeniyetleri müzeleri ve sakin göl kıyılarıyla başkent deneyimi.', N'/görseller/ankara.jpg'),
    (N'İzmir',     N'Ege''nin ferah sahil şeridi, antik kentleri, güler yüzlü sokakları ve özgün mutfağıyla dingin bir kıyı şehri.', N'/görseller/izmir.jpg'),
    (N'Adana',     N'Seyhan Nehri üzerindeki kadim köprüsü, Torosların kanyonları ve ünü sınırları aşan zengin mutfağıyla Çukurova''nın merkezi.', N'/görseller/adana.jpg'),
    (N'Şanlıurfa', N'İnsanlık tarihinin en eski inanç merkezleri, taş konakları, Balıklıgöl''ü ve sıcak misafirperverliğiyle Mezopotamya''nın kalbi.', N'/görseller/sanliurfa.jpg'),
    (N'Elazığ',    N'Binlerce yıllık Harput mirası, berrak Hazar Gölü kıyıları ve köklü Harput mutfağıyla Doğu Anadolu''nun incisi.', N'/görseller/elazig.jpg');
END
GO

DECLARE @SeedPlaces TABLE (
    CityName    NVARCHAR(100),
    PlaceName   NVARCHAR(150),
    Category    NVARCHAR(50),
    Description NVARCHAR(1000),
    Address     NVARCHAR(300),
    EntranceFee DECIMAL(10,2),
    ImageUrl    NVARCHAR(255)
);

INSERT INTO @SeedPlaces (CityName, PlaceName, Category, Description, Address, EntranceFee, ImageUrl) VALUES
-- İstanbul (5 Turistik Mekan + 3 Restoran)
(N'İstanbul', N'Galata Kulesi', N'Tarihi', N'14. yüzyılda Cenevizliler tarafından inşa edilen kule, Haliç ve Boğaz''ı kapsayan 360 derecelik İstanbul manzarası sunar.', N'Bereketzade, Galata Kulesi, 34421 Beyoğlu/İstanbul', 650.00, N'/görseller/galata-kulesi.jpg'),
(N'İstanbul', N'Topkapı Sarayı Müzesi', N'Müze', N'Osmanlı İmparatorluğu''na dört yüz yıl boyunca yönetim merkezi ve padişah ikametgahı olan tarihi saray kompleksi.', N'Cankurtaran, 34122 Fatih/İstanbul', 750.00, N'/görseller/topkapi-sarayi.jpg'),
(N'İstanbul', N'Yerebatan Sarnıcı', N'Tarihi', N'Bizans döneminden günümüze ulaşan yüzlerce mermer sütunlu görkemli yeraltı su sarnıcı ve Medusa başları.', N'Alemdar, Yerebatan Cd. 1/3, 34110 Fatih/İstanbul', 450.00, N'/görseller/yerebatan-sarnici.jpg'),
(N'İstanbul', N'Emirgan Korusu', N'Doğa', N'Boğaz sırtlarında tarihi köşkleri, göletleri ve bahar aylarında açan laleleriyle nefes aldıran geniş şehir korusu.', N'Reşitpaşa, Emirgan Sk., 34467 Sarıyer/İstanbul', 0.00, N'/görseller/emirgan-korusu.jpg'),
(N'İstanbul', N'Kız Kulesi', N'Tarihi', N'İstanbul Boğazı''nın güney girişinde küçük bir adacık üzerinde yükselen, efsaneleri ve gün batımı manzarasıyla ünlü tarihi kule.', N'Salacak, Üsküdar Salacak Mevkii, 34668 Üsküdar/İstanbul', 350.00, N'/görseller/kiz-kulesi.jpg'),
(N'İstanbul', N'Tarihi Sultanahmet Köftecisi', N'Restoran', N'1920 yılından bu yana değişmeyen tarifiyle Sultanahmet gezilerinin klasik ızgara köfte ve piyaz durağı.', N'Alemdar, Divan Yolu Cd. No:12, 34110 Fatih/İstanbul', 0.00, N'/görseller/sultanahmet-koftecisi.jpg'),
(N'İstanbul', N'Çiya Sofrası', N'Restoran', N'Anadolu ve Mezopotamya mutfağının unutulmaya yüz tutmuş yöresel tariflerini günlük menüsüyle sunan Kadıköy klasiği.', N'Caferağa, Güneşli Bahçe Sk. No:43, 34710 Kadıköy/İstanbul', 0.00, N'/görseller/ciya-sofrasi.jpg'),
(N'İstanbul', N'Pandeli Restoran', N'Restoran', N'Mısır Çarşısı girişinde turkuaz çinili tarihi salonunda 1901''den beri geleneksel Osmanlı ve Türk mutfağı sunan restoran.', N'Rüstem Paşa, Balık Pazarı Kapısı Sokağı 1/2, 34116 Fatih/İstanbul', 0.00, N'/görseller/pandeli-restoran.jpg'),

-- Ankara (5 Turistik Mekan + 3 Restoran)
(N'Ankara', N'Anıtkabir', N'Tarihi', N'Gazi Mustafa Kemal Atatürk''ün anıt mezarı, Aslanlı Yol ve Kurtuluş Savaşı Müzesi ile şehrin en anlamlı ziyaret noktası.', N'Yücetepe, Akdeniz Cd. No:31, 06570 Çankaya/Ankara', 0.00, N'/görseller/anitkabir.jpg'),
(N'Ankara', N'Anadolu Medeniyetleri Müzesi', N'Müze', N'Paleolitik çağdan Hitit, Frig ve Urartu uygarlıklarına kadar paha biçilmez eserlerin sergilendiği ödüllü müze.', N'Kale, Gözcü Sk. No:2, 06240 Altındağ/Ankara', 250.00, N'/görseller/anadolu-medeniyetleri-muzesi.jpg'),
(N'Ankara', N'Ankara Kalesi', N'Tarihi', N'Geleneksel Ankara evleri, antikacı sokakları ve şehri tepeden izleyen burçlarıyla tarihi sur kompleksi.', N'Kale, 06240 Altındağ/Ankara', 0.00, N'/görseller/ankara-kalesi.jpg'),
(N'Ankara', N'Eymir Gölü', N'Doğa', N'Çam ağaçlarıyla çevrili bisiklet ve yürüyüş parkurlarıyla başkentte doğayla baş başa kalınabilecek dingin göl.', N'Oran, Eymir Gölü Yolu, 06450 Çankaya/Ankara', 0.00, N'/görseller/eymir-golu.jpg'),
(N'Ankara', N'Atakule', N'Tarihi', N'Çankaya sırtlarında yükselen, seyir terasıyla başkentin panoramik manzarasını sunan Ankara''nın simge kulesi.', N'Çankaya, Çankaya Cd. No:1, 06690 Çankaya/Ankara', 200.00, N'/görseller/atakule.jpg'),
(N'Ankara', N'Boğaziçi Lokantası', N'Restoran', N'1956''dan beri Ulus''ta geleneksel Türk tencere yemekleri ve Ankara tavası sunan köklü esnaf lokantası.', N'Anafartalar, Denizciler Cd. No:1/C, 06050 Altındağ/Ankara', 0.00, N'/görseller/bogazici-lokantasi.jpg'),
(N'Ankara', N'Trilye Restoran', N'Restoran', N'Başkentte taze deniz ürünleri, özenli mezeleri ve zarif servisiyle ün kazanmış seçkin balık restoranı.', N'Kazım Özalp, Kuleli Sk. No:32, 06700 Çankaya/Ankara', 0.00, N'/görseller/trilye-restoran.jpg'),
(N'Ankara', N'Uludağ Kebapçısı', N'Restoran', N'1956 yılından bu yana tereyağlı İskender kebabı ve geleneksel lezzetiyle Ankara''nın en köklü kebap duraklarından biri.', N'Anafartalar, Denizciler Cd. No:54, 06240 Altındağ/Ankara', 0.00, N'/görseller/uludag-kebapcisi.jpg'),

-- İzmir (5 Turistik Mekan + 3 Restoran)
(N'İzmir', N'İzmir Saat Kulesi', N'Tarihi', N'Konak Meydanı''nın simgesi olan ve 1901 yılında inşa edilen zarif taş işçilikli tarihi kule.', N'Konak, Konak Meydanı, 35250 Konak/İzmir', 0.00, N'/görseller/izmir-saat-kulesi.jpg'),
(N'İzmir', N'Efes Antik Kenti', N'Tarihi', N'Celsus Kütüphanesi, Büyük Tiyatro ve mermer caddeleriyle antik dünyanın en iyi korunmuş şehirlerinden biri.', N'Atatürk, Uğur Mumcu Sevgi Yolu, 35920 Selçuk/İzmir', 700.00, N'/görseller/efes-antik-kenti.jpg'),
(N'İzmir', N'İzmir Arkeoloji Müzesi', N'Müze', N'Batı Anadolu kazılarından çıkarılan Roma ve Helenistik dönem heykelleri ile seramiklerin sergilendiği müze.', N'Konak, Halil Rıfat Paşa Cd. No:4, 35260 Konak/İzmir', 150.00, N'/görseller/izmir-arkeoloji-muzesi.jpg'),
(N'İzmir', N'Kordon Boyu', N'Doğa', N'İzmir Körfezi boyunca uzanan çim alanları, gün batımı manzarası ve sahil yürüyüş yoluyla şehrin buluşma noktası.', N'Alsancak, Atatürk Cd., 35220 Konak/İzmir', 0.00, N'/görseller/kordon-boyu.jpg'),
(N'İzmir', N'Kemeraltı Çarşısı', N'Tarihi', N'17. yüzyıldan bu yana yaşayan hanları, Kızlarağası Hanı, kahvecileri ve canlı sokaklarıyla tarihi açık hava çarşısı.', N'Konak, Anafartalar Cd., 35250 Konak/İzmir', 0.00, N'/görseller/kemeralti-carsisi.jpg'),
(N'İzmir', N'Tarihi Asansör Restoran', N'Restoran', N'1907 yapımı tarihi asansör kulesinin terasında, tüm İzmir Körfezi''ne hakim manzara eşliğinde Ege lezzetleri.', N'Turgut Reis, Şehit Nihatbey Cd. No:76, 35280 Konak/İzmir', 0.00, N'/görseller/tarihi-asansor-restoran.jpg'),
(N'İzmir', N'Deniz Restoran', N'Restoran', N'Kordon kıyısında 1981''den beri mevsim balıkları, Ege otları ve gün batımı manzarasıyla bilinen klasik restoran.', N'Alsancak, Atatürk Cd. No:188, 35220 Konak/İzmir', 0.00, N'/görseller/deniz-restoran.jpg'),
(N'İzmir', N'Dostlar Fırını', N'Restoran', N'Alsancak''ta 1983''ten beri taş fırından sıcak çıkan sade ve çeşitli boyozlarıyla İzmir sabahlarının simge durağı.', N'Alsancak, Kıbrıs Şehitleri Cd. No:120, 35220 Konak/İzmir', 0.00, N'/görseller/dostlar-firini.jpg'),

-- Adana (5 Turistik Mekan + 3 Restoran)
(N'Adana', N'Taş Köprü', N'Tarihi', N'Roma döneminde Seyhan Nehri üzerine kurulan ve dünyanın halen kullanılan en eski köprülerinden biri.', N'Sinanpaşa, Taşköprü, 01220 Yüreğir/Adana', 0.00, N'/görseller/tas-kopru.jpg'),
(N'Adana', N'Sabancı Merkez Camii', N'Tarihi', N'Seyhan Nehri kıyısında altı minaresi ve geniş avlusuyla şehrin silüetine damga vuran anıtsal cami.', N'Reşatbey, Fuzuli Cd., 01120 Seyhan/Adana', 0.00, N'/görseller/sabanci-merkez-camii.jpg'),
(N'Adana', N'Adana Müze Kompleksi', N'Müze', N'Tarihi Milli Mensucat Fabrikası''nda kurulu, Çukurova''nın arkeoloji ve mozaik mirasını barındıran kapsamlı müze.', N'Döşeme, Turhan Cemal Beriker Blv. No:21, 01130 Seyhan/Adana', 150.00, N'/görseller/adana-muze-kompleksi.png'),
(N'Adana', N'Kapıkaya Kanyonu', N'Doğa', N'Çakıt Suyu''nun oyduğu yüksek kayalıklar boyunca uzanan yürüyüş parkuru ve serin doğa manzarası.', N'Kapıkaya Köyü, 01770 Karaisalı/Adana', 0.00, N'/görseller/kapikaya-kanyonu.jpg'),
(N'Adana', N'Varda Köprüsü', N'Tarihi', N'Halk arasında Alman Köprüsü olarak bilinen, 1912 yılında derin bir vadi üzerine taş kemerlerle inşa edilen görkemli demiryolu viyadüğü.', N'Hacıkırı Mahallesi, 01770 Karaisalı/Adana', 0.00, N'/görseller/varda-koprusu.jpg'),
(N'Adana', N'Kazancılar Kebapçısı', N'Restoran', N'Tarihi Büyük Saat çevresinde zırh kıymasıyla hazırlanan otantik Adana kebabının tadılabileceği geleneksel mekan.', N'Ali Münif Yeğenağa Cd., Kazancılar Çarşısı, 01010 Seyhan/Adana', 0.00, N'/görseller/kazancilar-kebapcisi.jpg'),
(N'Adana', N'Yüzevler Kebap', N'Restoran', N'Zengin sıcak ve soğuk meze ikramları, özenle hazırlanmış zırh kıyması Adana kebabı ve ferah salonuyla şehrin favori mekanı.', N'Cemalpaşa, Toros Cd. No:18, 01120 Seyhan/Adana', 0.00, N'/görseller/yuzevler-kebap.jpg'),
(N'Adana', N'Tarihi Büyüksaat Ciğercisi', N'Restoran', N'Büyük Saat''in hemen yanı başında sabahın erken saatlerinden itibaren közde şiş ciğer sunan geleneksel lezzet durağı.', N'Ulucami, Ali Münif Yeğenağa Cd., 01010 Seyhan/Adana', 0.00, N'/görseller/buyuksaat-cigercisi.jpg'),

-- Şanlıurfa (5 Turistik Mekan + 3 Restoran)
(N'Şanlıurfa', N'Balıklıgöl', N'Tarihi', N'Halil-ür Rahman ve Aynzeliha gölleri, tarihi medreseleri ve dingin bahçeleriyle şehrin simge alanı.', N'Göl, Balıklıgöl Cd., 63210 Eyyübiye/Şanlıurfa', 0.00, N'/görseller/balikligol.jpg'),
(N'Şanlıurfa', N'Göbeklitepe', N'Tarihi', N'Yaklaşık 12 bin yıllık geçmişiyle bilinen en eski anıtsal tapınak kompleksi ve UNESCO Dünya Mirası alanı.', N'Örencik Mahallesi, 63290 Haliliye/Şanlıurfa', 550.00, N'/görseller/gobeklitepe.jpg'),
(N'Şanlıurfa', N'Şanlıurfa Arkeoloji Müzesi', N'Müze', N'Göbeklitepe canlandırmaları, Balıklıgöl heykeli ve Mezopotamya dönemine ait benzersiz koleksiyonlarıyla modern müze.', N'Haleplibahçe, 2372. Sk. No:74, 63200 Eyyübiye/Şanlıurfa', 200.00, N'/görseller/sanliurfa-arkeoloji-muzesi.jpg'),
(N'Şanlıurfa', N'Halfeti Tekne ve Fırat Kıyısı', N'Doğa', N'Sular altında kalan eski yerleşim, Rumkale manzarası ve karagül yetişen sakin Fırat kıyıları.', N'Fırat Mahallesi, Sahil Yolu, 63950 Halfeti/Şanlıurfa', 150.00, N'/görseller/halfeti-firat-kiyisi.jpg'),
(N'Şanlıurfa', N'Harran Evleri', N'Tarihi', N'Yazın serin kışın sıcak tutan konik kubbeli kerpiç mimarisiyle Mezopotamya''nın binlerce yıllık yerleşim mirası.', N'Süleyman Demirel, Harran Kültür Evi Yolu, 63510 Harran/Şanlıurfa', 0.00, N'/görseller/harran-evleri.jpg'),
(N'Şanlıurfa', N'Cevahir Han Restoran', N'Restoran', N'Tarihi taş konak avlusunda yöresel Urfa mutfağı, kebap çeşitleri ve geleneksel konukseverlik.', N'Bıçakçı, 1300. Sk. No:1, 63210 Eyyübiye/Şanlıurfa', 0.00, N'/görseller/cevahir-han-restoran.jpg'),
(N'Şanlıurfa', N'Gülbaba Kebap', N'Restoran', N'Haşhaş kebabı, patlıcanlı kebap ve taş fırın lahmacunuyla Şanlıurfa''nın en sevilen ocakbaşı duraklarından biri.', N'Atatürk Mahallesi, Atatürk Blv. No:42, 63100 Haliliye/Şanlıurfa', 0.00, N'/görseller/gulbaba-kebap.jpg'),
(N'Şanlıurfa', N'Dedecan Ocakbaşı', N'Restoran', N'Közlenmiş isot, zırh kıyması Urfa kebabı, ciğer şiş ve yöresel mezeleriyle ünlü modern ocakbaşı restoranı.', N'Karaköprü, Diyarbakır Yolu Blv., 63320 Karaköprü/Şanlıurfa', 0.00, N'/görseller/dedecan-ocakbasi.jpg'),

-- Elazığ (5 Turistik Mekan + 3 Restoran)
(N'Elazığ', N'Harput Kalesi', N'Tarihi', N'Urartular tarafından sarp kayalıklar üzerine kurulan, halk arasında Süt Kalesi olarak bilinen kadim kale.', N'Harput Mahallesi, Kale Yolu, 23350 Merkez/Elazığ', 0.00, N'/görseller/harput-kalesi.jpg'),
(N'Elazığ', N'Elazığ Arkeoloji ve Etnografya Müzesi', N'Müze', N'Keban ve Karakaya baraj kurtarma kazılarından elde edilen eserler ile Harput kültür mirasını tanıtan müze.', N'Üniversite, Zübeyde Hanım Cd., 23119 Merkez/Elazığ', 100.00, N'/görseller/elazig-arkeoloji-muzesi.jpg'),
(N'Elazığ', N'Hazar Gölü', N'Doğa', N'Hazarbaba Dağı eteklerinde temiz suyu, plajları ve batık şehir kalıntılarıyla ünlü tektonik göl.', N'Gölbaşı, Hazar Gölü Sahil Yolu, 23900 Sivrice/Elazığ', 0.00, N'/görseller/hazar-golu.jpg'),
(N'Elazığ', N'Çırçır Şelalesi', N'Doğa', N'Doğal şelale sesi eşliğinde dinlenilebilen, alabalık tesisleriyle meşhur serin doğa rotası.', N'Kallı Mahallesi, Çırçır Şelalesi, 23700 Keban/Elazığ', 0.00, N'/görseller/circir-selalesi.jpg'),
(N'Elazığ', N'Keban Barajı', N'Doğa', N'Fırat Nehri üzerinde kurulu Türkiye''nin en büyük yapay göllerinden biri; seyir tepeleri ve su manzarasıyla büyüleyici bir durak.', N'Baraj Yolu, 23700 Keban/Elazığ', 0.00, N'/görseller/keban-baraji.jpg'),
(N'Elazığ', N'Harput Dibek Konağı', N'Restoran', N'Harput''un tarihi dokusu içinde geleneksel Elazığ yemekleri ve dibek kahvesi sunan konak restoran.', N'Harput, Sarahatun Meydanı No:8, 23350 Merkez/Elazığ', 0.00, N'/görseller/harput-dibek-konagi.jpg'),
(N'Elazığ', N'Çırağan Et Lokantası', N'Restoran', N'Taş fırında pişen güveçleri, kuzu tandırı ve yerel Elazığ mutfağı lezzetleriyle şehrin önde gelen et lokantası.', N'Cumhuriyet Mahallesi, Malatya Cd. No:45, 23100 Merkez/Elazığ', 0.00, N'/görseller/ciragan-et-lokantasi.jpg'),
(N'Elazığ', N'Tarihi Harput Köftecisi', N'Restoran', N'Reyhanlı Harput köftesi, içli köfte ve ev yapımı yöresel tatlarıyla Elazığ merkezde sıcak bir lezzet durağı.', N'İzzetpaşa Mahallesi, Gazi Cd. No:24, 23100 Merkez/Elazığ', 0.00, N'/görseller/tarihi-harput-koftecisi.jpg');

INSERT INTO dbo.Places (CityID, PlaceName, Category, Description, Address, EntranceFee, ImageUrl, IsActive)
SELECT c.CityID, sp.PlaceName, sp.Category, sp.Description, sp.Address, sp.EntranceFee, sp.ImageUrl, 1
FROM @SeedPlaces sp
INNER JOIN dbo.Cities c ON c.CityName = sp.CityName
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Places p
    WHERE p.CityID = c.CityID
      AND (p.PlaceName = sp.PlaceName OR p.ImageUrl = sp.ImageUrl)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Foods)
BEGIN
    INSERT INTO dbo.Foods (CityID, FoodName, Description, ImageUrl)
    SELECT c.CityID, sf.FoodName, sf.Description, sf.ImageUrl
    FROM (VALUES
        (N'İstanbul', N'Sultanahmet Köftesi', N'Özel harmanlanmış dana kıymasının ızgarada pişirilip piyaz ve acı biber sosuyla servis edildiği klasik İstanbul lezzeti.', N'/görseller/sultanahmet-koftesi.jpg'),
        (N'İstanbul', N'Balık Ekmek', N'Eminönü ve Karaköy sahilinde taze ızgara uskumru, soğan ve yeşillikle hazırlanan vazgeçilmez sokak lezzeti.', N'/görseller/balik-ekmek.jpg'),
        (N'İstanbul', N'Islak Hamburger', N'Sarımsaklı domates sosuna batırılıp buhar dolabında bekletilen yumuşacık Taksim klasiği.', N'/görseller/islak-hamburger.jpg'),
        (N'İstanbul', N'Ortaköy Kumpiri', N'Tereyağı ve kaşar peyniriyle harmanlanmış iri fırın patatesin onlarca meze ile buluştuğu Boğaz geleneği.', N'/görseller/ortakoy-kumpiri.jpg'),
        (N'İstanbul', N'Sarıyer Böreği', N'İncecik açılmış çıtır yufkası, kuş üzümlü ve dolmalık fıstıklı kıymalı harcıyla Boğaz''ın kuzeyinden İstanbul''a yayılan meşhur börek.', N'/görseller/sariyer-boregi.jpg'),

        (N'Ankara', N'Ankara Tavası', N'Arpa şehriye pilavı üzerinde ağır ağır pişirilmiş lokum gibi kuzu etiyle hazırlanan meşhur başkent yemeği.', N'/görseller/ankara-tavasi.jpg'),
        (N'Ankara', N'Beypazarı Kurusu', N'Tereyağı, süt ve tarçınla yoğrulup taş fırında kıtırlaştırılan, çay saatlerinin sevilen yöresel kurabiyesi.', N'/görseller/beypazari-kurusu.jpg'),
        (N'Ankara', N'Aspava Soslu Döner', N'İnce lavaş içinde kaşarlı ve özel soslu yaprak dönerin bol ikramlarla sunulduğu Ankara geleneği.', N'/görseller/aspava-doner.jpg'),
        (N'Ankara', N'Öllüğün Körü', N'El açması eriştenin kavrulmuş kıyma, tereyağı ve cevizle harmanlanmasıyla hazırlanan geleneksel lezzet.', N'/görseller/ollugun-koru.jpg'),
        (N'Ankara', N'Havuç Lokumu', N'Beypazarı''nın taze havuçlarıyla hazırlanan, ceviz ve hindistan ceviziyle kaplanan yumuşak ve aromatik yöresel tatlı.', N'/görseller/havuc-lokumu.jpg'),

        (N'İzmir', N'Boyoz', N'Kat kat çıtır hamuruyla İzmir sabahlarının vazgeçilmezi; genellikle fırınlanmış yumurta ve çayla yenir.', N'/görseller/boyoz.jpg'),
        (N'İzmir', N'İzmir Kumrusu', N'Susamlı özel kumru ekmeği arasında ızgara sucuk, salam, erimiş tulum veya kaşar peyniriyle yapılan sıcak sandviç.', N'/görseller/izmir-kumrusu.jpg'),
        (N'İzmir', N'İzmir Köftesi', N'Fırında patates dilimleri, yeşil biber ve kekikli domates sosuyla pişirilen nefis ev yemeği.', N'/görseller/izmir-koftesi.jpg'),
        (N'İzmir', N'İzmir Bombası', N'İncecik hamur içinde sıcak ve akışkan kakaolu fındık kreması barındıran şehrin modern tatlı simgesi.', N'/görseller/izmir-bombasi.jpg'),
        (N'İzmir', N'Şevketi Bostan', N'Ege doğasında yetişen şevketi bostan otunun kuzu eti ve limonlu terbiye ile pişirildiği şifalı yemek.', N'/görseller/sevketi-bostan.jpg'),

        (N'Adana', N'Adana Kebabı', N'Zırhla çekilmiş kuzu eti, kuyruk yağı ve acı kırmızı biberin meşe közünde pişirilmesiyle yapılan coğrafi işaretli lezzet.', N'/görseller/adana-kebabi.jpg'),
        (N'Adana', N'Şırdan Dolması', N'Baharatlı pirinç harcıyla doldurulup ağır ateşte pişirilen, kimyon ve pul biberle servis edilen gece lezzeti.', N'/görseller/sirdan-dolmasi.jpg'),
        (N'Adana', N'Bici Bici', N'Nişasta muhallebisi, rendelenmiş buz, gül suyu ve pudra şekeriyle hazırlanan serinletici yaz tatlısı.', N'/görseller/bici-bici.jpg'),
        (N'Adana', N'Analı Kızlı Çorba', N'İçli büyük bulgur köfteleri ile minik köftelerin nohutlu ve salçalı et suyunda buluştuğu emek dolu yemek.', N'/görseller/anali-kizli.jpg'),
        (N'Adana', N'Fellah Köftesi', N'Haşlanmış ince bulgur köftelerinin sarımsaklı domates sosu ve bol maydanozla harmanlandığı yöresel tabak.', N'/görseller/fellah-koftesi.jpg'),

        (N'Şanlıurfa', N'Urfa Kebabı', N'Acısız ama aroması yüksek kuzu etinin zırhta kıyılıp közlenmiş biber ve domatesle sunulduğu klasik kebap.', N'/görseller/urfa-kebabi.jpg'),
        (N'Şanlıurfa', N'Çiğ Köfte', N'İsot, ince bulgur ve taze baharatların uzun süre yoğrulmasıyla hazırlanan Şanlıurfa sofralarının baş tacı.', N'/görseller/cig-kofte.jpg'),
        (N'Şanlıurfa', N'Urfa Lahmacunu', N'Taş fırında incecik hamur üzerine bol soğanlı, isotlu ve kıymalı harçla pişirilen çıtır lezzet.', N'/görseller/urfa-lahmacun.jpg'),
        (N'Şanlıurfa', N'Şıllık Tatlısı', N'İnce akıtma katmanlarının arasına bol ceviz yerleştirilip sıcak şerbetle tatlandırılan geleneksel tatlı.', N'/görseller/sillik-tatlisi.jpg'),
        (N'Şanlıurfa', N'Tepsi Kebabı', N'Baharatlı kıyma, patlıcan ve biberlerin yuvarlak tepside odun fırınında ağır ağır pişirildiği aile yemeği.', N'/görseller/tepsi-kebabi.jpg'),

        (N'Elazığ', N'Harput Köftesi', N'İnce bulgur, reyhan ve kıymanın elde yuvarlanıp salçalı suda pişirilmesiyle yapılan Elazığ''ın simge yemeği.', N'/görseller/harput-koftesi.jpg'),
        (N'Elazığ', N'Elazığ İçli Köfte', N'İnce açılmış bulgur kabuğu içinde cevizli, reyhanlı kavrulmuş kıyma harcıyla haşlanarak sunulan özel tat.', N'/görseller/elazig-icli-kofte.jpg'),
        (N'Elazığ', N'Sırın', N'Rulo yapılıp fırınlanan yufkaların üzerine sarımsaklı yoğurt ve kızdırılmış tereyağı gezdirilen yöresel yemek.', N'/görseller/sirin.jpg'),
        (N'Elazığ', N'Ağın Leblebisi', N'Ağın ilçesinde meşe külü ve kumda kavrularak hazırlanan, kendine has aromalı coğrafi işaretli atıştırmalık.', N'/görseller/agin-leblebisi.jpg'),
        (N'Elazığ', N'Orcik (Cevizli Sucuk)', N'İpe dizilmiş Elazığ cevizlerinin üzüm şırası ve unla hazırlanan bulamaca batırılıp kurutulduğu doğal tatlı.', N'/görseller/orcik.webp')
    ) AS sf(CityName, FoodName, Description, ImageUrl)
    INNER JOIN dbo.Cities c ON c.CityName = sf.CityName;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (FullName, Email, Password, Role) VALUES
    (N'Sistem Yöneticisi', N'admin@gezirotam.com', N'123456', N'Admin'),
    (N'Örnek Gezgin',      N'gezgin@gezirotam.com', N'123456', N'User');
END
GO

-- Örnek Kullanıcı Rota Kayıtları (gezgin@gezirotam.com için 3 duraklık İstanbul rotası)
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoutes)
BEGIN
    DECLARE @GezginID INT = (SELECT TOP 1 UserID FROM dbo.Users WHERE Email = N'gezgin@gezirotam.com');
    IF @GezginID IS NOT NULL
    BEGIN
        INSERT INTO dbo.UserRoutes (UserID, PlaceID, StopOrder)
        SELECT @GezginID, p.PlaceID, v.StopOrder
        FROM (VALUES
            (N'Galata Kulesi',         1),
            (N'Topkapı Sarayı Müzesi', 2),
            (N'Kız Kulesi',            3)
        ) AS v(PlaceName, StopOrder)
        INNER JOIN dbo.Places p ON p.PlaceName = v.PlaceName;
    END
END
GO
