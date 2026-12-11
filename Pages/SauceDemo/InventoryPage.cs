using Microsoft.Playwright;
using SauceDemoTests.Support;

namespace SauceDemoTests.Pages.SauceDemo;

public class InventoryPage
{
    private readonly IPage _page;

    public InventoryPage(IPage page) => _page = page;

    public ILocator InventoryTitle => _page.GetByText("Products", new() { Exact = true });

    public ILocator InventoryItems => _page.Locator("[data-test='inventory-item']");

    public ILocator GoToCartButton => _page.Locator("[data-test='shopping-cart-link']");

    public async Task ClickAddToCartButtonAsync(string itemName)
    {
        TestLog.Step($"Adding '{itemName}' to the cart");
        var item = InventoryItems.Filter(new() { HasText = itemName });
        await item.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();
    }

    public async Task ClickGoToCartButtonAsync()
    {
        TestLog.Step("Opening the cart");
        await GoToCartButton.ClickAsync();
    }

    public async Task ClickRemoveButtonAsync(string itemName)
    {
        TestLog.Step($"Removing '{itemName}' from the cart");
        var item = InventoryItems.Filter(new() { HasText = itemName });
        await item.GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();
    }
}
