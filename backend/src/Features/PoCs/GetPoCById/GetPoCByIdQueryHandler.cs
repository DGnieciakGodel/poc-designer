using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.GetPoCById;

/// <summary>
/// Handles retrieval of a specific PoC by ID with ownership verification.
/// Returns 404 if PoC not found or 403 if user doesn't own the PoC.
/// </summary>
public sealed class GetPoCByIdQueryHandler : IRequestHandler<GetPoCByIdQuery, Result<GetPoCByIdQueryResponse>>
{
    private readonly AppDbContext _context;

    public GetPoCByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetPoCByIdQueryResponse>> Handle(GetPoCByIdQuery request, CancellationToken cancellationToken)
    {
        // Retrieve the PoC
        var poc = await _context.PoCs
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.PoCId, cancellationToken);

        if (poc is null)
        {
            return Result<GetPoCByIdQueryResponse>.NotFound("PoC not found.");
        }

        // Verify ownership
        if (poc.UserId != request.UserId)
        {
            return Result<GetPoCByIdQueryResponse>.FailureResult(
                403,
                "Forbidden",
                "You do not have permission to access this PoC."
            );
        }

        // Return response with full content
        var response = new GetPoCByIdQueryResponse(
            poc.Id,
            poc.Title,
            poc.Description,
            poc.Content,
            poc.CreatedAt,
            poc.UpdatedAt
        );

        return Result<GetPoCByIdQueryResponse>.Ok(response);
    }
}
