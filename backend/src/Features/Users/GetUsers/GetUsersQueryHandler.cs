using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Users.GetUsers;

/// <summary>
/// Handler for the GetUsers query that retrieves all users from the in-memory store.
/// </summary>
public sealed class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<GetUsersQueryResponse>>
{
    public Task<Result<GetUsersQueryResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = InMemoryData.Users
            .Select(u => new UserDto(u.Id, u.Name, u.Email))
            .ToList();

        var response = new GetUsersQueryResponse(users);
        return Task.FromResult(Result<GetUsersQueryResponse>.Ok(response));
    }
}
