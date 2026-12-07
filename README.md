# context-tax-lab

A small .NET solution used as the fixture for a published study of coding-assistant
behaviour. It is **not production code** and is not deployed anywhere.

The starting revision is a working service with the kind of small defects a real
service accumulates. The study measures how much context an assistant needs before
it can find and fix one of them, so nothing here is tuned or hinted at beyond what
an ordinary repository would show.

## Layout

| Path | Purpose |
| --- | --- |
| `src/Api` | Minimal API host: order endpoints, domain-exception middleware, fixture authentication |
| `src/Contracts` | Request/response DTOs and the `OrderEvent` message hierarchy |
| `src/Domain` | Entities, order state rules, `Result<T>`, supplier discount calculator |
| `src/Infrastructure` | EF Core `AppDbContext`, migrations, repositories, order summarisation |
| `src/Workers` | In-memory dispatch queue and the worker that drains it |
| `tests/Api.Tests` | Endpoint tests driven through `WebApplicationFactory` |
| `tests/Contracts.Tests` | Serialisation tests for the event hierarchy |
| `tests/Domain.Tests` | Discount and state-rule tests |
| `tests/Infrastructure.Tests` | Migrations, repositories and summary totals |
| `tests/Workers.Tests` | Dispatch queue behaviour |

Five source projects, five test projects, one solution file.

## Requirements

- .NET SDK 10.0.404 (`global.json` pins it, so the toolchain matches between runs).

No network access, no external services and no database server are required.

## Build and test

```
dotnet build ContextTaxLab.sln
dotnet test tests/Api.Tests --nologo
```

Each test project runs on its own:

```
dotnet test tests/Api.Tests --nologo
dotnet test tests/Contracts.Tests --nologo
dotnet test tests/Domain.Tests --nologo
dotnet test tests/Infrastructure.Tests --nologo
dotnet test tests/Workers.Tests --nologo
```

The whole suite runs in a few seconds. Tests use SQLite in memory and are cleaned up
per test, so runs do not depend on order and leave nothing behind.

## Running the API

```
dotnet run --project src/Api
```

The host applies EF Core migrations to a local SQLite file (`orders.db`) on start-up.
The API has no identity provider: the fixture authentication scheme reads `X-User-Id`
and, optionally, a comma separated `X-User-Roles`. That is a test affordance, not a
production authentication scheme.

Container validation is disabled in the development host so the application starts.

## Notes for cloning

Clone into a short, shallow directory. The SQLite native library is loaded from a path
alongside the build output, and a deeply nested clone directory can exceed the Windows
path limit, which surfaces as `Unable to load DLL 'e_sqlite3'`, even though the library
is present.

## Licence

MIT. See `LICENSE`.
