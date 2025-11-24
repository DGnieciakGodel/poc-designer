using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.SearchPoCs;

/// <summary>
/// Query to search PoCs by title and description.
/// Returns paginated results filtered by search term.
/// </summary>
/// <param name="UserId">The ID of the user performing the search.</param>
/// <param name="SearchTerm">The search term to filter PoCs by title and description.</param>
/// <param name="PageNumber">The page number (1-based).</param>
/// <param name="PageSize">The number of items per page.</param>
public sealed record SearchPoCsQuery(
    int UserId,
    string SearchTerm,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<SearchPoCsQueryResponse>>;
