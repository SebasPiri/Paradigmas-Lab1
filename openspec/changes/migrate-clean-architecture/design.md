## Architecture Design: Clean Architecture

### Dependency Graph

```
[ Library.Clean.Api ] ---> [ Library.Clean.Application ] ---> [ Library.Clean.Domain ]
         |                              ^
         v                              |
[ Library.Clean.Infrastructure ] -------+
```

1. **`Library.Clean.Domain`**: Contains core entities (`Book`, `Library`) and domain interfaces (`ILibraryRepository`, `IBookRepository`).
2. **`Library.Clean.Application`**: Defines use-cases/application services, DTOs (`BookForm`, `LibraryForm`, `User`), and security abstractions (`IJwtTokenGenerator`).
3. **`Library.Clean.Infrastructure`**: Implements persistence (`LibraryContext`, `LibraryRepository`, `BookRepository`) and security (`JwtTokenGenerator`).
4. **`Library.Clean.Api`**: Handles HTTP requests, controllers (`AuthController`, `LibrariesController`, `BooksController`), and configures DI in `Startup.cs`.
