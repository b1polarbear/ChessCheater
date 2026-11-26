using Gibz.SeleniumStarter.Core.Pages;
using Gibz.SeleniumStarter.Core.Support;
using OpenQA.Selenium;

// Sichtbarer Browser ist der Standard. Ohne Fenster: HEADLESS=1
// Anderer Browser: BROWSER=edge
IWebDriver driver = DriverFactory.Create();
try
{
    var form = new WebFormPage(driver).Open();

    // Den Readonly-Wert vor dem Absenden lesen, danach ist die Formularseite weg.
    Console.WriteLine($"Readonly-Feld: {form.ReadReadonlyValue()}");

    form.EnterText("Hallo GIBZ");
    form.EnterPassword("Geheim123");
    form.EnterTextarea("Das ist ein Kommentar.");
    form.SelectDropdown("2");
    form.EnterDatalist("New York");
    form.SetFirstCheckbox(false);
    form.SetSecondCheckbox(true);
    form.SelectDefaultRadio();
    form.SetColor("#ff0000");
    form.EnterDate("11/19/2026");
    form.SetRange(8);

    Console.WriteLine($"Text: {form.ReadText()}");
    Console.WriteLine($"Passwort: {form.ReadPassword()}");
    Console.WriteLine($"Textarea: {form.ReadTextarea()}");
    Console.WriteLine($"Dropdown: {form.ReadDropdownValue()} ({form.ReadDropdownText()})");
    Console.WriteLine($"Datalist: {form.ReadDatalist()}");
    Console.WriteLine($"Checkbox 1: {form.IsFirstCheckboxSelected()}");
    Console.WriteLine($"Checkbox 2: {form.IsSecondCheckboxSelected()}");
    Console.WriteLine($"Radio 2: {form.IsDefaultRadioSelected()}");
    Console.WriteLine($"Farbe: {form.ReadColor()}");
    Console.WriteLine($"Datum: {form.ReadDate()}");
    Console.WriteLine($"Range: {form.ReadRange()}");

}
finally
{
    // driver.Quit();
}
