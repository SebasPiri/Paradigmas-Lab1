## 1. Scaffold Vertical Slice Project

- [x] 1.1 Create `src/Library.VerticalSlice.Api` (web net8.0)
- [x] 1.2 Update solution file `HackerRank1.sln`

## 2. Feature Slices Implementation

- [x] 2.1 Implement `Features/Auth` slice
- [x] 2.2 Implement `Features/Books` slice
- [x] 2.3 Implement `Features/Libraries` slice

## 3. Infrastructure & Shared Core

- [x] 3.1 Setup `Domain/Entities` (`Book`, `Library`)
- [x] 3.2 Setup `Infrastructure/Data` (`LibraryContext`) and `Infrastructure/Security` (`JwtTokenGenerator`)
- [x] 3.3 Wire DI and Middleware in `Startup.cs`

## 4. Tests & Verification

- [x] 4.1 Update `LibraryService.Integration.Test` to target `Library.VerticalSlice.Api`
- [x] 4.2 Run `dotnet test` and confirm all tests pass
- [x] 4.3 Remove old `HackerRank1` project and duplicate test folders
