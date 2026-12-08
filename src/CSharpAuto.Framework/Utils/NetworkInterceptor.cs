using System.Text.Json;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Utils;

/// <summary>
/// Network interception utility for mocking APIs, blocking non-essential assets, and capturing HTTP traffic.
/// </summary>
public sealed class NetworkInterceptor
{
    private readonly IPage _page;

    public NetworkInterceptor(IPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    public Task BlockResourcesAsync(params string[] resourceTypes)
    {
        var blocked = new HashSet<string>(resourceTypes, StringComparer.OrdinalIgnoreCase);
        return _page.RouteAsync("**/*", async route =>
        {
            if (blocked.Contains(route.Request.ResourceType))
            {
                await route.AbortAsync();
            }
            else
            {
                await route.ContinueAsync();
            }
        });
    }

    public Task MockJsonAsync<T>(string urlPattern, T payload, int statusCode = 200)
    {
        var json = JsonSerializer.Serialize(payload);
        return _page.RouteAsync(urlPattern, route => route.FulfillAsync(new RouteFulfillOptions
        {
            Status = statusCode,
            ContentType = "application/json",
            Body = json
        }));
    }

    public Task FailRequestAsync(string urlPattern, string errorCode = "failed") =>
        _page.RouteAsync(urlPattern, route => route.AbortAsync(errorCode));

    public IReadOnlyList<IRequest> CaptureRequests(string urlSubstring)
    {
        var captured = new List<IRequest>();
        _page.Request += (_, request) =>
        {
            if (request.Url.Contains(urlSubstring, StringComparison.OrdinalIgnoreCase))
            {
                captured.Add(request);
            }
        };
        return captured;
    }
}
