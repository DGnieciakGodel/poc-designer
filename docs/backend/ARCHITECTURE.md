# Vertical Slices Architecture with CQRS & Fluent Validation

## Result Pattern & Error Handling

This backend uses a standardized [Result Pattern](./result-pattern.md) for all API responses and error handling. All MediatR handlers and endpoints return a `Result<T>` type, which encapsulates either a successful response or a failure with detailed problem information. See [result-pattern.md](./result-pattern.md) for details and usage examples.

This backend is organized using **Vertical Slices Architecture** with the **CQRS (Command Query Responsibility Segregation)** pattern and **Fluent Validation** for input validation.

## Architecture Overview

### Directory Structure

```
backend/
├── Features/              # Vertical slices organized by feature
│   ├── Auth/              # Authentication features
│   │   ├── RegisterUser/
│   │   ├── Login/
│   │   └── GetCurrentUser/
│   └── PoCs/              # PoC management features
│       ├── CreatePoC/
│       ├── GetPoCById/
│       ├── GetUserPoCs/
│       ├── UpdatePoC/
│       ├── DeletePoC/
│       ├── SearchPoCs/
│       └── DuplicatePoC/
├── Infrastructure/        # Data access and services
│   ├── Data/
│   │   ├── AppDbContext.cs        # EF Core DbContext
│   │   └── Models/                # Domain models (User, PoC)
│   └── Services/
│       ├── AuthenticationService.cs  # Password hashing & JWT
│       └── IAuthenticationService.cs
├── Shared/                # Cross-cutting concerns
│   ├── Result.cs          # Result pattern for responses
│   └── ValidationBehavior.cs  # MediatR validation pipeline
├── Endpoints/             # API endpoint definitions (extension methods)
│   ├── AuthEndpoints.cs   # Authentication endpoints
│   └── PoCEndpoints.cs    # PoC management endpoints
├── Migrations/            # Entity Framework migrations
└── Program.cs             # Minimal API setup & DI configuration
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

Endpoints are defined in the `Endpoints/` directory as extension methods (e.g., `AuthEndpoints.cs`, `PoCEndpoints.cs`).
This keeps `Program.cs` focused on service registration and startup logic, while endpoint logic is grouped by domain/feature.

**Benefits:**
- Cleaner `Program.cs` (startup and DI only)
- Endpoints grouped by feature for maintainability
- Easy to add new endpoint groups (just create new extension class)
- Consistent error handling and authorization checks across endpoints
- User ID extracted from JWT claims in a centralized helper method

**Authorization Pattern:**
All endpoints in `PoCEndpoints.cs` require JWT authentication and extract the user ID from JWT claims:
```csharp
var group = app.MapGroup("/api/pocs")
    .WithTags("PoCs")
    .RequireAuthorization();  // Applies to all endpoints in group
```

## Available Endpoints

For comprehensive endpoint documentation including request/response examples, authentication details, and cURL examples, see [Endpoints Documentation](./endpoints.md).

**Quick Reference:**

### Authentication
- `POST /api/auth/register` - Create new user account
- `POST /api/auth/login` - Login and receive JWT token
- `GET /api/auth/me` - Get current user information

### PoC Management
- `GET /api/pocs` - List user's PoCs (paginated)
- `GET /api/pocs/{id}` - Get PoC by ID
- `POST /api/pocs` - Create new PoC
- `PUT /api/pocs/{id}` - Update PoC
- `DELETE /api/pocs/{id}` - Delete PoC
- `GET /api/pocs/search` - Search PoCs by title and description
- `POST /api/pocs/{id}/duplicate` - Duplicate an existing PoC

## Adding New Features

### Example: Add a new command `DuplicatePoC`

1. **Create feature directory**:
   ```
   backend/Features/PoCs/DuplicatePoC/
   ```

2. **Create Command** (`DuplicatePoCCommand.cs`):
   ```csharp
   using AttendanceReport.Backend.Shared;
   using MediatR;

   namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

   public sealed record DuplicatePoCCommand(
       int SourcePoCId,
       int UserId,
       string? NewTitle = null
   ) : IRequest<Result<DuplicatePoCCommandResponse>>;
   ```

3. **Create Response** (`DuplicatePoCCommandResponse.cs`):
   ```csharp
   namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

   public sealed record DuplicatePoCCommandResponse(
       int Id,
       string Title,
       DateTime CreatedAt
   );
   ```

4. **Create Handler** (`DuplicatePoCCommandHandler.cs`):
   ```csharp
   using AttendanceReport.Backend.Infrastructure.Data;
   using AttendanceReport.Backend.Infrastructure.Data.Models;
   using AttendanceReport.Backend.Shared;
   using MediatR;
   using Microsoft.EntityFrameworkCore;

   namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

   public sealed class DuplicatePoCCommandHandler : IRequestHandler<DuplicatePoCCommand, Result<DuplicatePoCCommandResponse>>
   {
       private readonly AppDbContext _context;
       private readonly TimeProvider _timeProvider;

       public DuplicatePoCCommandHandler(AppDbContext context, TimeProvider timeProvider)
       {
           _context = context;
           _timeProvider = timeProvider;
       }

       public async Task<Result<DuplicatePoCCommandResponse>> Handle(
           DuplicatePoCCommand request,
           CancellationToken cancellationToken)
       {
           // Retrieve source PoC
           var sourcePoc = await _context.PoCs
               .FirstOrDefaultAsync(p => p.Id == request.SourcePoCId, cancellationToken);

           if (sourcePoc is null)
               return Result<DuplicatePoCCommandResponse>.NotFound("Source PoC not found.");

           // Verify ownership of source PoC
           if (sourcePoc.UserId != request.UserId)
           {
               return Result<DuplicatePoCCommandResponse>.FailureResult(
                   403,
                   "Forbidden",
                   "You do not have permission to duplicate this PoC."
               );
           }

           // Create duplicate
           var now = _timeProvider.GetUtcNow().DateTime;
           var newPoC = new PoC
           {
               UserId = request.UserId,
               Title = request.NewTitle ?? $"{sourcePoc.Title} (Copy)",
               Description = sourcePoc.Description,
               Content = sourcePoc.Content,
               CreatedAt = now,
               UpdatedAt = now
           };

           _context.PoCs.Add(newPoC);
           await _context.SaveChangesAsync(cancellationToken);

           return new Result<DuplicatePoCCommandResponse>.Success(
               new DuplicatePoCCommandResponse(newPoC.Id, newPoC.Title, newPoC.CreatedAt),
               201
           );
       }
   }
   ```

5. **Create Validator** (`DuplicatePoCCommandValidator.cs`):
   ```csharp
   using FluentValidation;

   namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

   public sealed class DuplicatePoCCommandValidator : AbstractValidator<DuplicatePoCCommand>
   {
       public DuplicatePoCCommandValidator()
       {
           RuleFor(c => c.SourcePoCId)
               .GreaterThan(0)
               .WithMessage("Source PoC ID must be valid.");

           RuleFor(c => c.UserId)
               .GreaterThan(0)
               .WithMessage("User ID must be valid.");

           RuleFor(c => c.NewTitle)
               .MaximumLength(255)
               .When(c => c.NewTitle is not null)
               .WithMessage("New title must not exceed 255 characters.");
       }
   }
   ```

6. **Add endpoint** in `PoCEndpoints.cs` (in `Endpoints/`):
   ```csharp
   group.MapPost("/{id:int}/duplicate", DuplicatePoC)
       .WithName("DuplicatePoC")
       .Produces<DuplicatePoCCommandResponse>(StatusCodes.Status201Created)
       .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
       .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
       .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
       .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
       .WithSummary("Duplicate an existing PoC");

   private static async Task<IResult> DuplicatePoC(
       HttpContext httpContext,
       IMediator mediator,
       int id,
       DuplicatePoCRequest request)
   {
       var userId = GetUserIdFromContext(httpContext);
       if (userId is null)
           return Results.Unauthorized();

       var command = new DuplicatePoCCommand(id, userId.Value, request.NewTitle);
       var result = await mediator.Send(command);

       if (result.IsSuccess)
           return Results.Created($"/api/pocs/{result.Data!.Id}", result.Data);

       return result.StatusCode switch
       {
           403 => Results.Json(result.ToProblemDetails(), statusCode: 403),
           404 => Results.NotFound(result.ToProblemDetails()),
           _ => Results.BadRequest(result.ToProblemDetails())
       };
   }
   ```

## Technology Stack

- **ASP.NET Core 10.0**: Web framework with minimal APIs
- **Entity Framework Core 10.0**: ORM with SQLite provider
- **MediatR (v12.4.1)**: CQRS mediator library
- **FluentValidation (v11.9.2)**: Validation framework
- **System.IdentityModel.Tokens.Jwt**: JWT token generation and validation
- **System.Security.Cryptography**: Password hashing (PBKDF2 with SHA256)
- **TimeProvider**: Abstraction for time operations (testable)

## Development

### Run the server
```bash
cd backend
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5241`
- HTTPS: `https://localhost:7204`
- Swagger/OpenAPI: `http://localhost:5241/swagger`

### Build
```bash
dotnet build
```

### Database
The SQLite database file (`poc-designer-dev.db`) is automatically created on first run.
Migrations are applied automatically at startup.

## Dependency Injection

Key services registered in `Program.cs`:

```csharp
// TimeProvider singleton for consistent, testable time operations
builder.Services.AddSingleton(TimeProvider.System);

// Database context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString)
);

// MediatR for CQRS pattern
builder.Services.AddMediatR(config =>
    config.RegisterServicesFromAssembly(typeof(Program).Assembly)
);

// FluentValidation with automatic pipeline behavior
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Authentication services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
```

## Notes

- All handlers use `TimeProvider` for consistent, testable time operations
- The validation pipeline automatically runs on all requests before handlers are invoked
- Each feature slice is completely independent and can be developed/tested in isolation
- PoC ownership is enforced: users can only access/modify their own PoCs (403 Forbidden)
- Passwords are hashed using PBKDF2 with SHA256 (10,000 iterations, 16-byte salt)
- JWT tokens include the user ID in the `sub` claim for authorization
