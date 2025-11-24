using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.CreatePoC;

/// <summary>
/// Command to create a new PoC design for the authenticated user.
/// </summary>
/// <param name="UserId">The ID of the user creating the PoC.</param>
/// <param name="Title">The title of the PoC (1-255 characters).</param>
/// <param name="Description">Optional description providing context about the PoC.</param>
/// <param name="Content">Serialized Puck editor design in JSON format.</param>
public sealed record CreatePoCCommand(
    int UserId,
    string Title,
    string? Description,
    string Content
) : IRequest<Result<CreatePoCCommandResponse>>;
