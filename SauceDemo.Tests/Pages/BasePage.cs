using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemo.Tests.Config;

namespace SauceDemo.Tests.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TestSettings.WaitTimeout);
    }

    protected IWebElement Visible(By locator) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;

    protected IReadOnlyCollection<IWebElement> All(By locator) => Driver.FindElements(locator);
    protected void Click(By locator) => Visible(locator).Click();
    protected void Type(By locator, string value)
    {
        var element = Visible(locator);
        element.Clear();
        element.SendKeys(value);
    }
    protected string Text(By locator) => Visible(locator).Text.Trim();
}