using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Auth.GetCurrentUser;

/// <summary>
/// Query to retrieve the current authenticated user's information.
/// The user ID is extracted from the JWT token.
/// </summary>
/// <param name="UserId">The authenticated user's ID from JWT claims.</param>
public sealed record GetCurrentUserQuery(int UserId) : IRequest<Result<GetCurrentUserQueryResponse>>;
