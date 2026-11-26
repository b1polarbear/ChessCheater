using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Gibz.SeleniumStarter.Core.Pages;

/// <summary>
/// Page Object der Bestätigungsseite nach dem Absenden.
/// </summary>
public sealed class ResultPage
{
    private readonly IWebDriver driver;

    private readonly By heading = By.XPath("//h1");
    private readonly By message = By.Id("message");

    public ResultPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public ResultPage WaitUntilLoaded()
    {
        // Ohne Warten sucht der Code noch auf der alten Seite.
        // Fehler dann: stale element reference.
        new WebDriverWait(driver, TimeSpan.FromSeconds(5))
            .Until(d => d.Url.Contains("submitted-form"));
        return this;
    }

    public string ReadHeading()
    {
        return driver.FindElement(heading).Text;
    }

    public string ReadMessage()
    {
        return driver.FindElement(message).Text;
    }
}
