using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

public sealed class CheckoutStepTwoPage : BasePage
{
    public ILocator PageTitle => Page.Locator("[data-test='title']");
    public ILocator SubtotalLabel => Page.Locator("[data-test='subtotal-label']");
    public ILocator TaxLabel => Page.Locator("[data-test='tax-label']");
    public ILocator TotalLabel => Page.Locator("[data-test='total-label']");
    public ILocator FinishButton => Page.Locator("[data-test='finish']");

    public CheckoutStepTwoPage(IPage page, TestSettings? settings = null) : base(page, settings)
    {
    }

    public async Task WaitUntilLoadedAsync()
    {
        await WaitForVisibleAsync(FinishButton);
    }

    public async Task<IReadOnlyList<string>> GetSummaryItemNamesAsync()
    {
        var names = await Page.Locator("[data-test='inventory-item-name']").AllInnerTextsAsync();
        return names.Select(n => n.Trim()).ToList();
    }

    public Task<string> GetTotalTextAsync() => GetTextAsync(TotalLabel);

    public async Task<CheckoutCompletePage> FinishOrderAsync()
    {
        await ClickAsync(FinishButton);
        var completePage = new CheckoutCompletePage(Page, Settings);
        await completePage.WaitUntilLoadedAsync();
        return completePage;
    }
}
