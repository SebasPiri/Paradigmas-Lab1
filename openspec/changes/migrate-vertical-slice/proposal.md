## Why

Traditional layered architecture separates code horizontally by technical layers (Controllers, Services, Repositories). Vertical Slice Architecture organizes the application vertically around business features (slices). Each slice encapsulates its own request, response, handler, and persistence logic, minimizing coupling between unrelated features and maximizing cohesion within features.

## What Changes

- Reorganize the project into a Vertical Slice structure under `src/Library.VerticalSlice.Api`:
  - `Features/Auth/`: Login request, JWT token generation handler, authentication endpoint.
  - `Features/Books/`: Get books by library feature, add book to library feature.
  - `Features/Libraries/`: Get libraries feature, add/update library feature, delete library feature.
  - `Infrastructure/`: Shared DB context (`LibraryContext`) and security services (`JwtTokenGenerator`).
  - `Domain/`: Core domain models (`Book`, `Library`).
- Retain exact HTTP API routes, JSON payloads, and response status codes (200, 201, 204, 404).
- Update integration test suite to verify the Vertical Slice composition root.

## Capabilities

### New Capabilities
None — architectural refactor to Vertical Slice.

### Modified Capabilities
None — existing API behavior remains identical.

## Impact

- High cohesion per feature slice, enabling independent feature changes.
- Integration tests pass 100% against the Vertical Slice API.
