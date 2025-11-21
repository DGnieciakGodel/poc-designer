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

- [ ] **Create PoC** (requires auth)
  - `CreatePoCCommand` (UserId, Title, Description, Content)
  - `CreatePoCCommandHandler`
  - `CreatePoCCommandValidator` (Title required, Content valid JSON)
  - `CreatePoCCommandResponse` (Id, Title, CreatedAt)
  - Endpoint: `POST /api/pocs`
  - Auto-populate CreatedAt/UpdatedAt, associate with authenticated user

- [ ] **Get PoC by ID** (requires auth, ownership check)
  - `GetPoCByIdQuery` (PoCId)
  - `GetPoCByIdQueryHandler`
  - `GetPoCByIdQueryValidator`
  - `GetPoCByIdQueryResponse` (full PoC details + Content)
  - Endpoint: `GET /api/pocs/{id}`
  - Only return if owned by current user

- [ ] **List User's PoCs** (requires auth, paginated)
  - `GetUserPoCsQuery` (UserId, PageNumber=1, PageSize=10)
  - `GetUserPoCsQueryHandler`
  - `GetUserPoCsQueryValidator`
  - `GetUserPoCsQueryResponse` (List<PoCResponseDto>, TotalCount, PageNumber, PageSize)
  - Endpoint: `GET /api/pocs?page=1&pageSize=10`
  - Return only PoCs owned by authenticated user
  - Support sorting by CreatedAt (default: descending)

- [ ] **Update PoC** (requires auth, ownership check)
  - `UpdatePoCCommand` (PoCId, UserId, Title, Description, Content)
  - `UpdatePoCCommandHandler`
  - `UpdatePoCCommandValidator`
  - `UpdatePoCCommandResponse` (Id, Title, UpdatedAt)
  - Endpoint: `PUT /api/pocs/{id}`
  - Update UpdatedAt timestamp
  - Return 403 Forbidden if not owned by current user

- [ ] **Delete PoC** (requires auth, ownership check)
  - `DeletePoCCommand` (PoCId, UserId)
  - `DeletePoCCommandHandler`
  - `DeletePoCCommandValidator`
  - Endpoint: `DELETE /api/pocs/{id}`
  - Return 204 No Content on success
  - Return 403 Forbidden if not owned by current user

### 3.2 PoC Search & Filter
- [ ] **Search PoCs**
  - `SearchPoCsQuery` (UserId, SearchTerm, PageNumber, PageSize)
  - `SearchPoCsQueryHandler` (search Title and Description)
  - `SearchPoCsQueryResponse` (List<PoCResponseDto>, TotalCount, PageNumber, PageSize)
  - Endpoint: `GET /api/pocs/search?q=term&page=1&pageSize=10`

### 3.3 PoC Duplication
- [ ] **Duplicate PoC**
  - `DuplicatePoCCommand` (SourcePoCId, UserId, NewTitle=null)
  - `DuplicatePoCCommandHandler` (copy all fields, generate new timestamps)
  - `DuplicatePoCCommandValidator`
  - `DuplicatePoCCommandResponse` (Id, Title, CreatedAt)
  - Endpoint: `POST /api/pocs/{id}/duplicate`
  - Return 403 Forbidden if source not owned by current user

---

## Phase 4: Endpoints & API Organization

### 4.1 Endpoint Groups
Create separate endpoint extension classes in `Endpoints/`:

- [ ] **AuthEndpoints.cs** (Register, Login, GetCurrentUser)
- [ ] **PoCEndpoints.cs** (CRUD, Search, Duplicate operations)

Update `Program.cs`:
```csharp
app.MapAuthEndpoints();
app.MapPoCEndpoints();
```

### 4.2 Endpoint Response Handling
- [ ] Update `EndpointHelpers.cs` to handle:
  - 200 OK (Get operations)
  - 201 Created (Create operations) with Location header
  - 204 No Content (Delete operations)
  - 400 Bad Request (Validation errors)
  - 401 Unauthorized (Auth required)
  - 403 Forbidden (Ownership check failed)
  - 404 Not Found
  - 500 Internal Server Error

### 4.3 Authorization Middleware
- [ ] Create authorization helper to extract UserId from JWT claims
- [ ] Add `[Authorize]` equivalent for minimal APIs using extension methods
- [ ] Implement ownership check helpers for PoC endpoints

---

## Phase 5: Data Validation & Error Handling

### 5.1 Validators
Create validators for all commands/queries using FluentValidation:

- [ ] **Authentication Validators**
  - RegisterUserCommandValidator (Username 3-50 chars, strong password, valid email)
  - LoginCommandValidator (Username/Password required)

- [ ] **PoC Validators**
  - CreatePoCCommandValidator (Title required 1-255 chars, Content valid JSON)
  - UpdatePoCCommandValidator (same as Create)
  - DeletePoCCommandValidator (PoCId > 0, UserId > 0)
  - GetUserPoCsQueryValidator (PageNumber > 0, PageSize > 0 and <= 50)
  - SearchPoCsQueryValidator (SearchTerm 1-100 chars, pagination)
  - DuplicatePoCCommandValidator (SourcePoCId > 0, UserId > 0)

### 5.2 Error Response Standardization
- [ ] Ensure all errors follow RFC 7807 ProblemDetails format
- [ ] Include validation error details in Extensions["errors"]
- [ ] Provide meaningful, user-friendly error messages
- [ ] Log all errors appropriately (future: integrate logging framework)

---

## Phase 6: Configuration & Startup

### 6.1 Update Program.cs
- [ ] Register DbContext with DI
- [ ] Configure Entity Framework Core
- [ ] Add Database migration on startup
- [ ] Configure JWT authentication
- [ ] Add authorization policies if needed
- [ ] Register all feature services

### 6.2 appsettings Configuration
- [ ] **appsettings.json** (production defaults)
  ```json
  {
    "ConnectionStrings": {
      "DefaultConnection": "Data Source=poc-designer.db"
    },
    "Jwt": {
      "SecretKey": "your-production-secret-key",
      "Issuer": "poc-designer",
      "Audience": "poc-designer-client",
      "ExpirationMinutes": 60
    },
    "Cors": {
      "AllowedOrigins": ["https://your-frontend-domain.com"]
    }
  }
  ```

- [ ] **appsettings.Development.json** (development overrides)
  ```json
  {
    "ConnectionStrings": {
      "DefaultConnection": "Data Source=poc-designer-dev.db"
    },
    "Jwt": {
      "SecretKey": "dev-secret-key-change-in-production",
      "ExpirationMinutes": 1440
    },
    "Cors": {
      "AllowedOrigins": ["http://localhost:5173"]
    }
  }
  ```

### 6.3 Logging & Diagnostics (Optional for MVP)
- [ ] Configure logging (appsettings)
- [ ] Add request/response logging middleware
- [ ] Log all authentication attempts
- [ ] Log database errors

---

## Phase 7: Testing

### 7.1 Unit Tests
Create tests in `tests/backend.tests/`:

- [ ] **Authentication Tests**
  - RegisterUserCommandHandler (success, duplicate username, invalid email)
  - LoginCommandHandler (success, invalid credentials)
  - Password hashing/verification

- [ ] **PoC CRUD Tests**
  - CreatePoC (success, validation failures)
  - GetPoC (success, not found, unauthorized)
  - ListPoCs (pagination, filtering)
  - UpdatePoC (success, not found, unauthorized)
  - DeletePoC (success, not found, unauthorized)
  - DuplicatePoC (success, not found, unauthorized)

- [ ] **Validator Tests**
  - All validators with valid/invalid inputs

### 7.2 Integration Tests (Optional for MVP)
- [ ] Full endpoint tests with DbContext
- [ ] Auth flow (register → login → authenticated request)
- [ ] PoC ownership enforcement

---

## Phase 8: Deployment & Documentation

### 8.1 Documentation
- [ ] Update `docs/backend/ARCHITECTURE.md` with new structure
- [ ] Create API documentation (endpoints, request/response examples)
- [ ] Document authentication flow
- [ ] Document ownership/authorization model
- [ ] Database schema documentation

### 8.2 Migration Strategy
- [ ] Create migration from mocked User data (if needed)
- [ ] Document database setup for new installations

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

---

## Implementation Priority (Recommended Order)

### Must Have (MVP)
1. Database setup + migrations
2. User registration & login
3. PoC CRUD (Create, Read, Update, Delete)
4. User authentication/authorization

### Nice to Have (Phase 2)
1. PoC search functionality
2. PoC duplication
3. Unit tests
4. API documentation

### Future (Phase 3+)
1. Integration tests
2. Logging framework
3. Rate limiting
4. Advanced filtering/sorting
5. Export functionality
6. Collaborative features

---

## Success Criteria

- [ ] All endpoints return proper HTTP status codes
- [ ] JWT authentication required for PoC operations
- [ ] Users can only access their own PoCs
- [ ] Validation errors return RFC 7807 formatted responses
- [ ] Database persists data across app restarts
- [ ] 80%+ code coverage for critical business logic
- [ ] API responses documented with examples
- [ ] CORS configured for frontend communication
