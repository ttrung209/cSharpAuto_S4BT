using System.Collections.Concurrent;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Drivers;

/// <summary>
/// Thread-safe lease pool for Playwright browser processes.
/// Each parallel test checks out exclusive ownership of one browser instance,
/// creates an isolated IBrowserContext, and returns the browser upon teardown.
/// </summary>
public static class BrowserPool
{
    private static readonly ConcurrentBag<BrowserLease> Available = [];

    public static async Task<BrowserLease> AcquireAsync(TestSettings settings)
    {
        if (settings.ReuseBrowserPerWorker)
        {
            while (Available.TryTake(out var existing))
            {
                if (existing.Browser.IsConnected)
                {
                    return existing;
                }

                await existing.DisposeAsync();
            }
        }

        var playwright = await Playwright.CreateAsync();
        try
        {
            var browser = await BrowserFactory.CreateBrowserAsync(playwright, settings);
            return new BrowserLease(playwright, browser);
        }
        catch
        {
            playwright.Dispose();
            throw;
        }
    }

    public static async Task ReleaseAsync(BrowserLease? lease, TestSettings settings)
    {
        if (lease is null)
        {
            return;
        }

        if (settings.ReuseBrowserPerWorker && lease.Browser.IsConnected)
        {
            Available.Add(lease);
        }
        else
        {
            await lease.DisposeAsync();
        }
    }

    public static async Task DisposeAllAsync()
    {
        while (Available.TryTake(out var lease))
        {
            await lease.DisposeAsync();
        }
    }
}

public sealed class BrowserLease : IAsyncDisposable
{
    public IPlaywright Playwright { get; }
    public IBrowser Browser { get; }

    public BrowserLease(IPlaywright playwright, IBrowser browser)
    {
        Playwright = playwright;
        Browser = browser;
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (Browser.IsConnected)
            {
                await Browser.CloseAsync();
            }
        }
        finally
        {
            Playwright.Dispose();
        }
    }
}
