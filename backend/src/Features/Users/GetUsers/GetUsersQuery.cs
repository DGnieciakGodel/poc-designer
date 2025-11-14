using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Users.GetUsers;

/// <summary>
/// Query to retrieve all users from the system.
/// </summary>
public sealed record GetUsersQuery : IRequest<Result<GetUsersQueryResponse>>;
