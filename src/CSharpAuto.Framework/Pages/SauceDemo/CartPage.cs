using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

public sealed class CartPage : BasePage
{
    public ILocator PageTitle => Page.Locator("[data-test='title']");
    public ILocator CartItems => Page.Locator("[data-test='inventory-item']");
    public ILocator CheckoutButton => Page.Locator("[data-test='checkout']");
    public ILocator ContinueShoppingButton => Page.Locator("[data-test='continue-shopping']");

    public CartPage(IPage page, TestSettings? settings = null) : base(page, settings)
    {
    }

    public async Task WaitUntilLoadedAsync()
    {
        await WaitForVisibleAsync(PageTitle);
    }

    public async Task<IReadOnlyList<string>> GetItemNamesAsync()
    {
        var names = await Page.Locator("[data-test='inventory-item-name']").AllInnerTextsAsync();
        return names.Select(n => n.Trim()).ToList();
    }

    public async Task RemoveItemAsync(string productName)
    {
        var removeButton = CartItems
            .Filter(new LocatorFilterOptions { HasText = productName })
            .GetByRole(AriaRole.Button, new() { Name = "Remove" });
        await ClickAsync(removeButton);
    }

    public async Task<CheckoutStepOnePage> ProceedToCheckoutAsync()
    {
        await ClickAsync(CheckoutButton);
        var stepOnePage = new CheckoutStepOnePage(Page, Settings);
        await stepOnePage.WaitUntilLoadedAsync();
        return stepOnePage;
    }
}
