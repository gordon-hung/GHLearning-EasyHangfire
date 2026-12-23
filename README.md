# ghlearning-hangfire-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-hangfire-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-hangfire-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-hangfire-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-hangfire-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-hangfire-sample)

**English** | [繁體中文](README.zh-TW.md)

**Hangfire** is an open-source .NET framework for background processing. It moves asynchronous or scheduled work out of the main application so it runs independently in the background, with scheduling, retries and error handling. It is simple to use and supports distributed systems, so it scales to large applications.

This repository contains one small ASP.NET Core app per Hangfire feature. Every app uses **in-memory storage** (`Hangfire.InMemory`) so it runs without a database, and exposes the dashboard at `/hangfire`.

## Samples

| Project | Demonstrates |
|---|---|
| `GHLearning.HangfireSample.AppFireAndForgetJobs` | Fire-and-forget jobs with `BackgroundJob.Enqueue` |
| `GHLearning.HangfireSample.AppDelayedJobs` | Delayed jobs with `BackgroundJob.Schedule` |
| `GHLearning.HangfireSample.AppRecurringJobs` | Recurring jobs with `RecurringJob.AddOrUpdate` and cron expressions |
| `GHLearning.HangfireSample.AppContinueJob` | Continuations with `BackgroundJob.ContinueJobWith` |
| `GHLearning.HangfireSample.AppAuthorization` | Protecting the dashboard: a cookie login page checks accounts from `AuthorizationWhitelist:Personnels`, and `DashboardAuthorizationFilter` only allows authenticated users |
| `GHLearning.HangfireSample.AppOpenTelemetry` | Tracing Hangfire jobs with OpenTelemetry |
| `GHLearning.HangfireSample.AppSentry` | Error monitoring of jobs with `Sentry.Hangfire` |

## Key features of Hangfire

1. **Background processing** - long-running or deferred work (sending email, processing images) runs in the background without blocking the main flow.
2. **Scheduling** - run work every few minutes, daily, weekly, or at a specific time.
3. **Persistence** - job state is stored, so jobs survive restarts and crashes and are resumed from storage.
4. **Retries** - failed jobs are retried automatically according to configuration.
5. **Dashboard** - a web dashboard shows job state, results, errors and execution history.

## When to use it

1. **Asynchronous background work** - time-consuming work (bulk email, file processing, report generation) that must not affect users.
2. **Scheduled tasks** - periodic work such as hourly clean-ups or daily reports, configured with flexible cron expressions.
3. **Distributed systems** - coordinates background jobs across service instances and prevents duplicate execution.
4. **Reliable processing** - persistence and automatic retries, with detailed results in the dashboard.
5. **No manual queue management** - Hangfire provides its own queues; no extra tooling is needed.

## How to use Hangfire

1. **Install the package**
   ```shell
   dotnet add package Hangfire
   ```

2. **Configure Hangfire** in `Program.cs`:
   ```csharp
   builder.Services.AddHangfire(config => config.UseInMemoryStorage()); // or UseSqlServerStorage("connection string")
   builder.Services.AddHangfireServer();

   var app = builder.Build();
   app.UseHangfireDashboard("/hangfire");
   ```

3. **Create a background job** anywhere in the application:
   ```csharp
   public class MyService
   {
       public void SomeTask() => Console.WriteLine("Running in the background...");
   }

   BackgroundJob.Enqueue<MyService>(service => service.SomeTask());
   ```

4. **Schedule a recurring job**, for example once a day:
   ```csharp
   RecurringJob.AddOrUpdate<MyService>("daily-task", service => service.SomeTask(), Cron.Daily);
   ```

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.HangfireSample.AppRecurringJobs
```

The tests need no external service: jobs stay in the in-memory storage, and Seq, Sentry and the OpenTelemetry exporters are turned off.

Then open `/hangfire` on the URL printed by the app.

## Conclusion

Hangfire is a great fit for background jobs, scheduled work and asynchronous processing. It offers a simple API with powerful features for managing long-running work without blocking the main application.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
