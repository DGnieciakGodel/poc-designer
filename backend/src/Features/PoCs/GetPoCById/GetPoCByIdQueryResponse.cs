namespace AttendanceReport.Backend.Features.PoCs.GetPoCById;

/// <summary>
/// Response containing full PoC details including the design content.
/// </summary>
/// <param name="Id">The unique identifier of the PoC.</param>
/// <param name="Title">The title of the PoC.</param>
/// <param name="Description">The description of the PoC.</param>
/// <param name="Content">Serialized Puck editor design in JSON format.</param>
/// <param name="CreatedAt">The timestamp when the PoC was created.</param>
/// <param name="UpdatedAt">The timestamp when the PoC was last updated.</param>
public sealed record GetPoCByIdQueryResponse(
    int Id,
    string Title,
    string? Description,
    string Content,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
