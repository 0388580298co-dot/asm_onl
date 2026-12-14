using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public sealed class LoginPage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By Username = By.Id("user-name");
    private static readonly By Password = By.Id("password");
    private static readonly By LoginButton = By.Id("login-button");
    private static readonly By Error = By.CssSelector("[data-test='error']");

    public void Open(string url) => Driver.Navigate().GoToUrl(url);

    public void Login(string username, string password)
    {
        if (username.Length > 0) Type(Username, username);
        if (password.Length > 0) Type(Password, password);
        Click(LoginButton);
    }

    public string ErrorMessage => Text(Error);
    public bool IsLoginFormVisible => All(LoginButton).Any(x => x.Displayed);
}