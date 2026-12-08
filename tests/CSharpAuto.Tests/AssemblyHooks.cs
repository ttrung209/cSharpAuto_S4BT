using CSharpAuto.Framework.Config;
using CSharpAuto.Framework.Drivers;
using CSharpAuto.Framework.Reporting;
using NUnit.Framework;

namespace CSharpAuto.Tests;

[SetUpFixture]
public sealed class AssemblyHooks
{
    [OneTimeTearDown]
    public async Task GlobalTearDownAsync()
    {
        await BrowserPool.DisposeAllAsync();

        var settings = ConfigManager.Settings;
        if (settings.GenerateHtmlReport)
        {
            var reportPath = HtmlReportGenerator.Generate(settings);
            TestContext.Progress.WriteLine($"HTML Test Report generated: {reportPath}");
        }
    }
}
