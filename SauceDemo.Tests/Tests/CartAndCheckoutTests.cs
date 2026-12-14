using NUnit.Framework;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public sealed class CartAndCheckoutTests : TestBase
{
    [Test]
    public void AddOneProduct_CartBadgeAndCartItemCountBecomeOne()
    {
        SignInAsStandardUser();
        Inventory.AddFirstProduct();
        Assert.That(Inventory.CartCount, Is.EqualTo(1));

        Inventory.OpenCart();
        Assert.That(new CartPage(Driver).ItemCount, Is.EqualTo(1));
    }

    [Test]
    public void AddMultipleProducts_ThenRemoveOne_LeavesCorrectQuantity()
    {
        SignInAsStandardUser();
        var names = Inventory.ProductNames;
        Inventory.AddProductByName(names[0]);
        Inventory.AddProductByName(names[1]);
        Assert.That(Inventory.CartCount, Is.EqualTo(2));

        Inventory.OpenCart();
        var cart = new CartPage(Driver);
        Assert.That(cart.ItemCount, Is.EqualTo(2));
        cart.RemoveProduct(names[0]);

        Assert.Multiple(() =>
        {
            Assert.That(cart.ItemCount, Is.EqualTo(1));
            Assert.That(cart.ProductNames, Does.Contain(names[1]));
            Assert.That(cart.ProductNames, Does.Not.Contain(names[0]));
        });
    }

    [Test]
    public void Checkout_WithValidDemoInformation_CompletesOrder()
    {
        SignInAsStandardUser();
        Inventory.AddFirstProduct();
        Inventory.OpenCart();

        var cart = new CartPage(Driver);
        Assert.That(cart.ItemCount, Is.EqualTo(1));
        cart.Checkout();

        var checkout = new CheckoutPage(Driver);
        checkout.FillCustomer("Test", "Student", "12345");
        Assert.That(checkout.OverviewTitle, Is.EqualTo("Checkout: Overview"));
        checkout.Finish();

        Assert.That(checkout.CompleteHeader, Is.EqualTo("Thank you for your order!"));
    }
}