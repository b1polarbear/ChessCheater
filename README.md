# Gibz.SeleniumStarter

aaaa

Starter-Projekt für M450, Woche 12: Browser-Automatisierung mit Selenium und dem Page Object Model.

Das Projekt ist vollständig umgesetzt und lauffähig. Sie müssen nichts implementieren. Nutzen Sie es als Vorlage für Ihre Projektarbeit.

## Starten

Im Ordner mit der `.sln`-Datei zuerst den Browser anschauen:

```
dotnet run --project Gibz.SeleniumStarter.Console
```

Der Browser öffnet die Übungsseite, füllt alle Formularfelder aus, schreibt die gesetzten Werte in die Konsole, sendet das Formular ab und schliesst sich wieder. Standard ist der sichtbare Browser.

Danach die Tests ausführen:

```
dotnet test
```

Alle Tests sollen grün sein, wenn die Übungsseite erreichbar ist.

Alles bauen:

```
dotnet build
```

Ausgabe von `Console.WriteLine` in den Tests sehen Sie so:

```
dotnet test --logger "console;verbosity=detailed"
```

## Browser wählen

Standard ist Chrome. Für Edge (PowerShell):

```
$env:BROWSER = "edge"
dotnet run --project Gibz.SeleniumStarter.Console
```

## Ohne Fenster (headless)

PowerShell:

```
$env:HEADLESS = "1"
dotnet run --project Gibz.SeleniumStarter.Console
```

macOS oder Linux:

```
HEADLESS=1 dotnet run --project Gibz.SeleniumStarter.Console
```

Dasselbe gilt für `dotnet test`. Zurücksetzen in PowerShell: `Remove-Item Env:HEADLESS` bzw. `Remove-Item Env:BROWSER`.

## Aufbau

- `Gibz.SeleniumStarter.Core`: Page-Klassen (`Pages/`) und `DriverFactory` (`Support/`)
- `Gibz.SeleniumStarter.Console`: Konsolenprogramm, Einstieg mit `dotnet run --project Gibz.SeleniumStarter.Console`
- `Gibz.SeleniumStarter.Tests`: MSTest-Tests, Einstieg mit `dotnet test`
- `MSTestSettings.cs`: Tests laufen nacheinander

Programm und Tests nutzen dieselben Page-Klassen.

`WebFormPage` füllt auf der Übungsseite diese Felder aus: Text, Passwort, Textarea, Dropdown (`SelectElement`), Datalist, Checkbox, Radio, Farbe, Datum und Range. Die Locators mischen `By.Id`, `By.Name`, `By.CssSelector` und `By.XPath`.

Die Tests:

- `SubmitForm_ShowsConfirmation`: nur das Textfeld, danach die Bestätigung
- `OpenForm_ReadsReadonlyValue`: einen bestehenden Wert auslesen
- `FillAllFields_ShowsConfirmation`: alle Felder ausfüllen und absenden
- `FillAllFields_KeepsChosenValues`: die gesetzten Werte noch vor dem Absenden prüfen

## Übungsseite

https://www.selenium.dev/selenium/web/web-form.html

Nach dem Klick auf Submit lädt eine neue Seite. Ohne `WebDriverWait` sucht der Code noch auf der alten Seite und scheitert mit `stale element reference`. Dieses Warten steckt in `ResultPage.WaitUntilLoaded()`.

## Für Ihr Projekt

1. Legen Sie in `Gibz.SeleniumStarter.Core/Pages/` eine eigene Page-Klasse an, zum Beispiel `MeineSeite.cs`, nach dem Vorbild von `WebFormPage`. Locators als private `By`-Felder, Aktionen als Methoden (öffnen, klicken, tippen, Text lesen).
2. Ergänzen Sie `Gibz.SeleniumStarter.Console/Program.cs`: neue Page-Klasse verwenden, die Zielseite öffnen, Werte auslesen oder ein Formular ausfüllen, Ergebnisse mit `Console.WriteLine` ausgeben. Den Browser weiterhin in `try`/`finally` schliessen.
3. Optional einen Test in `Gibz.SeleniumStarter.Tests` ergänzen, der dieselbe Page-Klasse nutzt.

Prüfen Sie zuerst, ob sich die Zielseite öffnen lässt. Hindernisse wie Captcha, Login oder Cookie-Banner notieren Sie sich.
