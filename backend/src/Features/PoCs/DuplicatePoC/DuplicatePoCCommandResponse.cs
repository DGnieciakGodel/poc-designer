namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

/// <summary>
/// Response returned after successfully duplicating a PoC.
/// </summary>
/// <param name="Id">The ID of the newly created PoC.</param>
/// <param name="Title">The title of the duplicated PoC.</param>
/// <param name="Description">The description of the duplicated PoC.</param>
/// <param name="CreatedAt">When the duplicate was created.</param>
public sealed record DuplicatePoCCommandResponse(
    int Id,
    string Title,
    string? Description,
    DateTime CreatedAt
);
