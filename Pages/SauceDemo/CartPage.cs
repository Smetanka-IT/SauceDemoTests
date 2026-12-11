using Microsoft.Playwright;

namespace SauceDemoTests.Pages.SauceDemo;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page) => _page = page;

    public ILocator CartTitle => _page.GetByText("Your Cart", new() { Exact = true });

    public ILocator CartItemNames => _page.Locator("[data-test='inventory-item-name']");
}