using SauceDemoTests.Pages.SauceDemo;
using SauceDemoTests.Support;

namespace SauceDemoTests.Tests.SauceDemo;

public class SauceDemoBaseTests : PlaywrightTestBase
{
    protected LoginPage _loginPage;
    protected InventoryPage _inventoryPage;
    protected CartPage _cartPage;

    [SetUp]
    public Task Setup()
    {
        _loginPage = new LoginPage(Page);
        _inventoryPage = new InventoryPage(Page);
        _cartPage = new CartPage(Page);
        return _loginPage.NavigateAsync();
    }

    public async Task LoginWithValidCredentialsAsync()
    {
        TestLog.Step("Logging in with valid credentials (standard_user)");
        await _loginPage.LoginAsync("standard_user", "secret_sauce");
    }
}
