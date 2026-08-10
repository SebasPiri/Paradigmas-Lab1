## 1. Scaffold Clean Architecture Projects

- [x] 1.1 Create `src/Library.Clean.Domain` (classlib net8.0)
- [x] 1.2 Create `src/Library.Clean.Application` (classlib net8.0) referencing `Domain`
- [x] 1.3 Create `src/Library.Clean.Infrastructure` (classlib net8.0) referencing `Domain` and `Application`
- [x] 1.4 Create `src/Library.Clean.Api` (web net8.0) referencing `Application` and `Infrastructure`
- [x] 1.5 Update `HackerRank1.sln` to include the clean projects

## 2. Domain & Application Layers

- [x] 2.1 Add Domain entities (`Book`, `Library`) and Repository interfaces in `Domain`
- [x] 2.2 Add DTOs and Application use cases in `Application`

## 3. Infrastructure & API Layers

- [x] 3.1 Implement `LibraryContext`, `LibraryRepository`, `BookRepository`, and `JwtTokenGenerator` in `Infrastructure`
- [x] 3.2 Implement Controllers and Startup DI wiring in `Api`

## 4. Tests & Verification

- [x] 4.1 Update `LibraryService.Integration.Test` to target `Library.Clean.Api`
- [x] 4.2 Run `dotnet test` and confirm all tests pass
- [x] 4.3 Remove old `HackerRank1` project and duplicate test folders
