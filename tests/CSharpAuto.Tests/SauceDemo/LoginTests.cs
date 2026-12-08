using System.Text.RegularExpressions;
using CSharpAuto.Tests.TestData;
using NUnit.Framework;

namespace CSharpAuto.Tests.SauceDemo;

[TestFixture]
[Parallelizable(ParallelScope.All)]
[Category("Smoke")]
[Category("Login")]
public sealed partial class LoginTests : SauceDemoTestBase
{
    [GeneratedRegex("inventory\\.html$")]
    private static partial Regex InventoryUrlRegex();

    [Test]
    public async Task StandardUser_CanLoginAndLogout()
    {
        var inventoryPage = await LoginAsStandardUserAsync();

        await StepAsync("Verify inventory page is loaded with zero console errors", async () =>
        {
            await inventoryPage.ExpectUrlAsync(InventoryUrlRegex());
            await inventoryPage.ExpectTextAsync(inventoryPage.PageTitle, "Products");
            Assert.That(ConsoleErrors, Is.Empty);
        });

        await StepAsync("Log out and verify login form is visible again", async () =>
        {
            var loginPage = await inventoryPage.LogoutAsync();
            await loginPage.ExpectVisibleAsync(loginPage.LoginButton);
        });
    }

    [Test]
    public async Task LockedOutUser_SeesLockedOutErrorMessage()
    {
        await StepAsync("Attempt login with locked_out_user", async () =>
        {
            await App.Login.OpenAsync();
            await App.Login.LoginAsync(SauceDemoUsers.LockedOutUser, SauceDemoUsers.DefaultPassword);
        });

        await StepAsync("Verify locked out error banner is displayed", async () =>
        {
            await App.Login.ExpectContainsTextAsync(
                App.Login.ErrorMessage,
                "Sorry, this user has been locked out.");
        });
    }

    [TestCase("", SauceDemoUsers.DefaultPassword, "Username is required")]
    [TestCase(SauceDemoUsers.StandardUser, "", "Password is required")]
    [TestCase("invalid_user", "wrong_pass", "Username and password do not match")]
    public async Task InvalidCredentials_ShowsExpectedValidationError(
        string username,
        string password,
        string expectedError)
    {
        await StepAsync($"Submit invalid login (user='{username}')", async () =>
        {
            await App.Login.OpenAsync();
            await App.Login.LoginAsync(username, password);
        });

        await StepAsync($"Verify validation error contains '{expectedError}'", async () =>
        {
            await App.Login.ExpectContainsTextAsync(App.Login.ErrorMessage, expectedError);
        });
    }
}
