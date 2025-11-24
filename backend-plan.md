# PoC Designer - Backend Implementation Plan

## Project Overview
Backend for PoC Designer application - a fullstack web app for creating proof-of-concept designs using Puck React visual editor. Built with ASP.NET Core 10.0 using Vertical Slices Architecture with CQRS pattern.

**Current State**: User management endpoints are mocked with in-memory data storage.

---

## Phase 1: Core Data Infrastructure

### 1.1 Database Setup (Entity Framework Core + SQLite)
- [x] Add `Microsoft.EntityFrameworkCore` NuGet packages (SQLite provider)
- [x] Create `Infrastructure/Data/AppDbContext.cs` with:
  - Users DbSet
  - PoCs DbSet
  - Migrations support
- [x] Add connection string to `appsettings.Development.json`
- [x] Create initial migration: `Migration_InitialCreate`
- [x] Update `Program.cs` to register DbContext and run migrations on startup

**Dependencies**: 
- EntityFrameworkCore (>= 10.0)
- EntityFrameworkCore.Sqlite

### 1.2 Domain Models
Create domain models in `Infrastructure/Data/Models/`:

- [x] **User Model**
  ```
  - Id (int, PK)
  - Username (string, unique)
  - Email (string)
  - PasswordHash (string)
  - CreatedAt (DateTime)
  - UpdatedAt (DateTime)
  - PoCs (ICollection<PoC>)
  ```

- [x] **PoC Model**
  ```
  - Id (int, PK)
  - UserId (int, FK)
  - Title (string)
  - Description (string, nullable)
  - Content (string) // Serialized Puck design JSON
  - CreatedAt (DateTime)
  - UpdatedAt (DateTime)
  - User (User navigation)
  ```

- [x] **DbContext Configuration**
  - Foreign key relationships
  - Unique constraints (Username)
  - Default values for timestamps

### 1.3 DTOs Layer
Create DTOs in `Features/` for each feature:

- [x] **User DTOs**
  - `CreateUserDto` (Username, Email, Password)
  - `UserResponseDto` (Id, Username, Email, CreatedAt)
  - `LoginRequestDto` (Username, Password)
  - `LoginResponseDto` (Token, User info)

- [x] **PoC DTOs**
  - `CreatePoCDto` (Title, Description, Content)
  - `UpdatePoCDto` (Title, Description, Content)
  - `PoCResponseDto` (Id, Title, Description, CreatedAt, UpdatedAt)
  - `PoCDetailResponseDto` (includes full Content)

---

## Phase 2: Authentication & Authorization

### 2.1 User Authentication Service
Create `Infrastructure/Services/AuthenticationService.cs`:

- [x] Password hashing/verification (PBKDF2 algorithm via `System.Security.Cryptography`)
  - Hash function: SHA256
  - Iterations: 10,000
  - Salt: 16 bytes (128 bits)
  - Derived key: 32 bytes (256 bits)
  - Format: `{iterations}${salt}${hash}` for storage
- [x] JWT token generation and validation
- [x] User registration logic
- [x] User login logic

**Dependencies**:
- System.Security.Cryptography (built-in .NET)
- System.IdentityModel.Tokens.Jwt (JWT)

### 2.2 JWT Configuration
- [x] Add JWT settings to `appsettings.json`:
  - SecretKey
  - Issuer
  - Audience
  - ExpirationMinutes
- [x] Update `Program.cs` to register authentication/authorization:
  - Add JWT bearer scheme
  - Add authorization policies
- [x] Create middleware/extension for extracting user from token

### 2.3 User Management Features
Create vertical slices under `Features/Auth/`:

- [x] **Register User**
  - `RegisterUserCommand` (Username, Email, Password, ConfirmPassword)
  - `RegisterUserCommandHandler`
  - `RegisterUserCommandValidator` (unique username, password strength, email format)
  - `RegisterUserCommandResponse` (UserId, Username, Email)
  - Endpoint: `POST /api/auth/register`

- [x] **Login**
  - `LoginCommand` (Username, Password)
  - `LoginCommandHandler`
  - `LoginCommandValidator`
  - `LoginCommandResponse` (Token, UserId, Username, ExpiresIn)
  - Endpoint: `POST /api/auth/login`

- [x] **Get Current User** (requires auth)
  - `GetCurrentUserQuery`
  - `GetCurrentUserQueryHandler`
  - `GetCurrentUserQueryResponse`
  - Endpoint: `GET /api/auth/me`

**Security Considerations**:
- Validate passwords meet minimum requirements (8+ chars, mix of upper/lower/numbers)
- Don't expose user IDs in URL (use JWT sub claim)
- Implement rate limiting for login attempts (future enhancement)
- Hash passwords with salt before storage

---

## Phase 3: PoC Management Features

### 3.1 PoC CRUD Operations
Create vertical slices under `Features/PoCs/`:

- [x] **Create PoC** (requires auth)
  - `CreatePoCCommand` (UserId, Title, Description, Content)
  - `CreatePoCCommandHandler`
  - `CreatePoCCommandValidator` (Title required, Content valid JSON)
  - `CreatePoCCommandResponse` (Id, Title, CreatedAt)
  - Endpoint: `POST /api/pocs`
  - Auto-populate CreatedAt/UpdatedAt, associate with authenticated user

- [x] **Get PoC by ID** (requires auth, ownership check)
  - `GetPoCByIdQuery` (PoCId)
  - `GetPoCByIdQueryHandler`
  - `GetPoCByIdQueryValidator`
  - `GetPoCByIdQueryResponse` (full PoC details + Content)
  - Endpoint: `GET /api/pocs/{id}`
  - Only return if owned by current user

- [x] **List User's PoCs** (requires auth, paginated)
  - `GetUserPoCsQuery` (UserId, PageNumber=1, PageSize=10)
  - `GetUserPoCsQueryHandler`
  - `GetUserPoCsQueryValidator`
  - `GetUserPoCsQueryResponse` (List<PoCResponseDto>, TotalCount, PageNumber, PageSize)
  - Endpoint: `GET /api/pocs?page=1&pageSize=10`
  - Return only PoCs owned by authenticated user
  - Support sorting by CreatedAt (default: descending)

- [x] **Update PoC** (requires auth, ownership check)
  - `UpdatePoCCommand` (PoCId, UserId, Title, Description, Content)
  - `UpdatePoCCommandHandler`
  - `UpdatePoCCommandValidator`
  - `UpdatePoCCommandResponse` (Id, Title, UpdatedAt)
  - Endpoint: `PUT /api/pocs/{id}`
  - Update UpdatedAt timestamp
  - Return 403 Forbidden if not owned by current user

- [x] **Delete PoC** (requires auth, ownership check)
  - `DeletePoCCommand` (PoCId, UserId)
  - `DeletePoCCommandHandler`
  - `DeletePoCCommandValidator`
  - Endpoint: `DELETE /api/pocs/{id}`
  - Return 204 No Content on success
  - Return 403 Forbidden if not owned by current user

### 3.2 PoC Search & Filter
- [x] **Search PoCs**
  - `SearchPoCsQuery` (UserId, SearchTerm, PageNumber, PageSize)
  - `SearchPoCsQueryHandler` (search Title and Description)
  - `SearchPoCsQueryResponse` (List<PoCResponseDto>, TotalCount, PageNumber, PageSize)
  - Endpoint: `GET /api/pocs/search?q=term&pageNumber=1&pageSize=10`

### 3.3 PoC Duplication
- [x] **Duplicate PoC**
  - `DuplicatePoCCommand` (SourcePoCId, UserId, NewTitle=null)
  - `DuplicatePoCCommandHandler` (copy all fields, generate new timestamps)
  - `DuplicatePoCCommandValidator`
  - `DuplicatePoCCommandResponse` (Id, Title, Description, CreatedAt)
  - Endpoint: `POST /api/pocs/{id}/duplicate`
  - Return 403 Forbidden if source not owned by current user

---

## Phase 4: Endpoints & API Organization

### 4.1 Endpoint Groups
Create separate endpoint extension classes in `Endpoints/`:

- [x] **AuthEndpoints.cs** (Register, Login, GetCurrentUser)
- [x] **PoCEndpoints.cs** (CRUD operations)

Update `Program.cs`:
```csharp
app.MapAuthEndpoints();
app.MapPoCEndpoints();
```

### 4.2 Endpoint Response Handling
- [x] Implement endpoint response handling:
  - 200 OK (Get operations)
  - 201 Created (Create operations) with Location header
  - 204 No Content (Delete operations)
  - 400 Bad Request (Validation errors)
  - 401 Unauthorized (Auth required)
  - 403 Forbidden (Ownership check failed)
  - 404 Not Found
  - 500 Internal Server Error

### 4.3 Authorization Middleware
- [x] Create authorization helper to extract UserId from JWT claims
- [x] Add `[Authorize]` equivalent for minimal APIs using extension methods
- [x] Implement ownership check helpers for PoC endpoints

---

## Database Schema

```
Users Table:
├─ Id (PK, int)
├─ Username (string, unique)
├─ Email (string)
├─ PasswordHash (string)
├─ CreatedAt (DateTime)
└─ UpdatedAt (DateTime)

PoCs Table:
├─ Id (PK, int)
├─ UserId (FK, int)
├─ Title (string)
├─ Description (string, nullable)
├─ Content (string, JSON)
├─ CreatedAt (DateTime)
├─ UpdatedAt (DateTime)
└─ Index on (UserId, CreatedAt DESC) for listing query
```

---

## NuGet Dependencies to Add

```xml
<!-- Database -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.0" />

<!-- Authentication -->
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.0.2" />
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.0" />

<!-- Existing (keep) -->
<PackageReference Include="MediatR" Version="12.4.1" />
<PackageReference Include="FluentValidation" Version="11.9.2" />
<PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.2" />
```

---

## API Endpoints Summary

### Authentication (`/api/auth`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/auth/register` | No | Create new user account |
| POST | `/auth/login` | No | Login and get JWT token |
| GET | `/auth/me` | Yes | Get current user info |

### PoCs (`/api/pocs`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/pocs` | Yes | List user's PoCs (paginated) |
| GET | `/pocs/{id}` | Yes | Get PoC details |
| POST | `/pocs` | Yes | Create new PoC |
| PUT | `/pocs/{id}` | Yes | Update PoC |
| DELETE | `/pocs/{id}` | Yes | Delete PoC |
| GET | `/pocs/search?q=...` | Yes | Search PoCs |
| POST | `/pocs/{id}/duplicate` | Yes | Duplicate PoC |
