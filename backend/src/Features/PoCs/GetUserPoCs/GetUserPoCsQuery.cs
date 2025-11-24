using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.GetUserPoCs;

/// <summary>
/// Query to retrieve a paginated list of PoCs owned by the authenticated user.
/// </summary>
/// <param name="UserId">The ID of the user whose PoCs to retrieve.</param>
/// <param name="PageNumber">The page number (1-based indexing). Default: 1.</param>
/// <param name="PageSize">The number of PoCs per page. Default: 10.</param>
public sealed record GetUserPoCsQuery(
    int UserId,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<GetUserPoCsQueryResponse>>;
