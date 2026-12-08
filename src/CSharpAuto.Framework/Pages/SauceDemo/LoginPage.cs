using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

public sealed class LoginPage : BasePage
{
    public ILocator UsernameInput => Page.Locator("[data-test='username']");
    public ILocator PasswordInput => Page.Locator("[data-test='password']");
    public ILocator LoginButton => Page.Locator("[data-test='login-button']");
    public ILocator ErrorMessage => Page.Locator("[data-test='error']");

    public LoginPage(IPage page, TestSettings? settings = null) : base(page, settings)
    {
    }

    public async Task<LoginPage> OpenAsync()
    {
        await NavigateAsync("/");
        await WaitForVisibleAsync(LoginButton);
        return this;
    }

    public async Task LoginAsync(string username, string password)
    {
        await FillAsync(UsernameInput, username);
        await FillAsync(PasswordInput, password);
        await ClickAsync(LoginButton);
    }

    public async Task<InventoryPage> LoginAsStandardUserAsync(string username, string password)
    {
        await LoginAsync(username, password);
        var inventoryPage = new InventoryPage(Page, Settings);
        await inventoryPage.WaitUntilLoadedAsync();
        return inventoryPage;
    }

    public Task<string> GetErrorMessageAsync() => GetTextAsync(ErrorMessage);
}
