# Pickleball multi-app workspace

This repository contains a small pickleball paddle catalog implemented across five app deliverables that all share the same SQLite database.

## Apps in this workspace

1. `src\PickleballApi` - ASP.NET Core Web API
2. `src\AngularPaddles` - Angular frontend that calls the API
3. `src\WpfPaddles` - WPF desktop app using Dapper
4. `src\MvcPaddles` - ASP.NET Core MVC app using Dapper
5. `src\BlazorPaddles` - Blazor app using EF Core

## Shared data

All apps use the same SQLite file at `data\pickleball.db`.

The shared schema is defined in `src\Pickleball.Shared` and includes:

- `Paddles`
- `Reviews`

The database is created and seeded automatically with fake paddle and review data the first time one of the .NET apps starts.

## User experience

Each app presents the same basic flow:

- a paddle list page with image, title, and description
- a paddle detail page with a larger image, title, and description
- a review section showing fake reviews for that paddle

## Requirements

- .NET 8 SDK
- Node.js and npm
- Windows for the WPF app

## Getting started

### Restore and build .NET projects

```powershell
dotnet restore .\PickleballApps.slnx
dotnet build .\PickleballApps.slnx
```

### Run the API

```powershell
dotnet run --project .\src\PickleballApi\PickleballApi.csproj --launch-profile http
```

The API runs on `http://localhost:5051`.

### Run the Angular app

```powershell
Set-Location .\src\AngularPaddles
npm install
npm start
```

### Run the MVC app

```powershell
dotnet run --project .\src\MvcPaddles\MvcPaddles.csproj
```

### Run the Blazor app

```powershell
dotnet run --project .\src\BlazorPaddles\BlazorPaddles.csproj
```

### Run the WPF app

```powershell
dotnet run --project .\src\WpfPaddles\WpfPaddles.csproj
```

## Notes

- Placeholder paddle images use Picsum URLs.
- The Angular app expects the API to be running locally on port `5051`.
- The SQLite database file is intentionally ignored in git.
