using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.UpdatePoC;

/// <summary>
/// Command to update an existing PoC design.
/// Includes ownership verification to ensure the requesting user owns the PoC.
/// </summary>
/// <param name="PoCId">The ID of the PoC to update.</param>
/// <param name="UserId">The ID of the user making the request (for ownership verification).</param>
/// <param name="Title">The updated title of the PoC (1-255 characters).</param>
/// <param name="Description">The updated description of the PoC.</param>
/// <param name="Content">The updated serialized Puck editor design in JSON format.</param>
public sealed record UpdatePoCCommand(
    int PoCId,
    int UserId,
    string Title,
    string? Description,
    string Content
) : IRequest<Result<UpdatePoCCommandResponse>>;
