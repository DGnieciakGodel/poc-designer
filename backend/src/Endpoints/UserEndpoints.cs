using AttendanceReport.Backend.Features.Users.GetUsers;
using AttendanceReport.Backend.Features.Users.GetUserById;
using AttendanceReport.Backend.Features.Users.CreateUser;
using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Endpoints;

/// <summary>
/// Endpoints for user management operations.
/// </summary>
public static class UserEndpoints
{
    /// <summary>
    /// Registers all user-related endpoints to the application.
    /// </summary>
    public static void MapUserEndpoints(this WebApplication app)
    {
        var usersGroup = app.MapGroup("/api/users").WithTags("Users");

        usersGroup.MapGet("/", GetUsers)
            .WithName("GetUsers")
            .Produces<GetUsersQueryResponse>()
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        usersGroup.MapGet("/{id}", GetUserById)
            .WithName("GetUserById")
            .Produces<GetUserByIdQueryResponse>()
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound);

        usersGroup.MapPost("/", CreateUser)
            .WithName("CreateUser")
            .Produces<CreateUserCommandResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
    }

    /// <summary>
    /// GET /api/users
    /// Retrieves all users from the system.
    /// </summary>
    private static async Task<IResult> GetUsers(IMediator mediator)
    {
        var result = await mediator.Send(new GetUsersQuery());
        return EndpointHelpers.HandleResult(result, StatusCodes.Status200OK);
    }

    /// <summary>
    /// GET /api/users/{id}
    /// Retrieves a specific user by their ID.
    /// </summary>
    private static async Task<IResult> GetUserById(int id, IMediator mediator)
    {
        var result = await mediator.Send(new GetUserByIdQuery(id));
        return EndpointHelpers.HandleResult(result, StatusCodes.Status200OK);
    }

    /// <summary>
    /// POST /api/users
    /// Creates a new user in the system.
    /// </summary>
    private static async Task<IResult> CreateUser(CreateUserCommand command, IMediator mediator)
    {
        var result = await mediator.Send(command);
        return EndpointHelpers.HandleResult(result, StatusCodes.Status201Created, "/api/users/{id}");
    }
}
