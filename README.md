# CSE2522 - Industrial Session on Software Testing and Validation
## Assignment 02 - UI Automation

This project demonstrates Selenium WebDriver automation with C# and NUnit, implementing the Page Object Model (POM) design pattern for automated testing of web applications.

---

## Project Structure

```
SeleniumAutomation/
├── Pages/
│   ├── TextInputPage.cs
│   ├── SampleAppPage.cs
│   ├── ClientSideDelayPage.cs
│   └── AlertsPage.cs
├── Tests/
│   ├── TextInputTests.cs
│   ├── SampleAppTests.cs
│   ├── ClientSideDelayTests.cs
│   └── AlertsTests.cs
├── SeleniumAutomation.csproj
├── README.md
└── bin/Debug/net10.0/SeleniumAutomation.dll
```
### Test Classes

- **TextInputTests.cs** - Test cases for text input functionality
- **SampleAppTests.cs** - Test cases for login scenarios
- **ClientSideDelayTests.cs** - Test cases for client-side delay verification
- **AlertsTests.cs** - Test cases for alert handling

---

## Prerequisites

- **.NET SDK**: Version 10.0 or higher
- **Google Chrome Browser**: Latest version (ChromeDriver version: 144.0.7559.13300)
- **Visual Studio Code** or **Visual Studio** 2022+

### Required NuGet Packages

- Selenium.WebDriver (4.40.0)
- Selenium.WebDriver.ChromeDriver (144.0.7559.13300)
- NUnit (4.2.2)
- DotNetSeleniumExtras.WaitHelpers (3.11.0)

---

## Setup Instructions

### 1. Clone or Download the Project
### 2. Restore NuGet Packages
### 3. Build the Project
### 4. Verify Installation

## Test Cases Covered

### 1. Text Input Page Tests (TextInputTests.cs)
### 2. Sample App Tests (SampleAppTests.cs)
### 3. Client Side Delay Tests (ClientSideDelayTests.cs)
### 4. Alerts Tests (AlertsTests.cs)

## Technology Stack

| Technology | Version | Purpose |
|-----------|---------|---------|
| **Language** | C# | Test automation code |
| **.NET Framework** | 10.0 | Runtime environment |
| **Test Framework** | NUnit 4.2.2 | Unit testing framework |
| **Browser Automation** | Selenium WebDriver 4.40.0 | Web automation tool |
| **Browser Driver** | ChromeDriver 144.0.7559.13300 | Chrome browser control |
| **Design Pattern** | Page Object Model (POM) | Test structure pattern |


