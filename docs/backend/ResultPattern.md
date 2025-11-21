# Result Pattern in AttendanceReport Backend

## Overview
This backend uses the Result pattern to standardize API responses and error handling. All MediatR handlers and endpoints return a `Result<T>` type, which encapsulates either a successful response or a failure with detailed problem information.

## Result<T> Structure
- `Result<T>.Success`: Contains the successful response data (`T`).
- `Result<T>.Failure`: Contains a `ProblemDetails` object (RFC 7807) with error information.

### ProblemDetails
- `Type`: URI reference for the error type (RFC 7807)
- `Title`: Short summary of the problem
- `Status`: HTTP status code
- `Detail`: Human-readable explanation
- `Instance`: URI reference for this occurrence
- `Extensions`: Additional error data (e.g., validation errors)

## Validation Behavior
- All requests are validated using FluentValidation in a MediatR pipeline behavior.
- Validation failures are returned as `Result<T>.Failure` with a `ProblemDetails` object containing grouped validation errors (in `Extensions["errors"]`).
- No exceptions are thrown for validation or business logic errors; all errors are returned in a consistent format.

## Handler Example
```csharp
public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginCommandResponse>>
{
    private readonly IAuthenticationService _authService;

    public LoginCommandHandler(IAuthenticationService authService)
    {
        _authService = authService;
    }

    public async Task<Result<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _authService.AuthenticateAsync(request.Username, request.Password);
        if (user is null)
            return Result<LoginCommandResponse>.FailureResult(401, "Unauthorized", "Invalid username or password.");
        
        var token = _authService.GenerateJwtToken(user.Id, user.Username);
        var response = new LoginCommandResponse(token, user.Id, user.Username, 3600);
        return Result<LoginCommandResponse>.Ok(response);
    }
}
```

## Endpoint Example
```csharp
private static async Task<IResult> Login(LoginCommand command, IMediator mediator)
{
    var result = await mediator.Send(command);

    if (result.IsSuccess)
    {
        return Results.Ok(result.Data);
    }

    if (result.StatusCode == 401)
    {
        return Results.Unauthorized();
    }

    return Results.BadRequest(result.ToProblemDetails());
}
```

## Error Response Examples

### Validation Error Response
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Please check the errors property for details.",
  "extensions": {
    "errors": {
      "Username": ["Username is required."],
      "Password": ["Password must be at least 8 characters long."]
    }
  }
}
```

### Not Found Response
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "User not found."
}
```

### Unauthorized Response
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid username or password."
}
```

## Benefits
- Consistent API responses for both success and error cases
- Standardized error format for clients
- No exception-based control flow for validation/business errors
- Easy to extend for new error types or additional metadata

---
For more details, see `Shared/Result.cs` and `Shared/ValidationBehavior.cs`.
