## Context

Current state: a single `HackerRank1` project (net8.0 Web API) with entities defined inline in `LibraryContext.cs`, services that hold both interface and implementation in one file and reach directly into EF Core, hardcoded auth, a static `TokenGenerator`, and two duplicate integration test projects. Motivation for the migration: see proposal.md.

Key constraints shaping the design:

- Target framework is net8.0; solution already references EF Core 8 / Npgsql 8, JwtBearer, Swashbuckle, Newtonsoft.
- Existing EF migrations exist (`InitialCreate`) and auto-run on startup via `db.Database.Migrate()`.
- Integration tests bootstrap the app via `WebApplicationFactory<Program>` and swap the `DbContext` for in-memory SQLite — that harness must keep working.
- Some service methods (`LibrariesService.Delete`, all of `BookService` except `Get`) currently throw `NotImplementedException`. The tests target them, so the refactor is the natural moment to implement them, but completing CRUD is a behavior change and must remain a separate follow-up unless approved.

## Goals / Non-Goals

**Goals:**
- Create four clean layers with explicit, one-directional dependency flow (API → Application → Domain, and API → Infrastructure for composition root).
- Move all EF Core, DbContext, migrations, and external concerns into Infrastructure.
- Keep controllers thin; they talk to Application services only.
- Preserve the HTTP contract, JWT behavior, CORS, Swagger, and the test harness.
- Normalize namespaces and consolidate the duplicate test projects.

**Non-Goals:**
- Adding new features or completing the `NotImplementedException` CRUD methods (behavior change, out of scope).
- Introducing a CQRS / MediatR style or microservices.
- Replacing EF Core with another ORM.
- Changing the JWT payload shape or auth endpoints.

## Decisions

### D1. Project layout (N-layer, classic layering)

```
HackerRank1.sln
├─ src/
│  ├─ Library.Domain/            # Entities, repository interfaces, enums, domain exceptions
│  ├─ Library.Application/       # Service interfaces + implementations, DTOs, mapping
│  ├─ Library.Infrastructure/    # LibraryContext, repositories, migrations, JwtSettings,
│  │                             #   TokenGenerator (IJwtTokenGenerator impl)
│  └─ Library.Api/               # Program, Startup, Controllers, DI composition root
└─ tests/
   └─ Library.Api.Integration.Tests/   # single integration test project
```

Dependency rules: `Library.Api` → `Library.Application` + `Library.Infrastructure`; `Library.Application` → `Library.Domain`; `Library.Infrastructure` → `Library.Domain`. `Library.Application` never references EF Core.

Rationale: classic N-layer is the lowest-risk target for this codebase, maps 1:1 to the existing concepts, and is easy to grade/defend. Alternatives considered: Clean/Onion (extra project for nothing here), vertical-slice folders (loses the "layer" requirement), and keeping one project (fails the stated goal).

### D2. Repository pattern for data access

Introduce `ILibraryRepository` and `IBookRepository` in Domain; implement in Infrastructure using `LibraryContext`. Services (`Library.Application`) depend on the interfaces, never on `DbContext`. `Get`, `Add`, `Update`, `Delete` mirror current service methods.

Rationale: removes the current direct `DbContext` coupling from service logic and makes Application-layer unit tests possible. Alternatives considered: generic `IRepository<T>` (overkill for two aggregates) and keeping services on `DbContext` (defeats the purpose).

### D3. Entities move to Domain; DbContext to Infrastructure

`Book` and `Library` move to `Library.Domain/Entities/`. `LibraryContext` moves to Infrastructure and references Domain entities. Migrations move with `LibraryContext` into Infrastructure so `Migrate()` and `Add-Migration` continue to work.

Rationale: DbContext is a persistence concern. Migrations must live in the assembly that owns `LibraryContext`. Risk: `Add-Migration` must run against the Infrastructure project — note in tasks.

### D4. Auth split: IJwtTokenGenerator + real User source

`TokenGenerator` becomes `JwtTokenGenerator : IJwtTokenGenerator` in Infrastructure. `JwtSettings` (a config POCO) moves to Infrastructure as well, bound in the API composition root and passed to the generator. `IAuthenticationService`/`AuthenticationService` move to Application; its hardcoded credential check is preserved verbatim for now (no behavior change).

Rationale: token generation is an external/infrastructure concern; keeping the hardcoded auth avoids accidental behavior changes during the refactor.

### D5. DI wiring in the API composition root

`Startup.ConfigureServices` registers: Domain/Application service interfaces → Application implementations, repository interfaces → Infrastructure implementations, `IJwtTokenGenerator` → `JwtTokenGenerator`, and the `LibraryContext` via `UseNpgsql` with the existing connection string and retry policy. JWT bearer validation and CORS config stay as-is.

Rationale: all wiring lives in one place; layers stay decoupled. Alternative considered: a `DependencyInjection` extension class per project (cleaner, can be added later without behavior change).

### D6. Consolidate test projects

Keep `LibraryService.Integration.Test` (it has the proper xunit + `Mvc.Testing` setup and references the web project) as `Library.Api.Integration.Tests`, referencing `Library.Api`. Delete the `IntegrationTest/` project and its `.csproj`/`.sln` entry. Fix version mismatches: `Mvc.Testing` 6.0 and `EfCore.Sqlite` 6.0 against a net8 app should be bumped to 8.x. The test harness swaps `LibraryContext` for in-memory SQLite via `ConfigureServices`; this still works because `DbContextOptions` are overridden at test time.

Rationale: two near-identical projects are a maintenance hazard and one (`IntegrationTest`) lacks a test SDK. Alternatives considered: keeping both (duplication) or merging into the Api project (mixes test code into src).

### D7. Namespace normalization

Root namespaces become `Library.Domain`, `Library.Application`, `Library.Infrastructure`, `Library.Api` (controllers, Program, Startup). All `HackerRank1.*` and `LibraryService.WebAPI.*` usings are rewritten accordingly.

## Risks / Trade-offs

- [Migrations break if run from wrong project] → Add-Migration/dotnet-ef commands must target `Library.Infrastructure`; existing migration files move with the context.
- [Integration tests fail after project rename] → `WebApplicationFactory<Program>` target updates; test csproj ProjectReference points to `Library.Api`; bump `Mvc.Testing`/Sqlite to 8.x to match net8.
- [Large diff makes review hard] → Perform as an additive move-then-wire sequence (create layers first, then delete old project only after API compiles and tests pass).
- [Behavior drift during refactor] → No functional changes; existing tests act as the safety net. Note: tests currently fail on `NotImplementedException` — completing CRUD is deliberately out of scope; the tests that exercise it may remain red unless the user approves that follow-up.
- [Namespace/using churn] → Mechanically rewrite using find/replace, then rely on compiler errors to catch stragglers.

## Migration Plan

1. Scaffold the four projects (dotnet new classlib / web) and add project references per D1.
2. Move entities and repository interfaces to Domain; move `LibraryContext`, migrations, `JwtSettings`, token generator to Infrastructure.
3. Create repository implementations and rewrite Application services to use them.
4. Move controllers/auth into `Library.Api`; rewire `Startup`/DI.
5. Update namespaces across all files.
6. Consolidate tests into `Library.Api.Integration.Tests`; update references and package versions.
7. Delete the old `HackerRank1` and `IntegrationTest` projects from the solution.
8. Build, run `dotnet ef migrations` against Infrastructure to confirm, run the integration suite, and verify Swagger/auth/CORS manually.

Rollback: each step is a commit; reverting the branch restores the old single-project layout. The API contract is unchanged, so no deployment/rollback of running services is needed beyond the normal deploy.

## Open Questions

- None that block design or task breakdown. Package-version bumps for the test project (e.g. 6.0 → 8.0 for `Mvc.Testing`/Sqlite) are assumptions to confirm during apply.
