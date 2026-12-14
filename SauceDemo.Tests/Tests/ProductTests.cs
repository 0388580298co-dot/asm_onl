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
    public void ProductDetail_MatchesListInformation_AndBackReturnsToInventory()
    {
        SignInAsStandardUser();
        var index = 0;
        var expectedName = Inventory.ProductNames[index];
        var expectedPrice = Inventory.ProductPrices[index];
        var expectedDescription = Inventory.ProductDescriptions[index];

        Inventory.OpenProduct(expectedName);
        var detail = new ProductDetailPage(Driver);
        var actualPrice = decimal.Parse(detail.Price.Replace("$", "").Trim(),
            System.Globalization.CultureInfo.InvariantCulture);

        Assert.Multiple(() =>
        {
            Assert.That(detail.Name, Is.EqualTo(expectedName));
            Assert.That(actualPrice, Is.EqualTo(expectedPrice));
            Assert.That(detail.Description, Is.EqualTo(expectedDescription));
        });

        detail.BackToProducts();
        Assert.That(Driver.Url, Does.Contain("inventory.html"));
        Assert.That(Inventory.ProductCount, Is.EqualTo(6));
    }

    [TestCase("az")]
    [TestCase("za")]
    [TestCase("lohi")]
    [TestCase("hilo")]
    public void Inventory_CanSortProducts(string value)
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