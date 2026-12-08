using Microsoft.Playwright;

namespace CSharpAuto.Framework.Utils;

/// <summary>
/// Explicit Playwright wait helpers for network synchronization and dynamic state conditions.
/// </summary>
public static class WaitHelper
{
    public static Task<IResponse> WaitForApiResponseAsync(
        IPage page,
        string urlSubstring,
        int expectedStatus = 200,
        float? timeoutMs = null)
    {
        return page.WaitForResponseAsync(
            response => response.Url.Contains(urlSubstring, StringComparison.OrdinalIgnoreCase)
                        && response.Status == expectedStatus,
            new PageWaitForResponseOptions { Timeout = timeoutMs });
    }

    public static async Task<IResponse> TriggerAndWaitForResponseAsync(
        IPage page,
        Func<Task> triggerAction,
        string urlSubstring,
        int expectedStatus = 200,
        float? timeoutMs = null)
    {
        var responseTask = WaitForApiResponseAsync(page, urlSubstring, expectedStatus, timeoutMs);
        await triggerAction();
        return await responseTask;
    }

    public static async Task WaitUntilAsync(
        Func<Task<bool>> condition,
        TimeSpan timeout,
        TimeSpan? pollInterval = null,
        string? failureMessage = null)
    {
        var interval = pollInterval ?? TimeSpan.FromMilliseconds(150);
        var deadline = DateTime.UtcNow + timeout;

        while (DateTime.UtcNow < deadline)
        {
            if (await condition())
            {
                return;
            }

            await Task.Delay(interval);
        }

        throw new TimeoutException(
            failureMessage ?? $"Condition was not satisfied within {timeout.TotalSeconds:F1}s.");
    }

    public static Task WaitForNetworkIdleAsync(IPage page, float? timeoutMs = null) =>
        page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions { Timeout = timeoutMs });
}
