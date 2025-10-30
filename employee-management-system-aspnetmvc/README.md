# Employee Management System (ASP.NET Core MVC) - Demo

## What this is
A minimal ASP.NET Core MVC demo project for managing employee records. It uses an in-memory service (no database) so it's easy to run and experiment with.

## Run locally (recommended)
Requirements: .NET 7 SDK or later.

1. Unzip the project.
2. Open a terminal in `EmployeeManagement` folder.
3. Run:
   ```
   dotnet restore
   dotnet run
   ```
4. Open `http://localhost:5000` or the URL shown in console.

## Notes
- The project uses in-memory storage (data resets when app restarts).
- To add persistent storage, replace `InMemoryEmployeeService` with EF Core and a database.
- If you prefer Visual Studio: open the `.sln` and run the project.
