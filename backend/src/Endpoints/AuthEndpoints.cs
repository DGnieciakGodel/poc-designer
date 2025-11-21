using AttendanceReport.Backend.Features.Auth.GetCurrentUser;
using AttendanceReport.Backend.Features.Auth.Login;
using AttendanceReport.Backend.Features.Auth.RegisterUser;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace AttendanceReport.Backend.Endpoints;

/// <summary>
/// Authentication endpoints for user registration, login, and getting current user info.
/// </summary>
public static class AuthEndpoints
{
    /// <summary>
    /// Maps all authentication endpoints to the application.
    /// </summary>
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/register", RegisterUser)
            .WithName("Register")
            .Produces<RegisterUserCommandResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Register a new user account");

        group.MapPost("/login", Login)
            .WithName("Login")
            .Produces<LoginCommandResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Login and receive JWT token");

        group.MapGet("/me", GetCurrentUser)
            .WithName("GetCurrentUser")
            .Produces<GetCurrentUserQueryResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .RequireAuthorization()
            .WithSummary("Get current authenticated user information");
    }

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    private static async Task<IResult> RegisterUser(
        RegisterUserCommand command,
        IMediator mediator)
    {
        var result = await mediator.Send(command);

        if (result.IsSuccess)
        {
            return Results.Created($"/api/auth/me", result.Data);
        }

        return Results.BadRequest(result.ToProblemDetails());
    }

    /// <summary>
    /// Authenticates a user and returns a JWT token.
    /// </summary>
    private static async Task<IResult> Login(
        LoginCommand command,
        IMediator mediator)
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

    /// <summary>
    /// Gets the current authenticated user's information.
    /// Requires a valid JWT token in the Authorization header.
    /// </summary>
    private static async Task<IResult> GetCurrentUser(
        HttpContext httpContext,
        IMediator mediator)
    {
        // Check if user is authenticated
        if (httpContext.User?.Identity?.IsAuthenticated != true)
        {
            return Results.Unauthorized();
        }

        // Extract user ID from JWT claims
        // Try multiple claim types to find the user ID
        var userIdClaim = httpContext.User.FindFirst("sub") 
            ?? httpContext.User.FindFirst("userId")
            ?? httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Results.Unauthorized();
        }

        var result = await mediator.Send(new GetCurrentUserQuery(userId));

        if (result.IsSuccess)
        {
            return Results.Ok(result.Data);
        }

        if (result.StatusCode == 404)
        {
            return Results.NotFound(result.ToProblemDetails());
        }

        return Results.BadRequest(result.ToProblemDetails());
    }
}
