# cSharpAuto_S4BT — Optimized C# Web Automation Framework

A high-speed, parallel-safe web UI test automation framework built with **C# (.NET 11)**, **Playwright for .NET**, and **NUnit 4**.

> **Full Interactive Engineering Guide:** Open [`docs/framework-guide.html`](docs/framework-guide.html) in any browser for architecture diagrams, folder structure conventions, utility API examples, and onboarding templates.

## Highlights

- **Worker-Level `BrowserPool`:** Reuses browser processes across parallel NUnit workers while giving every test an isolated `IBrowserContext` & `IPage` — eliminating repeated browser startup overhead.
- **Page Object Model + App Facade:** Clean `BasePage` (with Playwright web-first `Expect*Async` assertions) and lazy `SauceDemoApp` facade.
- **Built-in Utilities Suite:** `RetryHelper`, `WaitHelper`, `NetworkInterceptor` (API mocking & asset blocking), `StorageStateManager` (auth session reuse), `TestDataFactory`, and `ArtifactHelper`.
- **Self-Contained HTML Test Report:** Automatically generates `TestArtifacts/reports/test-report.html` after every run with pass/fail filters, step timelines, console errors, screenshots, and trace links.
- **Strict Build & CI Ready:** `Directory.Build.props` (`TreatWarningsAsErrors`), `.editorconfig`, multi-environment config (`appsettings.staging.json`), and a ready-to-use GitHub Actions template in `docs/ci.sample.yml` (copy to `.github/workflows/ci.yml` to enable).

## Quick Start

```bash
# 1. Build (warnings treated as errors)
dotnet build

# 2. Install Playwright browser (first time only)
./scripts/install-browsers.sh chromium

# 3. Run all tests in parallel
dotnet test

# 4. Open generated HTML Test Execution Report (macOS)
open TestArtifacts/reports/test-report.html

# 5. Open Framework Architecture & Guideline Docs (macOS)
open docs/framework-guide.html
```

## Common Test Commands

```bash
# Run visibly in headed mode with slow motion
HEADLESS=false SLOW_MO=200 dotnet test

# Run on Firefox or WebKit
./scripts/install-browsers.sh firefox
BROWSER=firefox dotnet test

# Filter by category
dotnet test --filter "Category=Smoke"
dotnet test --filter "Category=E2E"
dotnet test --filter "Category=Performance"

# Use environment-specific config (appsettings.staging.json)
TEST_ENV=staging dotnet test
```
