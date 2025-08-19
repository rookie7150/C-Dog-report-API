# FindDog API

一個 ASP.NET Core Web API 專案，提供走失狗狗通報的 CRUD 功能。

## 專案特色
- 使用 Entity Framework Core 操作 MySQL 資料庫
- 採用 DTO 設計，提升 API 安全性與維護性
- 具備 Swagger API 文件，方便測試與展示
- 包含基本單元測試，確保 API 穩定運作
- 適合做為履歷作品集，展現後端開發能力

## 功能
- 新增、查詢、更新、刪除狗狗通報資料
- 支援條件查詢（依名稱、品種、地點、時間區間等）

## 如何執行
1. 安裝 .NET 9 SDK
2. 設定資料庫連線字串於 `appsettings.json`
3. 執行 `dotnet run`
4. 開啟瀏覽器進入 `/swagger` 測試 API

## 技術細節
- ASP.NET Core 9
- Entity Framework Core 8
- Pomelo.EntityFrameworkCore.MySql
- Swashbuckle.AspNetCore (Swagger)
- xUnit (單元測試)

## API 範例
- `GET /Dog`：查詢狗狗通報
- `POST /Dog`：新增通報
- `PUT /Dog/{id}`：更新通報
- `DELETE /Dog/{id}`：刪除通報