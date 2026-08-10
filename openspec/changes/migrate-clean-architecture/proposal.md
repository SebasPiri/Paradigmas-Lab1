## Why

The original solution is structured as a single ASP.NET Core project (`HackerRank1`) mixing domain entities, database context, authentication, and HTTP endpoints. Implementing Clean Architecture isolates domain logic and application use-cases from framework concerns, infrastructure details, and UI layers following Uncle Bob's Clean Architecture principles.

## What Changes

- Create projects under `src/`:
  - **`Library.Clean.Domain`**: Core business entities (`Book`, `Library`) and repository abstractions (`ILibraryRepository`, `IBookRepository`). Zero external dependencies.
  - **`Library.Clean.Application`**: Use cases, application services (`IBooksUseCase`, `ILibrariesUseCase`, `IAuthenticationUseCase`), DTOs, and interface abstractions. Depends only on `Domain`.
  - **`Library.Clean.Infrastructure`**: Persistence (`LibraryContext`), repositories implementation (`LibraryRepository`, `BookRepository`), JWT token generator. Implements `Domain` and `Application` interfaces.
  - **`Library.Clean.Api`**: Controllers (`AuthController`, `LibrariesController`, `BooksController`), `Program.cs`, `Startup.cs`, Dependency Injection wiring.
- Preserve full HTTP API contract (endpoints, status codes 200/201/204/404, payloads, JWT authentication).
- Consolidate integration tests to test `Library.Clean.Api`.

## Capabilities

### New Capabilities
None — structural refactor to Clean Architecture.

### Modified Capabilities
None — existing API behavior remains identical.

## Impact

- Solution updated to net8.0 Clean Architecture structure.
- All integration tests pass against the new Clean API composition root.
