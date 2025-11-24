using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Infrastructure.Data.Models;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

/// <summary>
/// Handles duplicating an existing PoC with ownership verification.
/// Creates a new PoC with the same content but new timestamps.
/// Returns 404 if source PoC not found or 403 if user doesn't own it.
/// </summary>
public sealed class DuplicatePoCCommandHandler : IRequestHandler<DuplicatePoCCommand, Result<DuplicatePoCCommandResponse>>
{
    private readonly AppDbContext _context;
    private readonly TimeProvider _timeProvider;

    public DuplicatePoCCommandHandler(AppDbContext context, TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    public async Task<Result<DuplicatePoCCommandResponse>> Handle(
        DuplicatePoCCommand request,
        CancellationToken cancellationToken)
    {
        // Retrieve source PoC
        var sourcePoc = await _context.PoCs
            .FirstOrDefaultAsync(p => p.Id == request.SourcePoCId, cancellationToken);

        if (sourcePoc is null)
        {
            return Result<DuplicatePoCCommandResponse>.NotFound("Source PoC not found.");
        }

        // Verify ownership of source PoC
        if (sourcePoc.UserId != request.UserId)
        {
            return Result<DuplicatePoCCommandResponse>.FailureResult(
                403,
                "Forbidden",
                "You do not have permission to duplicate this PoC."
            );
        }

        // Create duplicate with new timestamps
        var now = _timeProvider.GetUtcNow().DateTime;
        var newPoC = new PoC
        {
            UserId = request.UserId,
            Title = request.NewTitle ?? $"{sourcePoc.Title} (Copy)",
            Description = sourcePoc.Description,
            Content = sourcePoc.Content,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.PoCs.Add(newPoC);
        await _context.SaveChangesAsync(cancellationToken);

        // Return response with 201 Created
        var response = new DuplicatePoCCommandResponse(
            newPoC.Id,
            newPoC.Title,
            newPoC.Description,
            newPoC.CreatedAt
        );

        return new Result<DuplicatePoCCommandResponse>.Success(response, 201);
    }
}
