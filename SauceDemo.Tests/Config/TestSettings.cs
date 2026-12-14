namespace SauceDemo.Tests.Config;

public static class TestSettings
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("SAUCEDEMO_URL") ?? "https://www.saucedemo.com/";

    public static string Username =>
        Environment.GetEnvironmentVariable("SAUCEDEMO_USER") ?? "standard_user";

    public static string Password =>
        Environment.GetEnvironmentVariable("SAUCEDEMO_PASSWORD") ?? "secret_sauce";

    public static bool Headless =>
        !string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "false", StringComparison.OrdinalIgnoreCase);

    public static TimeSpan WaitTimeout => TimeSpan.FromSeconds(12);
}