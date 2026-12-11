namespace SauceDemoTests.Tests.SauceDemo;

public class InventoryTests : SauceDemoBaseTests
{
    [Test]
    public async Task Should_Add_Item_To_Cart()
    {
        await LoginWithValidCredentialsAsync();
        await _inventoryPage.ClickAddToCartButtonAsync("Sauce Labs Backpack");
        await _inventoryPage.ClickGoToCartButtonAsync();
        await Expect(_cartPage.CartTitle).ToHaveTextAsync("Your Cart");
        await Expect(_cartPage.CartItemNames).ToHaveTextAsync("Sauce Labs Backpack");
    }
}