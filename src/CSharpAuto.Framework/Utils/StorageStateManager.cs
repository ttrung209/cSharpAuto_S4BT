using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Utils;

/// <summary>
/// Persists and reuses authenticated Playwright browser storage states (cookies + localStorage).
/// </summary>
public static class StorageStateManager
{
    public static async Task<string> SaveAsync(
        IBrowserContext context,
        TestSettings settings,
        string profileName)
    {
        var path = ArtifactHelper.GetStorageStatePath(settings, profileName);
        await context.StorageStateAsync(new BrowserContextStorageStateOptions
        {
            Path = path
        });
        return path;
    }

    public static string? TryGetExisting(TestSettings settings, string profileName)
    {
        var path = ArtifactHelper.GetStorageStatePath(settings, profileName);
        return File.Exists(path) ? path : null;
    }

    public static void Clear(TestSettings settings, string profileName)
    {
        var path = ArtifactHelper.GetStorageStatePath(settings, profileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
