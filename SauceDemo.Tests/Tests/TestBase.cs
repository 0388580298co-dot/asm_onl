using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemo.Tests.Config;
using SauceDemo.Tests.Drivers;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

public abstract class TestBase
{
    protected IWebDriver Driver = null!;
    protected LoginPage Login = null!;
    protected InventoryPage Inventory = null!;

    [SetUp]
    public void SetUp()
    {
        Driver = WebDriverFactory.CreateChrome();
        Login = new LoginPage(Driver);
        Login.Open(TestSettings.BaseUrl);
    }

    protected void SignInAsStandardUser()
    {
        Login.Login(TestSettings.Username, TestSettings.Password);
        Inventory = new InventoryPage(Driver);
        Assert.That(Driver.Url, Does.Contain("inventory.html"), "Đăng nhập phải mở trang danh sách sản phẩm.");
    }

    [TearDown]
    public void TearDown()
    {
        try { Driver?.Quit(); }
        finally { Driver?.Dispose(); }
    }
}