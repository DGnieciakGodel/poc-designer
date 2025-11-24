using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.SearchPoCs;

/// <summary>
/// Handles searching PoCs by title and description.
/// Performs case-insensitive search across title and description fields.
/// </summary>
public sealed class SearchPoCsQueryHandler : IRequestHandler<SearchPoCsQuery, Result<SearchPoCsQueryResponse>>
{
    private readonly AppDbContext _context;

    public SearchPoCsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<SearchPoCsQueryResponse>> Handle(SearchPoCsQuery request, CancellationToken cancellationToken)
    {
        var searchTermLower = request.SearchTerm.ToLower();

        // Build query with search filter
        var query = _context.PoCs
            .Where(p => p.UserId == request.UserId)
            .Where(p => p.Title.ToLower().Contains(searchTermLower) || 
                       (p.Description != null && p.Description.ToLower().Contains(searchTermLower)));

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Get paginated results
        var poCs = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PoCSearchResult(
                p.Id,
                p.Title,
                p.Description,
                p.CreatedAt,
                p.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        // Calculate total pages
        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        var response = new SearchPoCsQueryResponse(
            poCs,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages,
            request.SearchTerm
        );

        return Result<SearchPoCsQueryResponse>.Ok(response);
    }
}
