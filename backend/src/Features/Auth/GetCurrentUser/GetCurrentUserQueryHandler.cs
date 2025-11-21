using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.Auth.GetCurrentUser;

/// <summary>
/// Handler for GetCurrentUserQuery.
/// Retrieves the current authenticated user's information.
/// </summary>
public sealed class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<GetCurrentUserQueryResponse>>
{
    private readonly AppDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the GetCurrentUserQueryHandler.
    /// </summary>
    public GetCurrentUserQueryHandler(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Handles retrieving the current authenticated user's information.
    /// </summary>
    /// <returns>A Result containing the user's info, or an error if user is not found.</returns>
    public async Task<Result<GetCurrentUserQueryResponse>> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        var user = _dbContext.Users.FirstOrDefault(u => u.Id == request.UserId);
        if (user is null)
        {
            return Result<GetCurrentUserQueryResponse>.FailureResult(
                statusCode: 404,
                title: "User Not Found",
                message: $"User with ID {request.UserId} not found.");
        }

        return Result<GetCurrentUserQueryResponse>.Ok(new GetCurrentUserQueryResponse(user.Id, user.Username, user.Email, user.CreatedAt));
    }
}
