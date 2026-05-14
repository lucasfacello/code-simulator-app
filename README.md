# CodeSimulator — C# Code Object Simulator

A full-stack web application that lets you model and execute C# object structures — classes, interfaces, methods, parameters, and namespaces — through a browser interface. Includes a plugin system for customizing method execution output.

## Tech Stack

**Backend:** C# · .NET 8 · ASP.NET Core Web API · Entity Framework Core 9 · SQL Server  
**Frontend:** Angular 18 · TypeScript · Bootstrap 5  
**Plugin System:** Dynamic assembly loading via reflection  
**Infrastructure:** Docker · GitHub Actions (CI/CD) · NDepend (code analysis)

## Features

- **Class modeling** — create classes with inheritance, attributes, and methods
- **Interface modeling** — define interfaces with method signatures
- **Method execution** — execute modeled methods and see results in the browser
- **Plugin-based output transformers** — swap output format (e.g., JSON, HTML) via dynamically loaded plugins
- **Namespace management** — organize classes and interfaces into namespaces
- **Full CRUD** — manage all code entities (parameters, local variables, attributes) through the UI

## Architecture

The backend uses **Clean Architecture** with a standalone plugin system:

```
CodeSimulator.WebApi        → REST API controllers and filters
CodeSimulator.BusinessLogic → Business rules and validations
CodeSimulator.Persistence   → EF Core repository, migrations, DbContext
Assembly.Abstractions       → Plugin interface definitions (IResponseTransformer)
Assembly.Loader             → Dynamic plugin loader (IPluginLoader)
HTMLTransformerPlugin       → Example output transformer plugin
```

The frontend uses Angular feature modules per entity type (classes, interfaces, methods, etc.) with a shared service layer for API communication.

## Running Locally

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org) and [Angular CLI](https://angular.io/cli)
- SQL Server (or Docker)

### Backend

1. Update the connection string in `src/CodeSimulator.WebApi/appsettings.json`
2. Apply migrations:
   ```bash
   cd src/CodeSimulator.WebApi
   dotnet ef database update
   ```
3. Run the API:
   ```bash
   dotnet run --project src/CodeSimulator.WebApi
   ```

### Using Docker

```bash
docker compose up
```

### Frontend

```bash
cd frontend/CodeSimulator
npm install
ng serve
```

The app will be available at `http://localhost:4200`.

## Running Tests

```bash
dotnet test
```

Tests cover business logic, persistence, API layer, and the plugin system across four test projects.

## My Role

I contributed across the full stack — REST API design, business logic implementation, EF Core persistence layer, Angular frontend (components, layouts, routing, services), and the plugin architecture for dynamic assembly loading and output transformation.
