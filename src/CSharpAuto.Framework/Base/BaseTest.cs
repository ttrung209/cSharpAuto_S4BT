using System.Diagnostics;
using CSharpAuto.Framework.Config;
using CSharpAuto.Framework.Drivers;
using CSharpAuto.Framework.Reporting;
using CSharpAuto.Framework.Utils;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace CSharpAuto.Framework.Base;

[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class BaseTest
{
    protected TestSettings Settings { get; private set; } = null!;
    protected IBrowser Browser => _browserLease.Browser;
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;
    protected StepLogger Steps { get; private set; } = null!;
    protected IReadOnlyList<string> ConsoleErrors => _consoleErrors;

    private BrowserLease _browserLease = null!;
    private readonly List<string> _consoleErrors = [];
    private Stopwatch _stopwatch = null!;
    private bool _tracingStarted;

    /// <summary>
    /// Override in a test fixture to inject a pre-saved Playwright storage state JSON file.
    /// </summary>
    protected virtual string? StorageStatePath => null;

    [SetUp]
    public async Task BaseSetUpAsync()
    {
        _stopwatch = Stopwatch.StartNew();
        Settings = ConfigManager.Settings;
        Steps = new StepLogger();

        _browserLease = await BrowserPool.AcquireAsync(Settings);

        var videoDir = Settings.RecordVideo ? ArtifactHelper.GetVideoDirectory(Settings) : null;
        Context = await BrowserFactory.CreateContextAsync(Browser, Settings, videoDir, StorageStatePath);

        if (ShouldRecordTrace())
        {
            await Context.Tracing.StartAsync(new TracingStartOptions
            {
                Title = TestContext.CurrentContext.Test.FullName,
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
            _tracingStarted = true;
        }

        Page = await Context.NewPageAsync();

        if (Settings.CaptureConsoleErrors)
        {
            Page.Console += (_, msg) =>
            {
                if (msg.Type == "error")
                {
                    _consoleErrors.Add($"[console.error] {msg.Text}");
                }
            };

            Page.PageError += (_, error) => _consoleErrors.Add($"[pageerror] {error}");
        }
    }

    [TearDown]
    public async Task BaseTearDownAsync()
    {
        _stopwatch.Stop();

        var test = TestContext.CurrentContext.Test;
        var result = TestContext.CurrentContext.Result;
        var failed = result.Outcome.Status == TestStatus.Failed;
        string? screenshotPath = null;
        string? tracePath = null;

        try
        {
            if (failed && Settings.ScreenshotOnFailure && Page is not null)
            {
                screenshotPath = ArtifactHelper.GetScreenshotPath(Settings, test.Name);
                await Page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = screenshotPath,
                    FullPage = true
                });
                TestContext.AddTestAttachment(screenshotPath, "Failure Screenshot");
            }

            if (_tracingStarted && Context is not null)
            {
                var saveTrace = Settings.TraceMode.Equals("Always", StringComparison.OrdinalIgnoreCase)
                    || (failed && Settings.TraceMode.Equals("OnFailure", StringComparison.OrdinalIgnoreCase));

                if (saveTrace)
                {
                    tracePath = ArtifactHelper.GetTracePath(Settings, test.Name);
                    await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
                    TestContext.AddTestAttachment(tracePath, "Playwright Trace");
                }
                else
                {
                    await Context.Tracing.StopAsync();
                }
            }
        }
        finally
        {
            var categories = test.Properties["Category"]
                .Cast<object>()
                .Select(c => c.ToString() ?? string.Empty)
                .Where(c => c.Length > 0)
                .ToList();

            TestRunRecorder.Record(new TestExecutionRecord(
                TestName: test.Name,
                FullName: test.FullName,
                FixtureName: test.ClassName ?? GetType().Name,
                Categories: categories,
                Status: result.Outcome.Status.ToString(),
                DurationMs: _stopwatch.Elapsed.TotalMilliseconds,
                Browser: Settings.Browser,
                ErrorMessage: failed ? result.Message : null,
                StackTrace: failed ? result.StackTrace : null,
                ScreenshotPath: screenshotPath,
                TracePath: tracePath,
                ConsoleErrors: _consoleErrors.ToList(),
                Steps: Steps.Steps.ToList(),
                CompletedUtc: DateTime.UtcNow));

            if (Page is not null)
            {
                await Page.CloseAsync();
            }

            if (Context is not null)
            {
                await Context.CloseAsync();
            }

            await BrowserPool.ReleaseAsync(_browserLease, Settings);
        }
    }

    protected Task StepAsync(string description, Func<Task> action) => Steps.StepAsync(description, action);

    protected Task<T> StepAsync<T>(string description, Func<Task<T>> action) => Steps.StepAsync(description, action);

    private bool ShouldRecordTrace() =>
        Settings.TraceMode.Equals("Always", StringComparison.OrdinalIgnoreCase)
        || Settings.TraceMode.Equals("OnFailure", StringComparison.OrdinalIgnoreCase);
}
