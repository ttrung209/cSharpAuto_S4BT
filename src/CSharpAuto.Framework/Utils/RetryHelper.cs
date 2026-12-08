namespace CSharpAuto.Framework.Utils;

/// <summary>
/// Exponential-backoff retry helper for transient external operations (API polling, eventual consistency).
/// Prefer Playwright's built-in locator auto-waiting for standard UI interactions.
/// </summary>
public static class RetryHelper
{
    public static async Task<T> ExecuteAsync<T>(
        Func<Task<T>> action,
        int maxAttempts = 3,
        int initialDelayMs = 250,
        double backoffFactor = 2.0,
        Func<Exception, bool>? shouldRetry = null,
        CancellationToken cancellationToken = default)
    {
        if (maxAttempts < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts), "maxAttempts must be at least 1.");
        }

        Exception? lastException = null;
        var delayMs = initialDelayMs;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return await action();
            }
            catch (Exception ex) when (attempt < maxAttempts && (shouldRetry is null || shouldRetry(ex)))
            {
                lastException = ex;
                await Task.Delay(delayMs, cancellationToken);
                delayMs = (int)Math.Round(delayMs * backoffFactor);
            }
        }

        throw lastException ?? new InvalidOperationException("Retry execution failed unexpectedly.");
    }

    public static Task ExecuteAsync(
        Func<Task> action,
        int maxAttempts = 3,
        int initialDelayMs = 250,
        double backoffFactor = 2.0,
        Func<Exception, bool>? shouldRetry = null,
        CancellationToken cancellationToken = default)
    {
        return ExecuteAsync(async () =>
        {
            await action();
            return true;
        }, maxAttempts, initialDelayMs, backoffFactor, shouldRetry, cancellationToken);
    }
}
