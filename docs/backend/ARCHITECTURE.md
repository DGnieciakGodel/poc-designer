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

### Get All Users
```http
GET /api/users
```
**Response** (200 OK):
```json
{
  "users": [
    {
      "id": 1,
      "name": "John Doe",
      "email": "john@example.com"
    },
    {
      "id": 2,
      "name": "Jane Smith",
      "email": "jane@example.com"
    }
  ]
}
```

### Get User by ID
```http
GET /api/users/{id}
```
**Validation**: ID must be greater than 0

**Response** (200 OK):
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john@example.com"
}
```

**Response** (404 Not Found):
```json
{
  "message": "User with ID X not found."
}
```

### Create User
```http
POST /api/users
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com"
}
```

**Validation Rules**:
- `Name`: Required, minimum 2 characters
- `Email`: Required, valid email format

**Response** (201 Created):
```json
{
  "id": 3,
  "name": "John Doe",
  "email": "john@example.com"
}
```

**Response** (400 Bad Request) - Validation Errors:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": [
      "Name is required."
    ],
    "Email": [
      "Email must be a valid email address."
    ]
  }
}
```

## Adding New Features

### Example: Add a new query `GetUsersByName`

1. **Create feature directory**:
   ```
   backend/Features/Users/GetUsersByName/
   ```

2. **Create Query** (`GetUsersByNameQuery.cs`):
   ```csharp
   using MediatR;

   namespace AttendanceReport.Backend.Features.Users.GetUsersByName;

   public sealed record GetUsersByNameQuery(string Name) : IRequest<GetUsersByNameQueryResponse>;
   ```

3. **Create Response** (`GetUsersByNameQueryResponse.cs`):
   ```csharp
   namespace AttendanceReport.Backend.Features.Users.GetUsersByName;

   public sealed record GetUsersByNameQueryResponse(IEnumerable<UserDto> Users);
   public sealed record UserDto(int Id, string Name, string Email);
   ```

4. **Create Handler** (`GetUsersByNameQueryHandler.cs`):
   ```csharp
   using MediatR;
   using AttendanceReport.Backend.Shared;

   namespace AttendanceReport.Backend.Features.Users.GetUsersByName;

   public sealed class GetUsersByNameQueryHandler : IRequestHandler<GetUsersByNameQuery, GetUsersByNameQueryResponse>
   {
       public Task<GetUsersByNameQueryResponse> Handle(GetUsersByNameQuery request, CancellationToken cancellationToken)
       {
           var users = InMemoryData.Users
               .Where(u => u.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase))
               .Select(u => new UserDto(u.Id, u.Name, u.Email))
               .ToList();

           return Task.FromResult(new GetUsersByNameQueryResponse(users));
       }
   }
   ```

5. **Create Validator** (`GetUsersByNameQueryValidator.cs`):
   ```csharp
   using FluentValidation;

   namespace AttendanceReport.Backend.Features.Users.GetUsersByName;

   public sealed class GetUsersByNameQueryValidator : AbstractValidator<GetUsersByNameQuery>
   {
       public GetUsersByNameQueryValidator()
       {
           RuleFor(q => q.Name)
               .NotEmpty()
               .WithMessage("Name is required.");
       }
   }
   ```

6. **Add endpoint** in a new or existing endpoints extension (e.g., `UserEndpoints.cs` in `Endpoints/`):
   ```csharp
   usersGroup.MapGet("/search", GetUsersByName)
     .WithName("GetUsersByName")
     .Produces<GetUsersByNameQueryResponse>();

   private static async Task<GetUsersByNameQueryResponse> GetUsersByName(string name, IMediator mediator)
   {
     return await mediator.Send(new GetUsersByNameQuery(name));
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
