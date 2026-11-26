using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Gibz.SeleniumStarter.Core.Pages;

/// <summary>
/// Page Object der Übungsseite. Locators und Aktionen stehen hier,
/// damit Programm und Tests kurz und lesbar bleiben.
/// Für das Projekt: pro Zielseite eine solche Klasse anlegen.
/// </summary>
public sealed class WebFormPage
{
    public const string Url = "https://www.selenium.dev/selenium/web/web-form.html";

    private readonly IWebDriver driver;

    // Locators gemischt: Id, Name, CSS-Selektor und XPath.
    private readonly By textField = By.Id("my-text-id");
    
    private readonly By passwordField = By.Name("my-password");
    private readonly By textareaField = By.CssSelector("textarea[name='my-textarea']");
    private readonly By dropdown = By.Name("my-select");
    private readonly By datalistField = By.XPath("//input[@name='my-datalist']");
    private readonly By firstCheckbox = By.Id("my-check-1");
    private readonly By secondCheckbox = By.Id("my-check-2");
    private readonly By defaultRadio = By.Id("my-radio-2");
    private readonly By colorField = By.CssSelector("input[type='color']");
    private readonly By dateField = By.Name("my-date");
    private readonly By rangeField = By.XPath("//input[@type='range']");
    private readonly By readonlyField = By.Name("my-readonly");
    private readonly By heading = By.XPath("//h1");
    private readonly By submitButton = By.CssSelector("button[type='submit']");

    public WebFormPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public WebFormPage Open()
    {
        driver.Navigate().GoToUrl(Url);
        return this;
    }

    public WebFormPage EnterText(string text) => TypeInto(textField, text);

    public WebFormPage EnterPassword(string password) => TypeInto(passwordField, password);

    public WebFormPage EnterTextarea(string text) => TypeInto(textareaField, text);

    public WebFormPage SelectDropdown(string value)
    {
        // SelectElement ist der Standardweg für ein <select>.
        new SelectElement(driver.FindElement(dropdown)).SelectByValue(value);
        return this;
    }

    public WebFormPage EnterDatalist(string value) => TypeInto(datalistField, value);

    public WebFormPage SetFirstCheckbox(bool selected) => SetSelected(firstCheckbox, selected);

    public WebFormPage SetSecondCheckbox(bool selected) => SetSelected(secondCheckbox, selected);

    public WebFormPage SelectDefaultRadio()
    {
        var radio = driver.FindElement(defaultRadio);
        if (!radio.Selected)
        {
            radio.Click();
        }

        return this;
    }

    public WebFormPage SetColor(string color)
    {
        // type=color lässt sich mit SendKeys oft nicht setzen.
        SetValueByScript(colorField, color);
        return this;
    }

    public WebFormPage EnterDate(string date)
    {
        TypeInto(dateField, date);
        driver.FindElement(dateField).SendKeys(Keys.Tab);
        // Das Datepicker-Fenster schliessen, damit es den Submit-Button nicht verdeckt.
        driver.FindElement(heading).Click();
        return this;
    }

    public WebFormPage SetRange(int value)
    {
        // Beim Range-Regler ist Setzen über JavaScript zuverlässiger als SendKeys.
        SetValueByScript(rangeField, value.ToString());
        return this;
    }

    public ResultPage Submit()
    {
        driver.FindElement(submitButton).Click();

        // Nach dem Klick lädt eine neue Seite. Das Warten übernimmt ResultPage.
        return new ResultPage(driver).WaitUntilLoaded();
    }

    public string ReadHeading() => driver.FindElement(heading).Text;

    /// <summary>
    /// Beispiel fürs Projekt-Scraping: einen Wert aus der Seite lesen.
    /// Ausgeben mit Console.WriteLine, in Program.cs oder im Test.
    /// </summary>
    public string ReadReadonlyValue() => GetValue(readonlyField);

    public string ReadText() => GetValue(textField);

    public string ReadPassword() => GetValue(passwordField);

    public string ReadTextarea() => GetValue(textareaField);

    public string ReadDropdownValue() =>
        new SelectElement(driver.FindElement(dropdown)).SelectedOption.GetAttribute("value") ?? string.Empty;

    public string ReadDropdownText() =>
        new SelectElement(driver.FindElement(dropdown)).SelectedOption.Text;

    public string ReadDatalist() => GetValue(datalistField);

    public bool IsFirstCheckboxSelected() => driver.FindElement(firstCheckbox).Selected;

    public bool IsSecondCheckboxSelected() => driver.FindElement(secondCheckbox).Selected;

    public bool IsDefaultRadioSelected() => driver.FindElement(defaultRadio).Selected;

    public string ReadColor() => GetValue(colorField);

    public string ReadDate() => GetValue(dateField);

    public string ReadRange() => GetValue(rangeField);

    private WebFormPage TypeInto(By locator, string text)
    {
        var field = driver.FindElement(locator);
        field.Clear();
        field.SendKeys(text);
        return this;
    }

    private WebFormPage SetSelected(By locator, bool selected)
    {
        var element = driver.FindElement(locator);
        if (element.Selected != selected)
        {
            element.Click();
        }

        return this;
    }

    private string GetValue(By locator) =>
        driver.FindElement(locator).GetAttribute("value") ?? string.Empty;

    private void SetValueByScript(By locator, string value)
    {
        var element = driver.FindElement(locator);
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].value = arguments[1];" +
            "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));" +
            "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
            element,
            value);
    }
}
