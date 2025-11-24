using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.DeletePoC;

/// <summary>
/// Handles deletion of a PoC design with ownership verification.
/// Returns 404 if PoC not found or 403 if user doesn't own the PoC.
/// </summary>
public sealed class DeletePoCCommandHandler : IRequestHandler<DeletePoCCommand, Result<Unit>>
{
    private readonly AppDbContext _context;

    public DeletePoCCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Unit>> Handle(DeletePoCCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the PoC
        var poc = await _context.PoCs
            .FirstOrDefaultAsync(p => p.Id == request.PoCId, cancellationToken);

        if (poc is null)
        {
            return Result<Unit>.NotFound("PoC not found.");
        }

        // Verify ownership
        if (poc.UserId != request.UserId)
        {
            return Result<Unit>.FailureResult(
                403,
                "Forbidden",
                "You do not have permission to delete this PoC."
            );
        }

        // Delete the PoC
        _context.PoCs.Remove(poc);
        await _context.SaveChangesAsync(cancellationToken);

        // Return success with Unit (no content)
        return Result<Unit>.Ok(Unit.Value);
    }
}
