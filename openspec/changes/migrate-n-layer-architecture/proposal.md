## Why

The entire solution lives in a single ASP.NET Core Web API project with mixed concerns: entities defined inline in the DbContext, controllers that reach directly into EF Core, auth hardcoded inside a service, and two overlapping test projects. This makes the code hard to test in isolation, hard to extend, and couples the API to the data access details. Migrating to a N-layer (layered) architecture separates concerns, centralizes domain rules, and decouples the web layer from persistence.

## What Changes

- Split the solution into N projects (layers), each with a single responsibility:
  - **Library.Domain**: entities, domain interfaces, enums, exceptions.
  - **Library.Application**: business logic / services, use-case orchestration, DTO mapping.
  - **Library.Infrastructure**: EF Core `DbContext`, repositories, migrations, JWT token generation, external concerns.
  - **Library.Api** (renamed from `HackerRank1`): `Program`/`Startup`, controllers, DI wiring.
- Move `Book` and `Library` entities out of `LibraryContext.cs` into the Domain layer's `Entities` folder.
- Introduce explicit repositories (`ILibraryRepository`, `IBookRepository`) in Domain, implemented in Infrastructure, replacing direct `DbContext` access in services.
- Move `TokenGenerator` into Infrastructure; keep it behind an interface (`IJwtTokenGenerator`) so API depends on abstraction.
- Move `JwtSettings` into the appropriate layer (Infrastructure or Domain shared config) and register binding in the API composition root.
- Convert inline service interfaces (defined in same `.cs` file as implementation) into separate files / projects.
- Resolve the two duplicate test projects: keep one integration test project referencing `Library.Api`, remove the stale/duplicate one.
- Normalize namespaces (drop `HackerRank1.*` and mixed `LibraryService.*` naming) to match the new project names.
- Keep controllers thin: delegate to Application-layer services, never touch `DbContext`/repositories directly.
- Preserve existing HTTP contract (routes, verbs, JSON shape, JWT auth, CORS policy) — **no external API behavior changes**.

## Capabilities

### New Capabilities

None — this is a pure structural refactor. The externally observable API contract (endpoints, payloads, auth, status codes) remains unchanged.

### Modified Capabilities

None — no existing `openspec/specs` exist and no behavioral requirements change. This change sets `skip_specs: true` because only internal organization changes.

## Impact

- **Projects touched**: `HackerRank1` split into `Library.Domain`, `Library.Application`, `Library.Infrastructure`, and an API project; two test projects consolidated into one.
- **Dependencies**: EF Core, Npgsql, JwtBearer, Swashbuckle moved to the layers that use them; `Microsoft.AspNetCore.Mvc.Testing` aligned to a matching version in the test project.
- **Namespaces**: `LibraryService.WebAPI.*` and `HackerRank1.*` replaced with consistent per-project namespaces.
- **Potential breaking points to verify**: `Startup.ConfigureServices` DI registrations, `DbContextOptions`/connection string wiring, migration discovery (migrations move to Infrastructure), Swagger, and the integration test harness (`WebApplicationFactory<Program>` reference target).