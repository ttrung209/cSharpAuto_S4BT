using System.Diagnostics;
using NUnit.Framework;

namespace CSharpAuto.Framework.Reporting;

public sealed record RecordedStep(string Description, double DurationMs, bool Succeeded, string? Error = null);

public sealed class StepLogger
{
    private readonly List<RecordedStep> _steps = [];

    public IReadOnlyList<RecordedStep> Steps => _steps;

    public void Log(string message)
    {
        _steps.Add(new RecordedStep(message, 0, true));
        TestContext.Progress.WriteLine($"  [STEP] {message}");
    }

    public async Task StepAsync(string description, Func<Task> action)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await action();
            sw.Stop();
            _steps.Add(new RecordedStep(description, sw.Elapsed.TotalMilliseconds, true));
            TestContext.Progress.WriteLine($"  [PASS] {description} ({sw.ElapsedMilliseconds} ms)");
        }
        catch (Exception ex)
        {
            sw.Stop();
            _steps.Add(new RecordedStep(description, sw.Elapsed.TotalMilliseconds, false, ex.Message));
            TestContext.Progress.WriteLine($"  [FAIL] {description} ({sw.ElapsedMilliseconds} ms) -> {ex.Message}");
            throw;
        }
    }

    public async Task<T> StepAsync<T>(string description, Func<Task<T>> action)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var result = await action();
            sw.Stop();
            _steps.Add(new RecordedStep(description, sw.Elapsed.TotalMilliseconds, true));
            TestContext.Progress.WriteLine($"  [PASS] {description} ({sw.ElapsedMilliseconds} ms)");
            return result;
        }
        catch (Exception ex)
        {
            sw.Stop();
            _steps.Add(new RecordedStep(description, sw.Elapsed.TotalMilliseconds, false, ex.Message));
            TestContext.Progress.WriteLine($"  [FAIL] {description} ({sw.ElapsedMilliseconds} ms) -> {ex.Message}");
            throw;
        }
    }
}
