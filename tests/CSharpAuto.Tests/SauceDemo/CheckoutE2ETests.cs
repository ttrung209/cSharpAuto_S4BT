using CSharpAuto.Framework.Utils;
using NUnit.Framework;

namespace CSharpAuto.Tests.SauceDemo;

[TestFixture]
[Parallelizable(ParallelScope.All)]
[Category("E2E")]
[Category("Checkout")]
public sealed class CheckoutE2ETests : SauceDemoTestBase
{
    [Test]
    public async Task StandardUser_CanCompleteFullPurchaseFlow()
    {
        const string product1 = "Sauce Labs Backpack";
        const string product2 = "Sauce Labs Fleece Jacket";
        var shipping = TestDataFactory.CreateShippingProfile();

        var inventoryPage = await LoginAsStandardUserAsync();

        await StepAsync("Add two products to the cart", async () =>
        {
            await inventoryPage.AddProductToCartAsync(product1);
            await inventoryPage.AddProductToCartAsync(product2);
            await inventoryPage.ExpectTextAsync(inventoryPage.CartBadge, "2");
        });

        var cartPage = await StepAsync("Open cart and verify selected items", async () =>
        {
            var cart = await inventoryPage.OpenCartAsync();
            var cartItems = await cart.GetItemNamesAsync();
            Assert.That(cartItems, Is.EquivalentTo(new[] { product1, product2 }));
            return cart;
        });

        var stepTwoPage = await StepAsync(
            $"Proceed to checkout and submit shipping info ({shipping.FirstName} {shipping.LastName})",
            async () =>
            {
                var stepOne = await cartPage.ProceedToCheckoutAsync();
                return await stepOne.ContinueToOverviewAsync(
                    shipping.FirstName,
                    shipping.LastName,
                    shipping.PostalCode);
            });

        await StepAsync("Verify order summary and complete purchase", async () =>
        {
            var summaryItems = await stepTwoPage.GetSummaryItemNamesAsync();
            Assert.That(summaryItems, Is.EquivalentTo(new[] { product1, product2 }));
            await stepTwoPage.ExpectContainsTextAsync(stepTwoPage.TotalLabel, "Total: $");

            var completePage = await stepTwoPage.FinishOrderAsync();
            await completePage.ExpectTextAsync(completePage.CompleteHeader, "Thank you for your order!");
        });
    }

    [Test]
    public async Task CheckoutStepOne_MissingFirstName_ShowsValidationError()
    {
        var inventoryPage = await LoginAsStandardUserAsync();

        var stepOnePage = await StepAsync("Add item and navigate to Checkout Step One", async () =>
        {
            await inventoryPage.AddProductToCartAsync("Sauce Labs Backpack");
            var cartPage = await inventoryPage.OpenCartAsync();
            return await cartPage.ProceedToCheckoutAsync();
        });

        await StepAsync("Submit empty form and verify First Name error", async () =>
        {
            await stepOnePage.ClickContinueAsync();
            await stepOnePage.ExpectContainsTextAsync(stepOnePage.ErrorMessage, "First Name is required");
        });
    }
}
