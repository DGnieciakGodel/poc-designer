# Vertical Slices Architecture with CQRS & Fluent Validation

## Result Pattern & Error Handling

This backend uses a standardized [Result Pattern](./ResultPattern.md) for all API responses and error handling. All MediatR handlers and endpoints return a `Result<T>` type, which encapsulates either a successful response or a failure with detailed problem information. See [ResultPattern.md](./ResultPattern.md) for details and usage examples.

This backend is organized using **Vertical Slices Architecture** with the **CQRS (Command Query Responsibility Segregation)** pattern and **Fluent Validation** for input validation.

## Architecture Overview

### Directory Structure

```
backend/
├── Features/              # Vertical slices organized by feature
│   └── Users/
│       ├── GetUsers/      # Query: Get all users
│       ├── GetUserById/   # Query: Get user by ID
│       └── CreateUser/    # Command: Create new user
├── Shared/                # Cross-cutting concerns
│   ├── InMemoryData.cs    # Mock data store
│   └── ValidationBehavior.cs  # MediatR validation pipeline
├── Endpoints/             # API endpoint definitions (extension methods)
│   └── UserEndpoints.cs   # User-related endpoints
└── Program.cs             # Minimal API setup (service registration only)
```


### Key Principles

1. **Vertical Slices**: Each feature is self-contained with its own:
   - Query/Command (request objects)
   - Handler (business logic)
   - Validator (input validation)
   - Response (output objects)

2. **CQRS Pattern**:
   - **Queries**: Read-only operations that don't modify state (e.g., `GetUsersQuery`, `GetUserByIdQuery`)
   - **Commands**: Operations that modify state (e.g., `CreateUserCommand`)
   - All routed through MediatR for consistent handling

3. **Fluent Validation**:
   - Each command/query has a dedicated validator inheriting from `AbstractValidator<T>`
   - Automatic validation through MediatR pipeline behavior
   - Clear, fluent rule definitions


## Endpoint Organization

Endpoints are now defined in the `Endpoints/` directory as extension methods (e.g., `UserEndpoints.cs`).
This keeps `Program.cs` focused on service registration and startup logic, while endpoint logic is grouped by domain/feature.

**Benefits:**
- Cleaner `Program.cs` (startup only)
- Endpoints grouped by feature for maintainability
- Easy to add new endpoint groups (just add a new extension class)

## Available Endpoints

### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Validation Rules**:
- `Username`: Required, 3-50 characters, must be unique
- `Email`: Required, valid email format
- `Password`: Required, minimum 8 characters, must contain uppercase, lowercase, numbers, and special characters
- `ConfirmPassword`: Must match Password

**Response** (201 Created):
```json
{
  "id": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "createdAt": "2025-11-21T10:00:00Z"
}
```

**Response** (400 Bad Request) - Validation Errors:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Please check the errors property for details.",
  "errors": {
    "Username": ["Username must be between 3 and 50 characters."],
    "Email": ["Email must be a valid email address."],
    "Password": ["Password must contain uppercase, lowercase, numbers, and special characters."]
  }
}
```

### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "john_doe",
  "password": "SecurePassword123!"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 1,
  "username": "john_doe",
  "expiresIn": 3600
}
```

**Response** (401 Unauthorized):
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid username or password."
}
```

### Get Current User
```http
GET /api/auth/me
Authorization: Bearer <jwt_token>
```

**Response** (200 OK):
```json
{
  "id": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "createdAt": "2025-11-21T10:00:00Z"
}
```

**Response** (401 Unauthorized):
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Authorization token is missing or invalid."
}
```

**Response** (404 Not Found):
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "User not found."
}
```

## Adding New Features

### Example: Add a new command `LogoutUser`

1. **Create feature directory**:
   ```
   backend/Features/Auth/Logout/
   ```

2. **Create Command** (`LogoutCommand.cs`):
   ```csharp
   using MediatR;

   namespace AttendanceReport.Backend.Features.Auth.Logout;

   public sealed record LogoutCommand(int UserId) : IRequest<Result<LogoutCommandResponse>>;
   ```

3. **Create Response** (`LogoutCommandResponse.cs`):
   ```csharp
   namespace AttendanceReport.Backend.Features.Auth.Logout;

   public sealed record LogoutCommandResponse(string Message);
   ```

4. **Create Handler** (`LogoutCommandHandler.cs`):
   ```csharp
   using MediatR;
   using AttendanceReport.Backend.Shared;

   namespace AttendanceReport.Backend.Features.Auth.Logout;

   public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result<LogoutCommandResponse>>
   {
       public Task<Result<LogoutCommandResponse>> Handle(LogoutCommand request, CancellationToken cancellationToken)
       {
           // In a real scenario, you might invalidate tokens in a blacklist
           var response = new LogoutCommandResponse("Successfully logged out.");
           return Task.FromResult(Result<LogoutCommandResponse>.Ok(response));
       }
   }
   ```

5. **Create Validator** (`LogoutCommandValidator.cs`):
   ```csharp
   using FluentValidation;

   namespace AttendanceReport.Backend.Features.Auth.Logout;

   public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
   {
       public LogoutCommandValidator()
       {
           RuleFor(c => c.UserId)
               .GreaterThan(0)
               .WithMessage("User ID must be valid.");
       }
   }
   ```

6. **Add endpoint** in `AuthEndpoints.cs` (in `Endpoints/`):
   ```csharp
   group.MapPost("/logout", Logout)
       .WithName("Logout")
       .Produces<LogoutCommandResponse>(StatusCodes.Status200OK)
       .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
       .RequireAuthorization()
       .WithSummary("Logout the current user");

   private static async Task<IResult> Logout(HttpContext httpContext, IMediator mediator)
   {
       var userIdClaim = httpContext.User.FindFirst("sub") 
           ?? httpContext.User.FindFirst("userId")
           ?? httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

       if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
           return Results.Unauthorized();

       var result = await mediator.Send(new LogoutCommand(userId));
       return result.IsSuccess ? Results.Ok(result.Data) : Results.BadRequest(result.ToProblemDetails());
   }
   ```

## Technology Stack

- **MediatR (v12.4.1)**: CQRS mediator library
- **FluentValidation (v11.9.2)**: Validation framework
- **ASP.NET Core Minimal APIs**: Lightweight API pattern
- **In-Memory Data Store**: For demonstration (replace with Entity Framework Core for production)

## Development

### Run the server
```bash
cd backend
dotnet run
```

The API will be available at `http://localhost:5241`

### Build
```bash
dotnet build
```

## Notes

- The current implementation uses an in-memory list for data storage
- For production use, integrate Entity Framework Core with a real database
- The validation pipeline automatically runs on all requests before handlers are invoked
- Each feature slice is completely independent and can be developed/tested in isolation
