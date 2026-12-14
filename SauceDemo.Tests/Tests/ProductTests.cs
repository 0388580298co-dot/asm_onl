using NUnit.Framework;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public sealed class ProductTests : TestBase
{
    [Test]
    public void Inventory_DisplaysExactlySixProductsWithNamePriceAndDescription()
    {
        SignInAsStandardUser();

        Assert.Multiple(() =>
        {
            Assert.That(Inventory.ProductCount, Is.EqualTo(6));
            Assert.That(Inventory.ProductNames, Has.All.Not.Empty);
            Assert.That(Inventory.ProductPrices, Has.Count.EqualTo(6));
            Assert.That(Inventory.ProductPrices, Has.All.GreaterThan(0m));
            Assert.That(Inventory.ProductDescriptions, Has.Count.EqualTo(6));
            Assert.That(Inventory.ProductDescriptions, Has.All.Not.Empty);
        });
    }

    [Test]
    public void ProductDetail_ShowsInformation_AndBackReturnsToInventory()
    {
        SignInAsStandardUser();
        var expectedName = Inventory.ProductNames[0];
        Inventory.OpenProduct(expectedName);

        var detail = new ProductDetailPage(Driver);
        Assert.Multiple(() =>
        {
            Assert.That(detail.Name, Is.EqualTo(expectedName));
            Assert.That(detail.Description, Is.Not.Empty);
            Assert.That(detail.Price, Does.StartWith("$"));
        });

        detail.BackToProducts();
        Assert.That(Driver.Url, Does.Contain("inventory.html"));
        Assert.That(Inventory.ProductCount, Is.EqualTo(6));
    }

    [TestCase("az", "Name (A to Z)")]
    [TestCase("za", "Name (Z to A)")]
    [TestCase("lohi", "Price (low to high)")]
    [TestCase("hilo", "Price (high to low)")]
    public void Inventory_CanSortProducts(string value, string label)
    {
        SignInAsStandardUser();
        Inventory.SortBy(value);

        if (value == "az")
            Assert.That(Inventory.ProductNames, Is.Ordered.Ascending);
        else if (value == "za")
            Assert.That(Inventory.ProductNames, Is.Ordered.Descending);
        else if (value == "lohi")
            Assert.That(Inventory.ProductPrices, Is.Ordered.Ascending);
        else
            Assert.That(Inventory.ProductPrices, Is.Ordered.Descending);
    }
}