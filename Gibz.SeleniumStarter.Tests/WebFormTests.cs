using Gibz.SeleniumStarter.Core.Pages;
using Gibz.SeleniumStarter.Core.Support;
using OpenQA.Selenium;

namespace Gibz.SeleniumStarter.Tests;

[TestClass]
public sealed class WebFormTests
{
    private IWebDriver driver = null!;

    [TestInitialize]
    public void StartBrowser()
    {
        driver = DriverFactory.Create();
    }

    [TestCleanup]
    public void StopBrowser()
    {
        driver.Quit();
    }

    [TestMethod]
    public void SubmitForm_ShowsConfirmation()
    {
        // Arrange
        var form = new WebFormPage(driver);

        // Act
        var result = form
            .Open()
            .EnterText("Hallo GIBZ")
            .Submit();

        // Assert
        Assert.AreEqual("Form submitted", result.ReadHeading());
        Assert.AreEqual("Received!", result.ReadMessage());
    }

    [TestMethod]
    public void OpenForm_ReadsReadonlyValue()
    {
        // Arrange
        var form = new WebFormPage(driver);

        // Act
        form.Open();
        var value = form.ReadReadonlyValue();
        Console.WriteLine($"Readonly-Feld: {value}");

        // Assert
        Assert.AreEqual("Readonly input", value);
    }

    [TestMethod]
    public void FillAllFields_ShowsConfirmation()
    {
        // Arrange
        var form = new WebFormPage(driver);
        form.Open();

        // Act
        FillAllFields(form);
        var result = form.Submit();

        // Assert
        Assert.AreEqual("Form submitted", result.ReadHeading());
        Assert.AreEqual("Received!", result.ReadMessage());
    }

    [TestMethod]
    public void FillAllFields_KeepsChosenValues()
    {
        // Arrange
        var form = new WebFormPage(driver);
        form.Open();

        // Act
        FillAllFields(form);

        // Assert, noch vor dem Absenden
        Assert.AreEqual("Hallo GIBZ", form.ReadText());
        Assert.AreEqual("Geheim123", form.ReadPassword());
        Assert.AreEqual("Das ist ein Kommentar.", form.ReadTextarea());
        Assert.AreEqual("2", form.ReadDropdownValue());
        Assert.AreEqual("Two", form.ReadDropdownText());
        Assert.AreEqual("New York", form.ReadDatalist());
        Assert.IsFalse(form.IsFirstCheckboxSelected());
        Assert.IsTrue(form.IsSecondCheckboxSelected());
        Assert.IsTrue(form.IsDefaultRadioSelected());
        Assert.AreEqual("#ff0000", form.ReadColor());
        Assert.AreEqual("11/19/2026", form.ReadDate());
        Assert.AreEqual("8", form.ReadRange());
    }

    private static void FillAllFields(WebFormPage form)
    {
        form.EnterText("Hallo GIBZ")
            .EnterPassword("Geheim123")
            .EnterTextarea("Das ist ein Kommentar.")
            .SelectDropdown("2")
            .EnterDatalist("New York")
            .SetFirstCheckbox(false)
            .SetSecondCheckbox(true)
            .SelectDefaultRadio()
            .SetColor("#ff0000")
            .EnterDate("11/19/2026")
            .SetRange(8);
    }
}
