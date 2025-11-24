namespace AttendanceReport.Backend.Features.PoCs.SearchPoCs;

/// <summary>
/// Response containing search results for PoCs.
/// Includes pagination metadata and the search term used.
/// </summary>
/// <param name="PoCs">List of PoCs matching the search criteria.</param>
/// <param name="TotalCount">Total number of PoCs matching the search.</param>
/// <param name="PageNumber">Current page number.</param>
/// <param name="PageSize">Number of items per page.</param>
/// <param name="TotalPages">Total number of pages.</param>
/// <param name="SearchTerm">The search term that was used.</param>
public sealed record SearchPoCsQueryResponse(
    IReadOnlyList<PoCSearchResult> PoCs,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages,
    string SearchTerm
);

/// <summary>
/// Search result for a single PoC.
/// Does not include full Content field for performance.
/// </summary>
/// <param name="Id">The PoC ID.</param>
/// <param name="Title">The PoC title.</param>
/// <param name="Description">The PoC description.</param>
/// <param name="CreatedAt">When the PoC was created.</param>
/// <param name="UpdatedAt">When the PoC was last updated.</param>
public sealed record PoCSearchResult(
    int Id,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
