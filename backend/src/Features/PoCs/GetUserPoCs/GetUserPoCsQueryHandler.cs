using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.GetUserPoCs;

/// <summary>
/// Handles retrieval of a paginated list of PoCs for the specified user.
/// PoCs are ordered by creation date descending (newest first).
/// </summary>
public sealed class GetUserPoCsQueryHandler : IRequestHandler<GetUserPoCsQuery, Result<GetUserPoCsQueryResponse>>
{
    private readonly AppDbContext _context;

    public GetUserPoCsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetUserPoCsQueryResponse>> Handle(GetUserPoCsQuery request, CancellationToken cancellationToken)
    {
        // Get total count for the user
        var totalCount = await _context.PoCs
            .CountAsync(p => p.UserId == request.UserId, cancellationToken);

        // Get paginated PoCs ordered by CreatedAt descending (newest first)
        var pocs = await _context.PoCs
            .AsNoTracking()
            .Where(p => p.UserId == request.UserId)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PoCSummaryDto(
                p.Id,
                p.Title,
                p.Description,
                p.CreatedAt,
                p.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        var response = new GetUserPoCsQueryResponse(
            pocs,
            totalCount,
            request.PageNumber,
            request.PageSize
        );

        return Result<GetUserPoCsQueryResponse>.Ok(response);
    }
}
