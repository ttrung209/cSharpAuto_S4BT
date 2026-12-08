using CSharpAuto.Framework.Config;

namespace CSharpAuto.Framework.Utils;

public static class ArtifactHelper
{
    public static string GetArtifactsRoot(TestSettings settings)
    {
        string root;
        if (Path.IsPathRooted(settings.ArtifactsDir))
        {
            root = settings.ArtifactsDir;
        }
        else
        {
            var solutionRoot = FindSolutionRoot(AppContext.BaseDirectory) ?? AppContext.BaseDirectory;
            root = Path.Combine(solutionRoot, settings.ArtifactsDir);
        }

        Directory.CreateDirectory(root);
        return root;
    }

    public static string GetScreenshotPath(TestSettings settings, string testName)
    {
        var dir = Path.Combine(GetArtifactsRoot(settings), "screenshots");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, $"{SanitizeFileName(testName)}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.png");
    }

    public static string GetTracePath(TestSettings settings, string testName)
    {
        var dir = Path.Combine(GetArtifactsRoot(settings), "traces");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, $"{SanitizeFileName(testName)}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.zip");
    }

    public static string GetVideoDirectory(TestSettings settings)
    {
        var dir = Path.Combine(GetArtifactsRoot(settings), "videos");
        Directory.CreateDirectory(dir);
        return dir;
    }

    public static string GetStorageStatePath(TestSettings settings, string profileName)
    {
        var dir = Path.Combine(GetArtifactsRoot(settings), "auth");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, $"{SanitizeFileName(profileName)}.json");
    }

    public static string GetReportPath(TestSettings settings, string fileName = "test-report.html")
    {
        var dir = Path.Combine(GetArtifactsRoot(settings), "reports");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, fileName);
    }

    public static string SanitizeFileName(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(c => invalidChars.Contains(c) || c is ' ' or '"' or '(' or ')' ? '_' : c).ToArray());
        return cleaned.Length > 100 ? cleaned[..100] : cleaned;
    }

    private static string? FindSolutionRoot(string startDir)
    {
        var current = new DirectoryInfo(startDir);
        while (current is not null)
        {
            if (current.GetFiles("*.sln").Length > 0)
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return null;
    }
}
