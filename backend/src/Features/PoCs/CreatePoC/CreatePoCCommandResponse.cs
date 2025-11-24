namespace AttendanceReport.Backend.Features.PoCs.CreatePoC;

/// <summary>
/// Response returned after successfully creating a PoC.
/// </summary>
/// <param name="Id">The unique identifier of the created PoC.</param>
/// <param name="Title">The title of the created PoC.</param>
/// <param name="Description">The description of the created PoC.</param>
/// <param name="CreatedAt">The timestamp when the PoC was created.</param>
public sealed record CreatePoCCommandResponse(
    int Id,
    string Title,
    string? Description,
    DateTime CreatedAt
);
