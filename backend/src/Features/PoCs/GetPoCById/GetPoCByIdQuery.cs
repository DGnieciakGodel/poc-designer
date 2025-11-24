using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.GetPoCById;

/// <summary>
/// Query to retrieve a specific PoC by its ID.
/// Includes ownership verification to ensure the requesting user owns the PoC.
/// </summary>
/// <param name="PoCId">The ID of the PoC to retrieve.</param>
/// <param name="UserId">The ID of the user making the request (for ownership verification).</param>
public sealed record GetPoCByIdQuery(
    int PoCId,
    int UserId
) : IRequest<Result<GetPoCByIdQueryResponse>>;
