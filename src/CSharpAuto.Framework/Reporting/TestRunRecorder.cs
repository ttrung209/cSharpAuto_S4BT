using System.Collections.Concurrent;

namespace CSharpAuto.Framework.Reporting;

public sealed record TestExecutionRecord(
    string TestName,
    string FullName,
    string FixtureName,
    IReadOnlyList<string> Categories,
    string Status,
    double DurationMs,
    string Browser,
    string? ErrorMessage,
    string? StackTrace,
    string? ScreenshotPath,
    string? TracePath,
    IReadOnlyList<string> ConsoleErrors,
    IReadOnlyList<RecordedStep> Steps,
    DateTime CompletedUtc);

public static class TestRunRecorder
{
    private static readonly ConcurrentBag<TestExecutionRecord> Records = [];
    public static DateTime RunStartedUtc { get; } = DateTime.UtcNow;

    public static void Record(TestExecutionRecord record) => Records.Add(record);

    public static IReadOnlyList<TestExecutionRecord> GetSnapshot() =>
        Records.OrderBy(r => r.FixtureName).ThenBy(r => r.TestName).ToList();
}
