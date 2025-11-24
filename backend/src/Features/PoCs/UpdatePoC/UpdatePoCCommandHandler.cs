using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.UpdatePoC;

/// <summary>
/// Handles updating an existing PoC design with ownership verification.
/// Returns 404 if PoC not found or 403 if user doesn't own the PoC.
/// </summary>
public sealed class UpdatePoCCommandHandler : IRequestHandler<UpdatePoCCommand, Result<UpdatePoCCommandResponse>>
{
    private readonly AppDbContext _context;
    private readonly TimeProvider _timeProvider;

    public UpdatePoCCommandHandler(AppDbContext context, TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    public async Task<Result<UpdatePoCCommandResponse>> Handle(UpdatePoCCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the PoC
        var poc = await _context.PoCs
            .FirstOrDefaultAsync(p => p.Id == request.PoCId, cancellationToken);

        if (poc is null)
        {
            return Result<UpdatePoCCommandResponse>.NotFound("PoC not found.");
        }

        // Verify ownership
        if (poc.UserId != request.UserId)
        {
            return Result<UpdatePoCCommandResponse>.FailureResult(
                403,
                "Forbidden",
                "You do not have permission to update this PoC."
            );
        }

        // Update the PoC
        poc.Title = request.Title;
        poc.Description = request.Description;
        poc.Content = request.Content;
        poc.UpdatedAt = _timeProvider.GetUtcNow().DateTime;

        await _context.SaveChangesAsync(cancellationToken);

        // Return response
        var response = new UpdatePoCCommandResponse(
            poc.Id,
            poc.Title,
            poc.Description,
            poc.UpdatedAt
        );

        return Result<UpdatePoCCommandResponse>.Ok(response);
    }
}
