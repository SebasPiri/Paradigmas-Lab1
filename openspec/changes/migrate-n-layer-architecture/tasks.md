## 1. Scaffold N-layer projects

- [x] 1.1 Create `src/Library.Domain` (classlib) targeting net8.0
- [x] 1.2 Create `src/Library.Application` (classlib) referencing `Library.Domain`
- [x] 1.3 Create `src/Library.Infrastructure` (classlib) referencing `Library.Domain`
- [x] 1.4 Create `src/Library.Api` (web) referencing `Library.Application` and `Library.Infrastructure`
- [x] 1.5 Add all four projects to `HackerRank1.sln`

## 2. Domain layer

- [x] 2.1 Move `Book` and `Library` entities from `LibraryContext.cs` into `Library.Domain/Entities/` (files per entity, root namespace `Library.Domain`)
- [x] 2.2 Add `ILibraryRepository` and `IBookRepository` interfaces in `Library.Domain/Repositories/` mirroring current service methods (Get/Add/Update/Delete)

## 3. Infrastructure layer

- [x] 3.1 Move `LibraryContext` to `Library.Infrastructure/Data/`, referencing Domain entities, root namespace `Library.Infrastructure.Data`
- [x] 3.2 Move existing EF migrations (`Migrations/`) into `Library.Infrastructure`
- [x] 3.3 Implement `LibraryRepository` and `BookRepository` in `Library.Infrastructure/Repositories/` using `LibraryContext` (EF Core, Npgsql packages)
- [x] 3.4 Move `JwtSettings` entity/POCO to `Library.Infrastructure`
- [x] 3.5 Add `IJwtTokenGenerator` interface to Application (or a location invisible to Infrastructure-as-implementation detail) and move `TokenGenerator` → `JwtTokenGenerator` in Infrastructure implementing it

## 4. Application layer

- [x] 4.1 Move `IAuthenticationService`/`AuthenticationService`, `ILibrariesService`/`LibrariesService`, `IBooksService`/`BooksService` to `Library.Application/Services` (interface and implementation in separate files), root namespace `Library.Application`
- [x] 4.2 Move `User`, `BookForm`, `LibraryForm` DTOs to `Library.Application/DTO`
- [x] 4.3 Split service interface implementations into their own files (no more combined interface+class in one file)
- [x] 4.4 Rewrite `LibrariesService`/`BooksService` to depend on `ILibraryRepository`/`IBookRepository` instead of `LibraryContext`
- [x] 4.5 Preserve existing behavior: keep `AuthenticationService` hardcoded credential check verbatim; keep existing `NotImplementedException` methods as-is (CRUD completion out of scope)

## 5. API layer

- [x] 5.1 Move `Program.cs`/`Startup.cs` and `AuthController`, `LibrariesController`, `BooksController` into `Library.Api`, root namespace `Library.Api`
- [x] 5.2 Rewire `Startup.ConfigureServices`: register Application service interfaces, Infrastructure repository interfaces, `IJwtTokenGenerator`, `JwtSettings` binding, and `LibraryContext` via `UseNpgsql` with existing connection string/retry
- [x] 5.3 Keep JWT bearer validation, CORS (`Frontend`), Swagger, and `db.Database.Migrate()` startup behavior identical
- [x] 5.4 Ensure controllers delegate to Application services and never touch `LibraryContext`

## 6. Namespace normalization

- [x] 6.1 Replace all `HackerRank1.*` and `LibraryService.WebAPI.*` usings with the new per-project namespaces
- [x] 6.2 Resolve compiler errors from namespace/using churn until the whole solution builds

## 7. Consolidate tests

- [x] 7.1 Rename `LibraryService.Integration.Test` to `Library.Api.Integration.Tests` and update its ProjectReference to `Library.Api`
- [x] 7.2 Bump `Microsoft.AspNetCore.Mvc.Testing`, `Microsoft.EntityFrameworkCore.Sqlite`, and `Microsoft.EntityFrameworkCore.InMemory` to 8.x to match net8
- [x] 7.3 Update `WebApplicationFactory<Program>` import/namespace reference to the moved `Program`
- [x] 7.4 Delete the duplicate `IntegrationTest/` project and remove it from the solution
- [x] 7.5 Apply the same namespace updates to test code

## 8. Verification

- [x] 8.1 Build the full solution cleanly (`dotnet build`)
- [x] 8.2 Confirm EF migrations resolve against `Library.Infrastructure` (`dotnet ef migrations list --project` / design-time context)
- [x] 8.3 Run the integration test project and confirm the harness boots `Library.Api` with in-memory SQLite
- [x] 8.4 Manually verify Swagger is served and JWT login/`GET /api/libraries`/`GET /api/libraries/{id}/books` behave as before
- [x] 8.5 Delete the old `HackerRank1` project from the solution once the API compiles and tests pass