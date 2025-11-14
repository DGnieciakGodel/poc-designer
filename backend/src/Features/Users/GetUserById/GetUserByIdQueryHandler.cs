using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Users.GetUserById;

/// <summary>
/// Handler for the GetUserById query that retrieves a single user from the in-memory store.
/// </summary>
public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<GetUserByIdQueryResponse>>
{
    public Task<Result<GetUserByIdQueryResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = InMemoryData.Users.FirstOrDefault(u => u.Id == request.Id);

        if (user is null)
        {
            return Task.FromResult(Result<GetUserByIdQueryResponse>.NotFound($"User with ID {request.Id} not found."));
        }

        var response = new GetUserByIdQueryResponse(user.Id, user.Name, user.Email);
        return Task.FromResult(Result<GetUserByIdQueryResponse>.Ok(response));
    }
}
