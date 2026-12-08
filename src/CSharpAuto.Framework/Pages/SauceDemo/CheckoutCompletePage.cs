using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

public sealed class CheckoutCompletePage : BasePage
{
    public ILocator CompleteHeader => Page.Locator("[data-test='complete-header']");
    public ILocator CompleteText => Page.Locator("[data-test='complete-text']");
    public ILocator BackHomeButton => Page.Locator("[data-test='back-to-products']");

    public CheckoutCompletePage(IPage page, TestSettings? settings = null) : base(page, settings)
    {
    }

    public async Task WaitUntilLoadedAsync()
    {
        await WaitForVisibleAsync(CompleteHeader);
    }

    public Task<string> GetHeaderTextAsync() => GetTextAsync(CompleteHeader);

    public async Task<InventoryPage> BackToProductsAsync()
    {
        await ClickAsync(BackHomeButton);
        var inventoryPage = new InventoryPage(Page, Settings);
        await inventoryPage.WaitUntilLoadedAsync();
        return inventoryPage;
    }
}
