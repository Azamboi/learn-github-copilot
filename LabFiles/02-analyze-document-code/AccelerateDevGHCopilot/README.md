# Library App

## Description

A .NET 9 console application for handling basic library tasks with local JSON data. You can search for patrons by name, inspect their active loans and membership expiration, return or extend book loans, and renew memberships.

Patron search does a case-sensitive substring match and sorts results by name. Data is stored in local JSON files under `src/Library.Console/Json/`.

## Project Structure

- `src/`
  - `Library.ApplicationCore/`
    - `Entities/`: Domain models (`Author`, `Book`, `BookItem`, `Loan`, `Patron`)
    - `Enums/`: Status enums and description helper
    - `Interfaces/`: Repository and service interfaces
    - `Services/`: Loan and membership business logic
  - `Library.Console/`
    - `Program.cs`: DI setup and app entry point
    - `ConsoleApp.cs`: Main console loop and menus
    - `ConsoleText.cs`: English and Uzbek UI strings
    - `CommonActions.cs`, `ConsoleState.cs`: Input action flags and states
    - `appSettings.json`: Paths to JSON data files
    - `Json/`: Sample data for authors, books, book items, loans, and patrons
  - `Library.Infrastructure/`
    - `Data/JsonData.cs`: Loads, links, and writes the JSON files
    - `Data/JsonLoanRepository.cs`, `Data/JsonPatronRepository.cs`: JSON-backed repositories
- `tests/`
  - `UnitTests/`: xUnit tests for `LoanService` and `PatronService`

## Key Classes and Interfaces

- `ConsoleApp`: Runs the interactive menu flow between patron search, patron details, and loan details.
- `ConsoleText`: Handles startup language selection and localized strings (English / Uzbek).
- `Loan`, `Patron`, `Book`, `BookItem`, `Author`: Core domain entities.
- `JsonData`: Reads/writes the JSON files and populates navigation properties.
- `ILoanRepository`, `IPatronRepository`: Data access contracts implemented by `JsonLoanRepository` and `JsonPatronRepository`.
- `ILoanService`, `IPatronService`: Service contracts implemented by `LoanService` (return and 14-day extension) and `PatronService` (1-year membership renewal).

## Usage

Requires .NET 9 SDK or later. From the `AccelerateDevGHCopilot` folder, build and run tests:

```bash
dotnet build src/Library.Console/Library.Console.csproj
dotnet test tests/UnitTests/UnitTests.csproj
```

Run the console app from `src/Library.Console` so it picks up `appSettings.json` and the `Json/` directory:

```bash
cd src/Library.Console
dotnet run
```

Pick `1` for English or `2` for O'zbekcha at startup, then enter part of a patron's name to search. From the menus you can pick items by number or use `r` (return loan), `e` (extend loan), `m` (renew membership), `s` (new search), and `q` (quit). Changes are saved directly to `src/Library.Console/Json/`.

## License

MIT License. See `../../../LICENSE`.
