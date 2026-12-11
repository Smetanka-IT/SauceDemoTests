using NUnit.Framework;

namespace SauceDemoTests.Tests.SauceDemo;

public class LoginTests : SauceDemoBaseTests
{
    private string _validUsername = "standard_user";
    private string _validPassword = "secret_sauce";
    private string _invalidPassword = "invalid_password";
    private string emptyErrorMessage = "Epic sadface: Password is required";
    private string invalidErrorMessage = "Epic sadface: Username and password do not match any user in this service";

    [Test]
    public async Task Should_Login_With_Valid_Credentials()
    {
        await _loginPage.LoginAsync(_validUsername, _validPassword);
        await Expect(_inventoryPage.InventoryTitle).ToHaveTextAsync("Products");    
    }

    [Test]
    public async Task Should_Not_Login_With_Invalid_Password()
    {
        await _loginPage.LoginAsync(_validUsername, _invalidPassword);
        await Expect(_loginPage.ErrorMessage).ToHaveTextAsync(invalidErrorMessage);
    }

    [Test]
    public async Task Should_Not_Login_With_Empty_Password()
    {
        await _loginPage.LoginAsync(_validUsername, "");
        await Expect(_loginPage.ErrorMessage).ToHaveTextAsync(emptyErrorMessage);
    }
}
