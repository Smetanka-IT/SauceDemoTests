# SauceDemo + TodoMVC: UI tests with Playwright (C#, NUnit)

Portfolio project: UI automation tests built with the Page Object Model.
- SauceDemo: login and adding an item to the cart.
- TodoMVC: adding, completing, and deleting a todo item.

## Requirements
- .NET 10 SDK
- PowerShell (to install Playwright browsers)

## Running the tests

```bash
dotnet build
pwsh bin/Debug/net10.0/playwright.ps1 install chromium
dotnet test --logger "console;verbosity=detailed"
```

### Watching a test run
- Show the browser: `HEADED=1 dotnet test --logger "console;verbosity=detailed"`
- Step through with the Playwright Inspector: `PWDEBUG=1 dotnet test`

### Reading the log
Each test writes its steps with timestamps:
```
[12:01:03] INFO   Starting test: Should_Delete_Todo_Item
[12:01:03] STEP   Adding todo item 'Buy groceries'
[12:01:05] STEP   Hovering over todo item 'Buy groceries'
[12:01:35] RESULT Should_Delete_Todo_Item -> Failed
[12:01:35] WARN   Reason: ...
```
Full Playwright logs and trace files for failures stay in the NUnit report.

## Structure
```
Pages/    Page objects: locators and page actions (no assertions)
Tests/    Tests and base classes (assertions live here)
Support/  Helpers, including TestLog (step logger)
```

## Principles
- Locator priority: GetByRole → GetByLabel/GetByText/GetByPlaceholder → data-testid → CSS/XPath.
- Wait through `Expect(...)`; no `Thread.Sleep` or `WaitForTimeout`.
- Each test is independent: its own BrowserContext, no shared state.
