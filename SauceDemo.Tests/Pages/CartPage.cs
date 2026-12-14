using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public sealed class CartPage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By Items = By.ClassName("cart_item");
    public int ItemCount => All(Items).Count;
    public IReadOnlyList<string> ProductNames =>
        All(By.ClassName("inventory_item_name")).Select(x => x.Text.Trim()).ToList();

    public void RemoveProduct(string productName)
    {
        var item = All(Items).First(x =>
            x.FindElement(By.ClassName("inventory_item_name")).Text.Trim() == productName);
        item.FindElement(By.CssSelector("button[data-test^='remove-']")).Click();
    }

    public void Checkout() => Click(By.Id("checkout"));
}