namespace CSharpAuto.Framework.Utils;

public sealed record ShippingProfile(string FirstName, string LastName, string PostalCode, string Email);

/// <summary>
/// Lightweight dynamic test data factory for generating unique, collision-free test inputs.
/// </summary>
public static class TestDataFactory
{
    private static readonly string[] FirstNames = ["Ada", "Grace", "Alan", "Linus", "Margaret", "Ken", "Barbara", "Donald"];
    private static readonly string[] LastNames = ["Lovelace", "Hopper", "Turing", "Torvalds", "Hamilton", "Thompson", "Liskov", "Knuth"];

    public static string UniqueId(int length = 8) =>
        Guid.NewGuid().ToString("N")[..Math.Clamp(length, 4, 32)];

    public static string UniqueEmail(string prefix = "qa.user", string domain = "example.test") =>
        $"{prefix}.{UniqueId()}@{domain}";

    public static ShippingProfile CreateShippingProfile()
    {
        var first = FirstNames[Random.Shared.Next(FirstNames.Length)];
        var last = LastNames[Random.Shared.Next(LastNames.Length)];
        var postal = Random.Shared.Next(10000, 99999).ToString();
        var email = UniqueEmail($"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}");
        return new ShippingProfile(first, last, postal, email);
    }
}
