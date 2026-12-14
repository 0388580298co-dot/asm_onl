using NUnit.Framework;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public sealed class LoginTests : TestBase
{
    [Test]
    public void StandardUser_CanLogin()
    {
        SignInAsStandardUser();
        Assert.That(Inventory.ProductCount, Is.EqualTo(6));
    }

    [Test]
    public void LockedOutUser_IsRejected()
    {
        Login.Login("locked_out_user", "secret_sauce");
        Assert.That(Login.ErrorMessage, Does.Contain("locked out"));
    }

    [Test]
    public void InvalidCredentials_ShowError()
    {
        Login.Login("wrong_user", "wrong_password");
        Assert.That(Login.ErrorMessage, Does.Contain("do not match"));
    }

    [Test]
    public void EmptyUsernameAndPassword_ShowRequiredError()
    {
        Login.Login("", "");
        Assert.That(Login.ErrorMessage, Does.Contain("Username is required"));
    }
}