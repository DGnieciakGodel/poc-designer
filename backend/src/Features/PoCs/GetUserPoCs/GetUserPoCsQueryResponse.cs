namespace AttendanceReport.Backend.Features.PoCs.GetUserPoCs;

/// <summary>
/// Response containing a paginated list of PoCs without full content.
/// </summary>
/// <param name="PoCs">List of PoC summaries.</param>
/// <param name="TotalCount">Total number of PoCs available for this user.</param>
/// <param name="PageNumber">Current page number.</param>
/// <param name="PageSize">Number of items per page.</param>
public sealed record GetUserPoCsQueryResponse(
    IReadOnlyList<PoCSummaryDto> PoCs,
    int TotalCount,
    int PageNumber,
    int PageSize
)
{
    /// <summary>
    /// Calculates the total number of pages based on total count and page size.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

/// <summary>
/// DTO representing a PoC summary without the full content.
/// </summary>
/// <param name="Id">The unique identifier of the PoC.</param>
/// <param name="Title">The title of the PoC.</param>
/// <param name="Description">The description of the PoC.</param>
/// <param name="CreatedAt">The timestamp when the PoC was created.</param>
/// <param name="UpdatedAt">The timestamp when the PoC was last updated.</param>
public sealed record PoCSummaryDto(
    int Id,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
