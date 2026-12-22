# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-easyhangfire**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-easyhangfire`
- Solution: `GHLearning.EasyHangfire.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `GHLearning.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/GHLearning.EasyHangfire.AppAuthorization/GHLearning.EasyHangfire.AppAuthorization.csproj` (web)
  - `src/GHLearning.EasyHangfire.AppContinueJob/GHLearning.EasyHangfire.AppContinueJob.csproj` (web)
  - `src/GHLearning.EasyHangfire.AppDelayedJobs/GHLearning.EasyHangfire.AppDelayedJobs.csproj` (web)
  - `src/GHLearning.EasyHangfire.AppFireAndForgetJobs/GHLearning.EasyHangfire.AppFireAndForgetJobs.csproj` (web)
  - `src/GHLearning.EasyHangfire.AppOpenTelemetry/GHLearning.EasyHangfire.AppOpenTelemetry.csproj` (web)
  - `src/GHLearning.EasyHangfire.AppRecurringJobs/GHLearning.EasyHangfire.AppRecurringJobs.csproj` (web)
  - `src/GHLearning.EasyHangfire.AppSentry/GHLearning.EasyHangfire.AppSentry.csproj` (web)
  - `tests/GHLearning.EasyHangfire.AppTests/GHLearning.EasyHangfire.AppTests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real Seq server, Sentry project, OpenTelemetry collector or any other external service. Replace clients with substitutes or in-memory implementations, and start the app through `IsolatedAppFactory`. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes.
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
