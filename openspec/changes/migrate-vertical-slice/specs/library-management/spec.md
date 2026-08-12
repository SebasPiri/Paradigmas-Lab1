# Spec: Library Management API (Vertical Slice Architecture)

## Requirements & Endpoints

### 1. Books API
- `POST /api/libraries/{libraryId}/books`
  - Adds a new book to the designated library.
  - Returns `201 Created` with the created book payload.
  - Returns `404 Not Found` if the specified library ID does not exist.
- `GET /api/libraries/{libraryId}/books`
  - Retrieves the collection of books belonging to the given library ID.
  - Returns `200 OK` with the book array.
  - Returns `404 Not Found` if the specified library ID does not exist.

### 2. Libraries API
- `DELETE /api/libraries/{libraryId}`
  - Deletes the specified library and cascading books.
  - Returns `204 No Content` on success.
  - Returns `404 Not Found` if the library ID does not exist.

### 3. Authentication API
- `POST /login`
  - Validates hardcoded credentials (`admin` / `1234`).
  - Returns `200 OK` with JWT bearer token.
  - Returns `401 Unauthorized` for invalid credentials.
