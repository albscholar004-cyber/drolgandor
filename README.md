# Drol Gandor — Backend (Sprint 1)

Clean Architecture ASP.NET Core 9 backend: JWT auth, registration with
automatic player profile + starter village generation, PostgreSQL via
EF Core, Redis, Docker, Swagger, health checks.

## Projects

- `DrolGandor.Domain` — entities, enums. No dependencies on anything.
- `DrolGandor.Application` — MediatR commands/queries, FluentValidation,
  Result pattern, interfaces implemented by Infrastructure.
- `DrolGandor.Infrastructure` — EF Core DbContext, repositories, JWT/
  password/village-generation services, Redis, health checks.
- `DrolGandor.Api` — controllers, Program.cs, Swagger, DI wiring.

## Local development (without Docker)

1. Start Postgres and Redis (or run `docker compose up postgres redis -d`).
2. Update `src/DrolGandor.Api/appsettings.Development.json` or user-secrets
   with your connection strings / JWT secret if different from defaults.
3. Create the initial migration and apply it:

```bash
cd src/DrolGandor.Api
dotnet tool install --global dotnet-ef   # once, if not already installed
dotnet ef migrations add InitialCreate \
  --project ../DrolGandor.Infrastructure \
  --startup-project . \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project ../DrolGandor.Infrastructure \
  --startup-project .
```

Migrations also auto-apply on API startup (see `Program.cs`), so step 3's
`database update` is optional for local dev but recommended the first time
so you can inspect the generated SQL/schema before running the API.

4. Run the API:

```bash
dotnet run --project src/DrolGandor.Api
```

Swagger UI: `https://localhost:<port>/swagger`
Health check: `GET /health`

## Docker

```bash
docker compose up --build
```

This starts Postgres, Redis, and the API (migrations applied automatically
on container startup). API available at `http://localhost:8080`.

**Before deploying anywhere real**, override `Jwt__Secret` with a strong
random value (32+ bytes) via environment variable or a secrets manager —
never rely on the placeholder in `appsettings.json`.

## Endpoints (Sprint 1)

| Method | Route                | Auth | Description |
|--------|-----------------------|------|-------------|
| POST   | `/api/auth/register`  | No   | Creates user + player profile + starter village, returns tokens |
| POST   | `/api/auth/login`     | No   | Returns access + refresh token pair |
| POST   | `/api/auth/refresh`   | No   | Rotates refresh token, returns new pair |
| GET    | `/api/players/me`     | Yes  | Current player's profile, level, village, buildings |
| GET    | `/health`             | No   | Postgres + Redis health |

## Starter village (Sprint 1)

Every new player receives, at level 1, on fixed grid coordinates:
`TribalHall`, `EssenceExtractor`, `SpiritGrove`, `BeastRanch`, plus
500 Essence and 500 Spirit. See `VillageGeneratorService`.

## Explicitly out of scope for Sprint 1

Combat, monsters, PvP, matchmaking, building upgrade timers/costs,
resource production ticks. These come in later sprints once the
foundation here is stable.
