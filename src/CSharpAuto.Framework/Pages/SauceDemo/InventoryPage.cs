using System.Globalization;
using CSharpAuto.Framework.Base;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

public sealed class InventoryPage : BasePage
{
    public ILocator PageTitle => Page.Locator("[data-test='title']");
    public ILocator InventoryItems => Page.Locator("[data-test='inventory-item']");
    public ILocator SortDropdown => Page.Locator("[data-test='product-sort-container']");
    public ILocator CartLink => Page.Locator("[data-test='shopping-cart-link']");
    public ILocator CartBadge => Page.Locator("[data-test='shopping-cart-badge']");
    public ILocator MenuButton => Page.Locator("#react-burger-menu-btn");
    public ILocator LogoutLink => Page.Locator("[data-test='logout-sidebar-link']");

    public InventoryPage(IPage page, TestSettings? settings = null) : base(page, settings)
    {
    }

    public async Task WaitUntilLoadedAsync()
    {
        await WaitForVisibleAsync(PageTitle);
    }

    public ILocator GetItemCard(string productName) =>
        InventoryItems.Filter(new LocatorFilterOptions { HasText = productName });

    public async Task AddProductToCartAsync(string productName)
    {
        var addButton = GetItemCard(productName).GetByRole(AriaRole.Button, new() { Name = "Add to cart" });
        await ClickAsync(addButton);
    }

    public async Task RemoveProductFromCartAsync(string productName)
    {
        var removeButton = GetItemCard(productName).GetByRole(AriaRole.Button, new() { Name = "Remove" });
        await ClickAsync(removeButton);
    }

    public async Task<int> GetCartItemCountAsync()
    {
        if (!await IsVisibleAsync(CartBadge))
        {
            return 0;
        }

        var text = await GetTextAsync(CartBadge);
        return int.Parse(text.Trim(), CultureInfo.InvariantCulture);
    }

    public async Task SortByAsync(string optionValue)
    {
        await SortDropdown.SelectOptionAsync(optionValue);
    }

    public async Task<IReadOnlyList<string>> GetProductNamesAsync()
    {
        var names = await Page.Locator("[data-test='inventory-item-name']").AllInnerTextsAsync();
        return names.Select(n => n.Trim()).ToList();
    }

    public async Task<IReadOnlyList<decimal>> GetProductPricesAsync()
    {
        var priceTexts = await Page.Locator("[data-test='inventory-item-price']").AllInnerTextsAsync();
        return priceTexts
            .Select(p => decimal.Parse(p.Trim().TrimStart('$'), CultureInfo.InvariantCulture))
            .ToList();
    }

    public async Task<CartPage> OpenCartAsync()
    {
        await ClickAsync(CartLink);
        var cartPage = new CartPage(Page, Settings);
        await cartPage.WaitUntilLoadedAsync();
        return cartPage;
    }

    public async Task<LoginPage> LogoutAsync()
    {
        await ClickAsync(MenuButton);
        await WaitForVisibleAsync(LogoutLink);
        await ClickAsync(LogoutLink);
        var loginPage = new LoginPage(Page, Settings);
        await WaitForVisibleAsync(loginPage.LoginButton);
        return loginPage;
    }
}
