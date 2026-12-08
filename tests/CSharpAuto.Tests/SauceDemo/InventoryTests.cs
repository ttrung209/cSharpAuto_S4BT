using NUnit.Framework;

namespace CSharpAuto.Tests.SauceDemo;

[TestFixture]
[Parallelizable(ParallelScope.All)]
[Category("Inventory")]
public sealed class InventoryTests : SauceDemoTestBase
{
    [Test]
    public async Task SortByPriceLowToHigh_OrdersProductsAscending()
    {
        var inventoryPage = await LoginAsStandardUserAsync();

        await StepAsync("Sort products by Price (low to high)", () => inventoryPage.SortByAsync("lohi"));

        await StepAsync("Verify prices are ordered ascending", async () =>
        {
            var prices = await inventoryPage.GetProductPricesAsync();
            Assert.That(prices, Has.Count.GreaterThan(0));
            Assert.That(prices, Is.Ordered.Ascending);
        });
    }

    [Test]
    public async Task SortByNameZToA_OrdersProductsDescending()
    {
        var inventoryPage = await LoginAsStandardUserAsync();

        await StepAsync("Sort products by Name (Z to A)", () => inventoryPage.SortByAsync("za"));

        await StepAsync("Verify product names are ordered descending", async () =>
        {
            var names = await inventoryPage.GetProductNamesAsync();
            Assert.That(names, Has.Count.GreaterThan(0));
            Assert.That(names, Is.Ordered.Descending);
        });
    }

    [Test]
    public async Task AddAndRemoveProducts_UpdatesCartBadgeCount()
    {
        var inventoryPage = await LoginAsStandardUserAsync();

        await StepAsync("Add two products to cart", async () =>
        {
            await inventoryPage.AddProductToCartAsync("Sauce Labs Backpack");
            await inventoryPage.AddProductToCartAsync("Sauce Labs Bike Light");
            await inventoryPage.ExpectTextAsync(inventoryPage.CartBadge, "2");
        });

        await StepAsync("Remove one product and verify badge decrements to 1", async () =>
        {
            await inventoryPage.RemoveProductFromCartAsync("Sauce Labs Backpack");
            await inventoryPage.ExpectTextAsync(inventoryPage.CartBadge, "1");
        });
    }

    [Test]
    [Category("Performance")]
    public async Task BlockingImagesViaNetworkInterceptor_StillLoadsInventoryFlow()
    {
        await StepAsync("Block image assets via NetworkInterceptor", () => App.Network.BlockResourcesAsync("image"));

        var inventoryPage = await LoginAsStandardUserAsync();

        await StepAsync("Verify all 6 products render and can be added to cart", async () =>
        {
            await inventoryPage.ExpectCountAsync(inventoryPage.InventoryItems, 6);
            await inventoryPage.AddProductToCartAsync("Sauce Labs Onesie");
            await inventoryPage.ExpectTextAsync(inventoryPage.CartBadge, "1");
        });
    }
}
