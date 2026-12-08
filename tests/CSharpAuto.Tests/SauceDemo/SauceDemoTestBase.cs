using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Pages.SauceDemo;
using CSharpAuto.Tests.TestData;
using NUnit.Framework;

namespace CSharpAuto.Tests.SauceDemo;

public abstract class SauceDemoTestBase : BaseTest
{
    protected SauceDemoApp App { get; private set; } = null!;

    [SetUp]
    public void InitSauceDemoApp()
    {
        App = new SauceDemoApp(Page, Settings);
    }

    protected Task<InventoryPage> LoginAsStandardUserAsync() =>
        StepAsync("Open SauceDemo and sign in as standard_user", async () =>
        {
            await App.Login.OpenAsync();
            return await App.Login.LoginAsStandardUserAsync(
                SauceDemoUsers.StandardUser,
                SauceDemoUsers.DefaultPassword);
        });
}
