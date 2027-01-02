# sample-aspire-postgresql

[![Build & Test](https://github.com/gordon-hung/sample-aspire-postgresql/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-postgresql/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-aspire-postgresql) [![codecov](https://codecov.io/gh/gordon-hung/sample-aspire-postgresql/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-aspire-postgresql) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-aspire-postgresql&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-aspire-postgresql) [![OSV-Scanner](https://github.com/gordon-hung/sample-aspire-postgresql/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-postgresql/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A .NET Aspire sample that stores users in **PostgreSQL** through the Aspire PostgreSQL Entity Framework Core integration (`Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`). The integration registers the `DbContext` with connection pooling, automatic retries, health checks, logging and telemetry. The Aspire app host starts PostgreSQL (with pgAdmin); the Web API applies the EF Core migrations and seeds a user at startup.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.PostgreSQL`, `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`)
- Entity Framework Core 11 with Npgsql and `EFCore.NamingConventions` (snake_case)
- MediatR 12.5.0 (the last Apache-2.0 release; MediatR 13+ requires a commercial licence)
- BCrypt.Net-Next for password hashing
- xUnit, NSubstitute and the EF Core InMemory provider

## Project structure

| Project | Responsibility |
|---|---|
| `SampleAspirePostgreSQL.AppHost` | Aspire app host. Adds the `postgresdb` server (with pgAdmin) and the `NpgsqlConnection` database, then the RESTful project with `AddDotnetProject`. The `username` and `password` parameters come from `appsettings.json` (local development values). |
| `SampleAspirePostgreSQL.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience. |
| `SampleAspirePostgreSQL.MigrationEntry` | `PostgresContext`, the `dbo.users` entity configuration and the EF Core migrations. |
| `SampleAspirePostgreSQL.RESTful` | Web API. Applies migrations, seeds `Gordon_Hung` and serves `UsersController` through MediatR. |
| `SampleAspirePostgreSQL.Core` | Application layer: MediatR handlers and the repository, hasher and id generator abstractions. |
| `SampleAspirePostgreSQL.Repositories` | EF Core `UserRepository`, BCrypt `PasswordHasher` and base-36 `UserIdGenerator`. |
| `*.UnitTest` | Unit tests for Core, Repositories (EF Core InMemory, plus a check that the migrations match the runtime model) and the RESTful controllers. No PostgreSQL server is needed. |

## API

| Route | Description |
|---|---|
| `GET /api/users/new-id` | Generate a new user id. |
| `POST /api/users` | Add a user (`userName`, `password`); the username is stored in lowercase. |
| `GET /api/users/{id}/id` | Get a user by id. |
| `GET /api/users/{username}/username` | Get a user by username. |
| `GET /info` | Host information. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project SampleAspirePostgreSQL.AppHost
```

To add a migration (requires the `dotnet-ef` tool; the design-time factory reads `ConnectionStrings:NpgsqlConnection` from `SampleAspirePostgreSQL.MigrationEntry/appsettings.json`):

```bash
dotnet ef migrations add <Name> --project SampleAspirePostgreSQL.MigrationEntry
```

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
