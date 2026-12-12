# PlasticBagsFactory

An ASP.NET Core MVC web application for managing a plastic bags factory.

## Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 11.0)
- **Database & ORM:** SQL Server with Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`)
- **Authentication:** ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)

## Project Structure

- `Controllers/` — MVC controllers
- `Data/` — Entity Framework Core `DbContext` and database migrations
- `Models/` — Domain and view models
- `Services/` — Application business logic and services
- `Views/` — Razor views
- `wwwroot/` — Static assets (CSS, JS, libraries)

## Getting Started

1. **Configure the database connection** in `appsettings.json` / `appsettings.Development.json`.
2. **Apply EF Core migrations:**
   ```bash
   dotnet ef database update
   ```
3. **Run the application:**
   ```bash
   dotnet run
   ```
