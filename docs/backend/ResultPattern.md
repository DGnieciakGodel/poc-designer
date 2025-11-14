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
public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<GetUserByIdQueryResponse>>
{
    public Task<Result<GetUserByIdQueryResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = InMemoryData.Users.FirstOrDefault(u => u.Id == request.Id);
        if (user is null)
            return Task.FromResult(Result<GetUserByIdQueryResponse>.NotFound($"User with ID {request.Id} not found."));
        var response = new GetUserByIdQueryResponse(user.Id, user.Name, user.Email);
        return Task.FromResult(Result<GetUserByIdQueryResponse>.Ok(response));
    }
}
```

## Endpoint Example
```csharp
private static async Task<IResult> GetUserById(int id, IMediator mediator)
{
    var result = await mediator.Send(new GetUserByIdQuery(id));
    return HandleResult(result, StatusCodes.Status200OK);
}

private static IResult HandleResult<T>(Result<T> result, int successStatusCode) where T : notnull
{
    return result switch
    {
        Result<T>.Success success => Results.Ok(success.Data),
        Result<T>.Failure failure => Results.Problem(
            detail: failure.ProblemDetails.Detail,
            title: failure.ProblemDetails.Title,
            statusCode: failure.ProblemDetails.Status,
            type: failure.ProblemDetails.Type,
            extensions: failure.ProblemDetails.Extensions
        ),
        _ => Results.Problem("An unexpected error occurred.", statusCode: 500)
    };
}
```

## Benefits
- Consistent API responses for both success and error cases
- Standardized error format for clients
- No exception-based control flow for validation/business errors
- Easy to extend for new error types or additional metadata

---
For more details, see `Shared/Result.cs` and `Shared/ValidationBehavior.cs`.
