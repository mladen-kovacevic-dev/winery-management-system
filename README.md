> **FTN Novi Sad (PSI / E3) — Predmet:** **ERS** — *Elementi razvoja softvera*

# Winery Management System

A layered C# console application that models winery operations: vineyards, wine production, pallet packaging, storage, sales, and invoices. It uses local XML persistence and includes a substantial NUnit/Moq unit test suite. The console interface and existing domain identifiers are in Serbian.

![Winery Management System — Console UI, 6-Layer Architecture & 99 Passing NUnit Tests](docs/console-and-tests.png)

## Features

- Sign in or register a local user with a chief oenologist (`GlavniEnolog`) or cellar master (`KelarMajstor`) role.
- Browse the wine catalog and sell wine with a quantity, bottle size, delivery address, sale type, and payment method.
- Review invoices and their line items; the console restricts this screen to the chief oenologist role.
- Coordinate production, packaging, and inventory through application services. Vineyard services model planting, sugar levels, and harvesting; storage services implement wine cellar and local cellar behavior.
- Seed example users, grape varieties, bottled wines, pallets, a cellar, and an invoice on an empty database.
- Record service events in a local text log.

The interactive main menu exposes the catalog, sales, and invoice screens. Vineyard, production, packaging, and storage operations live in the service layer and support those workflows; they are not separate management screens.

## Architecture

| Project | Responsibility |
| --- | --- |
| `Application` | Console entry point and manual dependency wiring |
| `Domain` | Models, enums, business constants, repository/service interfaces, and helper rules |
| `Services` | Authentication, viticulture, production, packaging, storage, sales, and logging |
| `Database` | XML serialization, repository implementations, and initial demo data |
| `Presentation` | Console menus, input validation, and formatted output |
| `Tests` | Domain and service unit tests with NUnit and Moq |

The solution is `ERS_PROJEKAT.sln`. All projects target .NET 8 and x64. The persistence implementation uses `XmlSerializer`; no database server is needed. The database project also retains its existing Newtonsoft.Json package reference.

## Run locally

Requirements: Windows x64, the .NET 8 SDK (or a compatible newer SDK) and the .NET 8 runtime. Visual Studio is optional; the console requires an interactive terminal for masked password input and menu key presses.

Run these commands from this repository's root:

```powershell
dotnet restore ERS_PROJEKAT.sln
dotnet build ERS_PROJEKAT.sln --configuration Release --no-restore
dotnet run --project Application/Application.csproj --configuration Release --no-build
```

Choose `1` to sign in, then use one of these public, local demonstration accounts:

| Username | Demo password | Role |
| --- | --- | --- |
| `enolog` | `enolog123` | Chief oenologist; includes invoice review |
| `kelar` | `kelar123` | Cellar master |

These credentials are intentional sample data, not service credentials. Use only invented data and passwords in this demo. Registration also allows the user to select a role.

After signing in, choose `1` for the catalog, `2` for a sale, `3` for invoices, or `0` to exit. The sale flow prompts for the wine, quantity, bottle volume, address, sale category, and payment method.

## Persistence and configuration

The application creates `baza/baza.xml` and `log.txt` relative to the process working directory. With the commands above, they are created in the repository root. The database path currently uses a Windows separator in `Application/Program.cs`; Windows is the documented execution environment.

No environment variables, external API keys, or database connection strings are required. Initial data is added only when the corresponding collection is empty. To start over, close the application and move your generated `baza` folder to a backup location before running again. Database files and logs are excluded from Git.

## Tests

```powershell
dotnet test Tests/Tests.csproj --configuration Release --no-build
```

The test project uses NUnit 4.4.0, NUnit3TestAdapter 5.2.0, Microsoft.NET.Test.Sdk 18.0.0, and Moq 4.20.72. Tests cover domain objects, authentication, sales, production, packaging, vineyard operations, both storage implementations, and file logging. Repository dependencies are mocked in service tests; the suite is not an end-to-end test of the console or XML database.

## Scope and limitations

This is an educational portfolio application. Passwords are stored and compared in plaintext in the local XML database, and role selection during registration is unrestricted. The XML store has no concurrent access or transaction protection, and some failures are returned as `false` or empty data. Production use would require stronger authentication and authorization, password hashing, transactional persistence, and more explicit error handling.

Generated build output, IDE state, test results, local data, and credentials are excluded by `.gitignore`. Source code and the package references needed to restore and build remain in the repository.
