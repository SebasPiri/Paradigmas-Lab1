## Architecture Design: Vertical Slice Architecture

### Feature Slices Layout

```
src/Library.VerticalSlice.Api/
├── Features/
│   ├── Auth/
│   │   └── AuthController.cs
│   ├── Books/
│   │   ├── BookForm.cs
│   │   └── BooksController.cs
│   └── Libraries/
│       ├── LibraryForm.cs
│       └── LibrariesController.cs
├── Infrastructure/
│   ├── Data/
│   │   └── LibraryContext.cs
│   └── Security/
│       ├── JwtSettings.cs
│       └── JwtTokenGenerator.cs
├── Domain/
│   └── Entities/
│       ├── Book.cs
│       └── Library.cs
├── Program.cs
└── Startup.cs
```

Each Feature slice directly orchestrates its required data access and business logic without passing through artificial layers.
