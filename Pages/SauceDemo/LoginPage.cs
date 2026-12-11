using Microsoft.Playwright;
using SauceDemoTests.Support;

namespace SauceDemoTests.Pages.SauceDemo;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    public ILocator UsernameInput => _page.GetByPlaceholder("Username");
    public ILocator PasswordInput => _page.GetByPlaceholder("Password");
    public ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    public ILocator ErrorMessage => _page.GetByRole(AriaRole.Alert);

    public async Task NavigateAsync()
    {
        TestLog.Step("Opening SauceDemo login page");
        await _page.GotoAsync("https://www.saucedemo.com/");
    }

    public async Task LoginAsync(string username, string password)
    {
        // The password is intentionally not logged.
        TestLog.Step($"Entering username '{username}' and clicking Login");
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
