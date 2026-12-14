using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public sealed class InventoryPage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By InventoryItems = By.ClassName("inventory_item");
    private static readonly By Names = By.ClassName("inventory_item_name");
    private static readonly By Prices = By.ClassName("inventory_item_price");
    private static readonly By Descriptions = By.ClassName("inventory_item_desc");
    private static readonly By Sort = By.ClassName("product_sort_container");
    private static readonly By CartBadge = By.ClassName("shopping_cart_badge");
    private static readonly By CartLink = By.ClassName("shopping_cart_link");

    public int ProductCount\n    {\n        get\n        {\n            Wait.Until(d => d.FindElements(InventoryItems).Count > 0);\n            return All(InventoryItems).Count;\n        }\n    }

    public IReadOnlyList<string> ProductNames
    {
        get
        {
            Wait.Until(d => d.FindElements(Names).Count > 0);
            return All(Names).Select(x => x.Text.Trim()).ToList();
        }
    }

    public IReadOnlyList<decimal> ProductPrices
    {
        get
        {
            Wait.Until(d => d.FindElements(Prices).Count > 0);
            return All(Prices).Select(ParsePrice).ToList();
        }
    }

    public IReadOnlyList<string> ProductDescriptions
    {
        get
        {
            Wait.Until(d => d.FindElements(Descriptions).Count > 0);
            return All(Descriptions).Select(x => x.Text.Trim()).ToList();
        }
    }

    public int CartCount => Wait.Until(d =>
    {
        var badge = d.FindElements(CartBadge);
        return badge.Count == 0 ? 0 : int.Parse(badge[0].Text);
    });

    public void SortBy(string optionValue)
    {
        var select = new OpenQA.Selenium.Support.UI.SelectElement(Visible(Sort));
        select.SelectByValue(optionValue);
    }

    public void AddFirstProduct() => Click(By.CssSelector("[data-test^='add-to-cart-']"));

    public void AddProductByName(string productName)
    {
        var item = All(InventoryItems).First(x =>
            x.FindElement(By.ClassName("inventory_item_name")).Text.Trim() == productName);
        item.FindElement(By.CssSelector("button[data-test^='add-to-cart-']")).Click();
    }

    public void OpenProduct(string productName)
    {
        var item = All(InventoryItems).First(x =>
            x.FindElement(By.ClassName("inventory_item_name")).Text.Trim() == productName);
        item.FindElement(By.ClassName("inventory_item_name")).Click();
    }

    public void OpenCart() => Click(CartLink);

    private static decimal ParsePrice(IWebElement element) =>
        decimal.Parse(element.Text.Replace("$", "").Trim(), System.Globalization.CultureInfo.InvariantCulture);
}