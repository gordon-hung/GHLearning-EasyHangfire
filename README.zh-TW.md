# ghlearning-hangfire-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-hangfire-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-hangfire-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-hangfire-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-hangfire-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-hangfire-sample)

[English](README.md) | **繁體中文**

**Hangfire** 是一個基於 .NET 平台的開源框架，主要用來處理背景任務。它讓開發者將非同步或定時執行的工作從主程式中分離，在背景獨立執行，並提供排程、重試與錯誤處理等功能。使用相對簡單，也支援分散式系統，能適應大規模應用場景。

本儲存庫針對每個 Hangfire 功能各提供一個小型 ASP.NET Core 應用程式。所有應用程式都使用 **記憶體儲存**（`Hangfire.InMemory`），不需資料庫即可執行，並在 `/hangfire` 提供儀表板。

## 範例

| 專案 | 示範內容 |
|---|---|
| `GHLearning.HangfireSample.AppFireAndForgetJobs` | 以 `BackgroundJob.Enqueue` 建立即發即忘任務 |
| `GHLearning.HangfireSample.AppDelayedJobs` | 以 `BackgroundJob.Schedule` 建立延遲任務 |
| `GHLearning.HangfireSample.AppRecurringJobs` | 以 `RecurringJob.AddOrUpdate` 與 Cron 表達式建立週期任務 |
| `GHLearning.HangfireSample.AppContinueJob` | 以 `BackgroundJob.ContinueJobWith` 建立接續任務 |
| `GHLearning.HangfireSample.AppAuthorization` | 保護儀表板：Cookie 登入頁以 `AuthorizationWhitelist:Personnels` 的帳號驗證，`DashboardAuthorizationFilter` 只允許已登入使用者 |
| `GHLearning.HangfireSample.AppOpenTelemetry` | 以 OpenTelemetry 追蹤 Hangfire 任務 |
| `GHLearning.HangfireSample.AppSentry` | 以 `Sentry.Hangfire` 監控任務錯誤 |

## Hangfire 的核心特點

1. **背景任務處理**：長時間執行或需要延遲的任務（如發送電子郵件、處理圖片）在背景執行，不阻塞主流程。
2. **任務排程**：支援每隔幾分鐘、每天、每週或指定時間點執行。
3. **持久化任務**：任務狀態會被保存，即使服務重啟或應用程式崩潰也不會遺失，並從儲存中恢復。
4. **重試機制**：任務失敗時依設定自動重試。
5. **儀表板**：網頁儀表板可查看任務狀態、結果、錯誤與執行情況。

## 使用時機

1. **非同步背景工作**：耗時工作（大量寄信、處理檔案、產生報表）不應影響使用者操作。
2. **定時任務**：定期執行的工作，例如每小時清理資料、每日產生報表，可用彈性的 Cron 表達式設定。
3. **分散式系統**：在多個服務執行個體之間協調背景任務，並避免重複執行。
4. **可靠的任務處理**：提供持久化與自動重試，並可在儀表板查看詳細結果。
5. **無需手動管理佇列**：Hangfire 內建佇列，不需額外工具。

## 如何使用 Hangfire

1. **安裝套件**
   ```shell
   dotnet add package Hangfire
   ```

2. **在 `Program.cs` 設定 Hangfire**：
   ```csharp
   builder.Services.AddHangfire(config => config.UseInMemoryStorage()); // 或 UseSqlServerStorage("連線字串")
   builder.Services.AddHangfireServer();

   var app = builder.Build();
   app.UseHangfireDashboard("/hangfire");
   ```

3. **建立背景任務**，可在應用程式任何地方排入：
   ```csharp
   public class MyService
   {
       public void SomeTask() => Console.WriteLine("背景任務執行中...");
   }

   BackgroundJob.Enqueue<MyService>(service => service.SomeTask());
   ```

4. **設定週期任務**，例如每天執行一次：
   ```csharp
   RecurringJob.AddOrUpdate<MyService>("daily-task", service => service.SomeTask(), Cron.Daily);
   ```

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.HangfireSample.AppRecurringJobs
```

執行測試不需要外部服務：工作只存在記憶體儲存區，並停用 Seq、Sentry 與 OpenTelemetry 匯出。

接著在應用程式顯示的網址開啟 `/hangfire`。

## 結論

Hangfire 非常適合處理背景任務、定時任務與非同步處理。它提供簡單的 API 與強大的功能，能有效管理長時間執行的工作，而不會阻塞主應用程式。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
