# Test_Auto_Proj
# Test Automation Project (C# & Selenium)

This project is an automated testing framework built for web application testing using **C#**, **Selenium WebDriver**, **Page Object Model (POM)**, **BDD (Reqnroll)**, and **NUnit**.

## 🛠️ Tech Stack & Patterns
* **Language:** C# (.NET)
* **Automation Tool:** Selenium WebDriver
* **Test Framework:** NUnit
* **BDD Framework:** Reqnroll (SpecFlow compatible)
* **Design Patterns:** Singleton (Driver Management), Factory (Browser Creation), Page Object Model (POM)
* **Assertions:** FluentAssertions
* **Logging:** log4net (RollingFileAppender)

## 📁 Project Structure
* **Core/** - Manages driver initialization, factory logic, and browser types.
* **Pages/** - Contains Page Object classes representing web pages.
* **Features/** - Contains Gherkin (.feature) behavior-driven test scenarios.
* **StepDefinitions/** - Implements the step definitions for feature files.
* **Hooks/** - Handles test setup, teardown, and lifecycle hooks.
* **Utils/** - Helper classes, including the log4net configuration logger.

## 🚀 How to Run Tests
1. Clone the repository to your local machine.
2. Open the solution (`.sln`) in **Visual Studio**.
3. Restore NuGet packages if prompted.
4. Open **Test Explorer** (`Test > Test Explorer`) and click **Run All**.
