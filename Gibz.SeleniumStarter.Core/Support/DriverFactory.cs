using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;

namespace Gibz.SeleniumStarter.Core.Support;

/// <summary>
/// Erzeugt den WebDriver. Den Treiber (chromedriver, msedgedriver)
/// lädt der Selenium Manager beim ersten Start selbst herunter.
///
/// Umgebungsvariablen:
///   BROWSER  = chrome (Standard) oder edge
///   HEADLESS = 1 startet den Browser ohne Fenster
/// </summary>
public static class DriverFactory
{
    public static IWebDriver Create()
    {
        var browser = (Environment.GetEnvironmentVariable("BROWSER") ?? "chrome").ToLowerInvariant();
        var headless = Environment.GetEnvironmentVariable("HEADLESS") == "1";

        IWebDriver driver = browser == "edge"
            ? new EdgeDriver(CreateEdgeOptions(headless))
            : new ChromeDriver(CreateChromeOptions(headless));

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        return driver;
    }

    private static ChromeOptions CreateChromeOptions(bool headless)
    {
        var options = new ChromeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
        }

        options.AddArgument("--window-size=1280,900");
        return options;
    }

    private static EdgeOptions CreateEdgeOptions(bool headless)
    {
        var options = new EdgeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--window-size=1280,900");
        return options;
    }
}
