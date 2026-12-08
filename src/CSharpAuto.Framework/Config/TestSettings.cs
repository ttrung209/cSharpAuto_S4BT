namespace CSharpAuto.Framework.Config;

public sealed class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com";
    public string Browser { get; set; } = "chromium";
    public bool Headless { get; set; } = true;
    public float SlowMo { get; set; } = 0;
    public float DefaultTimeoutMs { get; set; } = 15000;
    public float NavigationTimeoutMs { get; set; } = 30000;
    public int ViewportWidth { get; set; } = 1440;
    public int ViewportHeight { get; set; } = 900;

    /// <summary>
    /// Trace recording mode: "Off", "OnFailure", or "Always".
    /// </summary>
    public string TraceMode { get; set; } = "OnFailure";

    public bool ScreenshotOnFailure { get; set; } = true;
    public bool RecordVideo { get; set; } = false;
    public bool ReuseBrowserPerWorker { get; set; } = true;
    public bool CaptureConsoleErrors { get; set; } = true;
    public bool GenerateHtmlReport { get; set; } = true;
    public string ArtifactsDir { get; set; } = "TestArtifacts";

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(BaseUrl) || !Uri.TryCreate(BaseUrl, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException($"Invalid BaseUrl '{BaseUrl}'. Expected an absolute HTTP/HTTPS URL.");
        }

        var supportedBrowsers = new[] { "chromium", "chrome", "firefox", "webkit", "safari" };
        if (!supportedBrowsers.Contains(Browser.Trim().ToLowerInvariant()))
        {
            throw new InvalidOperationException(
                $"Unsupported Browser '{Browser}'. Supported values: chromium, firefox, webkit.");
        }

        var supportedTraceModes = new[] { "off", "onfailure", "always" };
        if (!supportedTraceModes.Contains(TraceMode.Trim().ToLowerInvariant()))
        {
            throw new InvalidOperationException(
                $"Unsupported TraceMode '{TraceMode}'. Supported values: Off, OnFailure, Always.");
        }

        if (DefaultTimeoutMs <= 0 || NavigationTimeoutMs <= 0)
        {
            throw new InvalidOperationException("Timeouts must be positive values.");
        }

        if (ViewportWidth <= 0 || ViewportHeight <= 0)
        {
            throw new InvalidOperationException("Viewport dimensions must be positive integers.");
        }
    }
}
