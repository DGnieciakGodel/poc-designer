using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Users.GetUserById;

/// <summary>
/// Query to retrieve a specific user by their identifier.
/// </summary>
public sealed record GetUserByIdQuery(int Id) : IRequest<Result<GetUserByIdQueryResponse>>;
