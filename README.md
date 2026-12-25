# cronycal

A perpetually unfinished web application to track which books I'm reading.

> [!WARNING]
> **This is not a real application!** It doesn't really work. It will likely
> never be in a finished state. It's a dummy project I'm hacking on
> and using to learn stuff.

## Development

- It should be an **ASP.NET Core 11** website.
- Use **ASP.NET Core Identity** to implement self-contained authn and authz.
- Use **EF Core** with **SQLite** for data persistence.
- Use **Razor Pages** for UI or possibly **Vue.js** if I want SPA behaviours.
- Consider **Axios** as a possible alternative to plain "fetch" for AJAX requests.
- Think about using **Tailwind CSS** for UI styling.

## Code Quality

- Using **csharpier** to auto-format the C# code.
- Using **markdownlint** to validate markdown documentation.

## Testing

- Use **xUnit** for unit testing.
- Use **test containers** for integration testing.
- Use **Playwright** for automation/E2E/UI testing.

## EF Migrations - Cheatsheet

From `cd src/Cronycal/Cronycal`:

- Add migration: `dotnet ef migrations add Initial --context Cronycal.Data.BooksContext`

- Remove migration: `dotnet ef migrations remove --context Cronycal.Data.BooksContext`

- Script migration: `dotnet ef migrations script --idempotent --context Cronycal.Data.BooksContext`

- Create/update the database directly: `dotnet ef database update --context Cronycal.Data.BooksContext`
