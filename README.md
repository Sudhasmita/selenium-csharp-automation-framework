# Selenium C# Automation Framework

UI and API test automation framework built with C#, NUnit and Selenium WebDriver.

## Features
- Page Object Model (Base, Pages, Tests, Utilities)
- Parallel cross-browser execution (Chrome and Firefox) using a thread-safe `ThreadLocal` WebDriver
- API tests (HttpClient) covering status codes, response bodies and a negative case
- ExtentReports HTML report with a screenshot on failure
- Configuration through `appsettings.json`, with environment variable overrides
- Headless mode with `HEADLESS=true`

## Tech stack
C#, .NET 8, NUnit, Selenium 4, ExtentReports, RestSharp

## Structure
- `Base`: test setup and teardown
- `Pages`: page objects
- `Tests`: UI tests (`LoginTests`, `ProductTests`)
- `API`: API tests (`ApiTests`)
- `Utilities`: driver factory, config, reporting

## Run
```bash
dotnet test
dotnet test --filter Category=API
```

Set `HEADLESS=true` to run browsers without a window.

## Report
After a run, open `TestProject1/bin/Debug/net8.0/Reports/TestReport.html`.

## Application under test
- UI: https://www.saucedemo.com
- API: https://jsonplaceholder.typicode.com
