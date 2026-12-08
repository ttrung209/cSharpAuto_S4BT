using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Drivers;

public static class BrowserFactory
{
    public static async Task<IBrowser> CreateBrowserAsync(IPlaywright playwright, TestSettings settings)
    {
        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = settings.Headless,
            SlowMo = settings.SlowMo > 0 ? settings.SlowMo : null
        };

        return settings.Browser.Trim().ToLowerInvariant() switch
        {
            "chromium" or "chrome" => await playwright.Chromium.LaunchAsync(launchOptions),
            "firefox" => await playwright.Firefox.LaunchAsync(launchOptions),
            "webkit" or "safari" => await playwright.Webkit.LaunchAsync(launchOptions),
            _ => throw new ArgumentException(
                $"Unsupported browser '{settings.Browser}'. Supported values: chromium, firefox, webkit.")
        };
    }

    public static async Task<IBrowserContext> CreateContextAsync(
        IBrowser browser,
        TestSettings settings,
        string? videoDirectory = null,
        string? storageStatePath = null)
    {
        var contextOptions = new BrowserNewContextOptions
        {
            BaseURL = settings.BaseUrl,
            ViewportSize = new ViewportSize
            {
                Width = settings.ViewportWidth,
                Height = settings.ViewportHeight
            },
            IgnoreHTTPSErrors = true
        };

        if (!string.IsNullOrWhiteSpace(storageStatePath) && File.Exists(storageStatePath))
        {
            contextOptions.StorageStatePath = storageStatePath;
        }

        if (settings.RecordVideo && !string.IsNullOrWhiteSpace(videoDirectory))
        {
            Directory.CreateDirectory(videoDirectory);
            contextOptions.RecordVideoDir = videoDirectory;
            contextOptions.RecordVideoSize = new RecordVideoSize
            {
                Width = settings.ViewportWidth,
                Height = settings.ViewportHeight
            };
        }

        var context = await browser.NewContextAsync(contextOptions);
        context.SetDefaultTimeout(settings.DefaultTimeoutMs);
        context.SetDefaultNavigationTimeout(settings.NavigationTimeoutMs);
        return context;
    }
}
