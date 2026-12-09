# City Places API

REST API for a catalog of city places and cafes, built with ASP.NET Core (.NET 10) and Clean Architecture.
The API stores data in PostgreSQL through EF Core and is covered by integration tests that run against a real PostgreSQL container.

## Theme and role mapping

The chosen theme is **“Каталог закладів / кав'ярень міста”**.

| Requirement role | Domain type | Description |
| :--- | :--- | :--- |
| **Main entity** | `Place` | A city place or cafe; has a unique `Title`, description, timestamps, attributes, categories and images. |
| **Group entity** | `Category` | A category of places (e.g. *Кав'ярні*, *Музеї*, *Парки*); unique `Name`. |
| **Link entity** | `PlaceCategory` | Many-to-many join between `Place` and `Category`; composite primary key `(PlaceId, CategoryId)`. |
| **Attachment entity** | `PlaceImage` | An uploaded photo that belongs to one `Place`. |
| **Attributes value object** | `PlaceAttributes` | Owned JSONB object with nullable `District`, `OpeningHours`, `WebsiteUrl` and `Address`. |

The solution is split into four projects:

```
src/Domain            entities, strongly-typed ids, value objects, error types
src/Application       MediatR commands/queries, validators, pipeline behaviours, abstractions
src/Infrastructure    EF Core DbContext, configurations, migrations, repositories, external services
src/Api               controllers, request/response DTOs, validation filter, error mapping, composition root
tests/                integration tests, test factories, seed data and test doubles
```

## Technologies

- .NET 10 / ASP.NET Core controllers
- MediatR 12 (CQRS), FluentValidation, LanguageExt (`Option<T>`, `Either<L, R>`)
- EF Core + Npgsql with snake_case naming and JSONB attributes
- Swagger UI in Development
- xUnit, `WebApplicationFactory`, Testcontainers for PostgreSQL

## Run locally

1. Start PostgreSQL (Docker):

   ```bash
   docker compose up -d
   ```

   Default connection string:

   ```
   Host=localhost;Port=5432;Database=cityplaces;Username=postgres;Password=postgres
   ```

2. Run the API:

   ```bash
   dotnet run --project src/Api/Api.csproj
   ```

   The application applies EF Core migrations automatically at startup.

3. Open Swagger UI:

   ```
   http://localhost:5033/swagger
   ```

## Endpoints

| Method | Route | Description |
| :--- | :--- | :--- |
| `POST` | `/api/categories` | Create a category (409 when the name is taken). |
| `GET` | `/api/categories/{id}` | Get a category by id. |
| `GET` | `/api/places` | List places with their categories. |
| `POST` | `/api/places` | Create a place with category ids and optional attributes. Sends a notification. |
| `PUT` | `/api/places/{id}` | Update a place and re-sync category links in one transaction. |
| `DELETE` | `/api/places/{id}` | Delete a place; links and images are removed by cascade. |
| `POST` | `/api/places/{id}/images` | Upload an image as `multipart/form-data` (`file` field). |

Error mapping: `AlreadyExists → 409`, `NotFound` / `CategoriesNotFound → 404`,
`Unhandled → 500`, validation failures → `400` with `ValidationProblemDetails`.

## Run tests

Docker must be running; the tests start their own PostgreSQL container.

```bash
dotnet test
```
