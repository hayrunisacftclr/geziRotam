# GeziRotam – Şehir İçi Gezi Rotaları ve Lokasyon Yönetim Sistemi

BMÜ329 Veri Tabanı Sistemleri dersi dönem projesi kapsamında **ASP.NET Core MVC + REST Web API (.NET 10)**, **Entity Framework Core**, **SQL Server (3NF / BCNF)** ve **Bootstrap 5** ile geliştirilmiş ilişkisel gezi rotası ve lokasyon yönetim uygulamasıdır.

## Veri Tabanı Mimarisi (5 Tablo – 3NF / BCNF)
- `Cities` (`CityID` PK)
- `Places` (`PlaceID` PK, `CityID` FK → `Cities`, `IsActive` Soft Delete, `CHECK` kısıtlamaları)
- `Foods` (`FoodID` PK, `CityID` FK → `Cities`)
- `Users` (`UserID` PK, `Email` UNIQUE, `Role`: `User` / `Admin`)
- `UserRoutes` (`RouteID` PK, `UserID` FK → `Users`, `PlaceID` FK → `Places`, `StopOrder`)

SQL Server (SSMS) script dosyaları `Database/` klasöründe yer alır:
1. `Database/01_Schema_and_Seed.sql` – Şema, kısıtlamalar ve başlangıç verileri
2. `Database/02_Queries_and_Operations.sql` – Gereksinim bazlı CRUD ve analiz sorguları
3. `Database/03_StoredProcedures_and_Triggers.sql` – Saklı yordamlar (`sp_AddPlaceToUserRoute`, `sp_MoveUserRouteStop`) ve tetikleyiciler (`trg_UserRoutes_AfterDelete_Reorder`, `trg_Places_AfterUpdate_Deactivate`)
4. `Database/04_Transactions_Commit_Rollback.sql` – Atomik `COMMIT` ve hata/`ROLLBACK` test senaryoları

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/hayrunisacftclr/geziRotam.git
   cd geziRotam
   ```
2. Gerekirse `appsettings.json` içindeki `DefaultConnection` sunucu adını kendi SQL Server örneğinize göre güncelleyin (varsayılan: `(localdb)\mssqllocaldb`; örn. `.\SQLEXPRESS` veya `localhost`).
3. Uygulamayı başlatın (ilk çalışmada veritabanı, başlangıç verileri, saklı yordamlar ve tetikleyiciler otomatik kurulur):
   ```bash
   dotnet run
   ```
4. Tarayıcıdan `http://localhost:5180` adresini açın.

## Hazır Test Hesapları
- **Admin:** `admin@gezirotam.com` / `123456`
- **Gezgin (User):** `gezgin@gezirotam.com` / `123456`
