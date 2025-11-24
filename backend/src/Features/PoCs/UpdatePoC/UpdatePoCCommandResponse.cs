namespace AttendanceReport.Backend.Features.PoCs.UpdatePoC;

/// <summary>
/// Response returned after successfully updating a PoC.
/// </summary>
/// <param name="Id">The unique identifier of the updated PoC.</param>
/// <param name="Title">The updated title of the PoC.</param>
/// <param name="Description">The updated description of the PoC.</param>
/// <param name="UpdatedAt">The timestamp when the PoC was last updated.</param>
public sealed record UpdatePoCCommandResponse(
    int Id,
    string Title,
    string? Description,
    DateTime UpdatedAt
);
