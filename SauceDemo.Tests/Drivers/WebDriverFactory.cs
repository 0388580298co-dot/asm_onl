using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Tests.Drivers;

public static class WebDriverFactory
{
    public static IWebDriver CreateChrome()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,1000");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        if (Config.TestSettings.Headless)
            options.AddArgument("--headless=new");

        // Selenium Manager (đi kèm Selenium 4.6+) tự tìm ChromeDriver phù hợp.
        return new ChromeDriver(options);
    }
}