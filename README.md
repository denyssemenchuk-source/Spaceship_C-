# Spaceship API

REST API on ASP.NET Core (.NET 10) built with Clean Architecture. Data is persisted in PostgreSQL through EF Core and
covered by integration tests that run against a real PostgreSQL container (Testcontainers).

## Theme and role mapping

**Theme: a space fleet registry.** Spaceships are registered and assigned to one or more fleets; photos of a ship can
be uploaded.

| Role in the requirements | Entity in this project | Notes |
|---|---|---|
| Main entity | `Spaceship` | `Id`, `Title` (unique), `Description`, `CreatedAt`, `UpdatedAt` (nullable), `Attributes` |
| Group entity | `Fleet` | `Id`, `Name` (unique), `CreatedAt` |
| Link entity | `SpaceshipFleet` | join table `spaceship_fleets`, composite primary key (`FleetId`, `SpaceshipId`), no surrogate key |
| Attachment entity | `Attachment` | `Id`, `OriginalName`, `SpaceshipId` (an image of a spaceship) |
| Attributes value object | `SpaceshipAttributes` | nullable `MaxSpeedKmh`, `CrewCapacity`, `FuelType`, `Manufacturer`; owned by `Spaceship`, stored as one `jsonb` column |

Plural nouns used in the routes: `{groups}` = `fleets`, `{items}` = `spaceships`.

## Endpoints

| Method and route | Behaviour | Status codes |
|---|---|---|
| `POST /fleets` | Create a fleet | 201, 400, 409 (name taken) |
| `GET /fleets/{id}` | Get a fleet by id | 200, 400 (empty id), 404 |
| `GET /spaceships` | List all spaceships with their fleets (and images) | 200 |
| `POST /spaceships` | Create a spaceship with a list of fleet ids and optional attributes; sends a notification afterwards | 201, 400, 404 (unknown fleet ids are named in the response), 409 (title taken) |
| `PUT /spaceships` | Update title, description, attributes and re-sync fleet links (body contains `id`); runs in one DB transaction | 200, 400, 404 (spaceship or fleet), 409 (title taken by another spaceship) |
| `DELETE /spaceships/{id}` | Delete a spaceship; links and attachments are removed by cascade | 204, 400, 404 |
| `POST /spaceships/{id}/images` | Upload a file (`multipart/form-data`, field `file`); stored at `{spaceshipId}/{attachmentId}{extension}` | 201, 400, 404 |

Every validation failure (DTO binding as well as the MediatR validation pipeline) is returned as `400` with a
`ValidationProblemDetails` body. Other errors are mapped to HTTP in one place
(`src/Api/Modules/Errors`): `AlreadyExists` → 409, `NotFound` / `FleetsNotFound` → 404, `Unhandled` → 500.

## Architecture

```
src/
  Domain/          entities, strongly-typed ids, value objects
  Application/     commands, handlers, validators, pipeline behaviours, interfaces, error types
  Infrastructure/  EF Core DbContext, configurations, migrations, repositories, external services (stubs)
  Api/             controllers, DTOs, filters, error-to-HTTP mapping, composition root
tests/
  Api.Tests.Integration/  integration tests
  Tests.Common/           test web application factory, base test class, test doubles
  Tests.Data/             test data factories
```

Stack: MediatR 12 (CQRS), FluentValidation, LanguageExt (`Option<T>`, `Either<L, R>`), EF Core + Npgsql (code-first
migrations, snake_case naming), Swagger UI (OpenAPI), xUnit + `WebApplicationFactory` + Testcontainers +
FluentAssertions.

Highlights:

- Write operations are MediatR commands returning `Either<Error, Result>`; business failures are `Left`, never thrown.
- Reads go through query interfaces (`ISpaceshipQueries`, `IFleetQueries`), writes through repositories.
- `UpdateSpaceshipCommand` runs inside a transaction (`ITransactionManager`): commit on `Right`, rollback on `Left`
  or on an exception.
- External services sit behind interfaces in `Application`: `INotificationService` (called after a spaceship is
  created) and `IFileStorage` (attachment uploads). `Infrastructure` contains stub implementations
  (a logging notifier and a local-disk file storage).
- Migrations are applied automatically on application startup.

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (for the local database and for the tests)

## Run the API locally

1. Start PostgreSQL (the defaults match `src/Api/appsettings.Development.json`):

   ```bash
   docker compose up -d
   ```

2. Run the API (migrations are applied on startup):

   ```bash
   dotnet run --project src/Api --launch-profile http
   ```

3. Open Swagger UI at <http://localhost:5177/swagger> (enabled in Development only). Sample requests are in
   `src/Api/Api.http`.

Configuration (`src/Api/appsettings*.json`, can be overridden with environment variables):

| Setting | Description | Default |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string | local dev default in `appsettings.Development.json` |
| `FileStorage:RootPath` | directory for uploaded files | `uploads` |
| `Cors:AllowedOrigins` | allowed origins (empty = any origin) | empty |

For other environments pass the connection string via the environment, e.g.
`ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=..."`. No real secrets are
committed; the credentials in the repository are local development defaults.

## Run the tests

Only the .NET SDK and a running Docker daemon are required. The tests start their own PostgreSQL container with
Testcontainers, so no local database is needed:

```bash
dotnet test
```

## EF Core migrations

Migrations live in `src/Infrastructure/Persistence/Migrations`. To add a new one:

```bash
dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Api --output-dir Persistence/Migrations
```
