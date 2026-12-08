using Microsoft.Extensions.Configuration;

namespace CSharpAuto.Framework.Config;

public static class ConfigManager
{
    private static readonly Lazy<TestSettings> LazySettings = new(LoadSettings);

    public static TestSettings Settings => LazySettings.Value;

    public static string ActiveEnvironment =>
        Environment.GetEnvironmentVariable("TEST_ENV") ?? "default";

    private static TestSettings LoadSettings()
    {
        var environment = Environment.GetEnvironmentVariable("TEST_ENV");

        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

        if (!string.IsNullOrWhiteSpace(environment))
        {
            builder.AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false);
        }

        builder.AddEnvironmentVariables(prefix: "AUTO_");

        var configuration = builder.Build();
        var settings = new TestSettings();
        configuration.GetSection("TestSettings").Bind(settings);

        ApplyDirectEnvironmentOverrides(settings);
        settings.Validate();
        return settings;
    }

    private static void ApplyDirectEnvironmentOverrides(TestSettings settings)
    {
        if (Environment.GetEnvironmentVariable("BASE_URL") is { Length: > 0 } baseUrl)
        {
            settings.BaseUrl = baseUrl;
        }

        if (Environment.GetEnvironmentVariable("BROWSER") is { Length: > 0 } browser)
        {
            settings.Browser = browser;
        }

        if (bool.TryParse(Environment.GetEnvironmentVariable("HEADLESS"), out var headless))
        {
            settings.Headless = headless;
        }

        if (float.TryParse(Environment.GetEnvironmentVariable("SLOW_MO"), out var slowMo))
        {
            settings.SlowMo = slowMo;
        }

        if (Environment.GetEnvironmentVariable("TRACE_MODE") is { Length: > 0 } traceMode)
        {
            settings.TraceMode = traceMode;
        }

        if (bool.TryParse(Environment.GetEnvironmentVariable("RECORD_VIDEO"), out var recordVideo))
        {
            settings.RecordVideo = recordVideo;
        }

        if (bool.TryParse(Environment.GetEnvironmentVariable("REUSE_BROWSER"), out var reuseBrowser))
        {
            settings.ReuseBrowserPerWorker = reuseBrowser;
        }

        if (bool.TryParse(Environment.GetEnvironmentVariable("GENERATE_HTML_REPORT"), out var generateReport))
        {
            settings.GenerateHtmlReport = generateReport;
        }
    }
}
