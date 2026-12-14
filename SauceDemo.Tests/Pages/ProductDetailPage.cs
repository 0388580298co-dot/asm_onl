using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public sealed class ProductDetailPage(IWebDriver driver) : BasePage(driver)
{
    public string Name => Text(By.ClassName("inventory_details_name"));
    public string Description => Text(By.ClassName("inventory_details_desc"));
    public string Price => Text(By.ClassName("inventory_details_price"));
    public void BackToProducts() => Click(By.Id("back-to-products"));
}