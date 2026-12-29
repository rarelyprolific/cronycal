# cronycal

A perpetually unfinished application to track which books I'm reading.

> [!WARNING]
> **This is not a real application!** It doesn't really work. It will likely
> never be in a finished state. It's a dummy project I'm hacking on
> and using to learn stuff.

## Development

- It should serve data from an **ASP.NET Core 11** web API.
- Use **EF Core** with **SQLite** for data persistence.
- Use **Avalonia UI** for the application.

## API Specification

Hosted at <https://[localurl]/openapi/v1.json> when running in development.

## Code Quality

- Using **csharpier** to auto-format the C# code.
- Using **markdownlint** to validate markdown documentation.

## Testing

- Use **xUnit** for unit testing.
- Use **test containers** for integration testing.
- Use **Playwright** for automation/E2E/UI testing.

## EF Migrations - Cheatsheet

From `cd src/Cronycal`

Using parameters

```shell
--project Cronycal.Data/Cronycal.Data.csproj --startup-project Cronycal/Cronycal.csproj
```

- Check for pending migrations: `dotnet ef migrations has-pending-model-changes`

- Add migration: `dotnet ef migrations add Initial`

- Remove migration: `dotnet ef migrations remove`

- Script migration: `dotnet ef migrations script --idempotent`

- Create/update the database directly: `dotnet ef database update`
