using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

public sealed class CheckoutStepOnePage : BasePage
{
    public ILocator FirstNameInput => Page.Locator("[data-test='firstName']");
    public ILocator LastNameInput => Page.Locator("[data-test='lastName']");
    public ILocator PostalCodeInput => Page.Locator("[data-test='postalCode']");
    public ILocator ContinueButton => Page.Locator("[data-test='continue']");
    public ILocator ErrorMessage => Page.Locator("[data-test='error']");

    public CheckoutStepOnePage(IPage page, TestSettings? settings = null) : base(page, settings)
    {
    }

    public async Task WaitUntilLoadedAsync()
    {
        await WaitForVisibleAsync(FirstNameInput);
    }

    public async Task FillShippingInfoAsync(string firstName, string lastName, string postalCode)
    {
        await FillAsync(FirstNameInput, firstName);
        await FillAsync(LastNameInput, lastName);
        await FillAsync(PostalCodeInput, postalCode);
    }

    public async Task<CheckoutStepTwoPage> ContinueToOverviewAsync(string firstName, string lastName, string postalCode)
    {
        await FillShippingInfoAsync(firstName, lastName, postalCode);
        await ClickAsync(ContinueButton);
        var stepTwoPage = new CheckoutStepTwoPage(Page, Settings);
        await stepTwoPage.WaitUntilLoadedAsync();
        return stepTwoPage;
    }

    public async Task ClickContinueAsync() => await ClickAsync(ContinueButton);

    public Task<string> GetErrorMessageAsync() => GetTextAsync(ErrorMessage);
}
