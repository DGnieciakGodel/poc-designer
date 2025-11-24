using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.DeletePoC;

/// <summary>
/// Command to delete an existing PoC design.
/// Includes ownership verification to ensure the requesting user owns the PoC.
/// </summary>
/// <param name="PoCId">The ID of the PoC to delete.</param>
/// <param name="UserId">The ID of the user making the request (for ownership verification).</param>
public sealed record DeletePoCCommand(
    int PoCId,
    int UserId
) : IRequest<Result<Unit>>;
