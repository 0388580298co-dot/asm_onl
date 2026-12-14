using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public sealed class CheckoutPage(IWebDriver driver) : BasePage(driver)
{
    public void FillCustomer(string firstName, string lastName, string postalCode)
    {
        Type(By.Id("first-name"), firstName);
        Type(By.Id("last-name"), lastName);
        Type(By.Id("postal-code"), postalCode);
        Click(By.Id("continue"));
    }

    public string OverviewTitle => Text(By.ClassName("title"));
    public void Finish() => Click(By.Id("finish"));
    public string CompleteHeader => Text(By.ClassName("complete-header"));
}