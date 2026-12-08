using CSharpAuto.Framework.Config;
using CSharpAuto.Framework.Utils;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Pages.SauceDemo;

/// <summary>
/// Lazy-initialized entry point for all SauceDemo Page Objects and page-level utilities.
/// </summary>
public sealed class SauceDemoApp
{
    private readonly Lazy<LoginPage> _login;
    private readonly Lazy<InventoryPage> _inventory;
    private readonly Lazy<CartPage> _cart;
    private readonly Lazy<CheckoutStepOnePage> _checkoutStepOne;
    private readonly Lazy<CheckoutStepTwoPage> _checkoutStepTwo;
    private readonly Lazy<CheckoutCompletePage> _checkoutComplete;
    private readonly Lazy<NetworkInterceptor> _network;

    public SauceDemoApp(IPage page, TestSettings settings)
    {
        _login = new(() => new LoginPage(page, settings));
        _inventory = new(() => new InventoryPage(page, settings));
        _cart = new(() => new CartPage(page, settings));
        _checkoutStepOne = new(() => new CheckoutStepOnePage(page, settings));
        _checkoutStepTwo = new(() => new CheckoutStepTwoPage(page, settings));
        _checkoutComplete = new(() => new CheckoutCompletePage(page, settings));
        _network = new(() => new NetworkInterceptor(page));
    }

    public LoginPage Login => _login.Value;
    public InventoryPage Inventory => _inventory.Value;
    public CartPage Cart => _cart.Value;
    public CheckoutStepOnePage CheckoutStepOne => _checkoutStepOne.Value;
    public CheckoutStepTwoPage CheckoutStepTwo => _checkoutStepTwo.Value;
    public CheckoutCompletePage CheckoutComplete => _checkoutComplete.Value;
    public NetworkInterceptor Network => _network.Value;
}
