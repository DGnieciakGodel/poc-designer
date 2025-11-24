using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Infrastructure.Data.Models;
using AttendanceReport.Backend.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceReport.Backend.Features.PoCs.CreatePoC;

/// <summary>
/// Handles the creation of a new PoC design.
/// Validates user existence and saves the PoC to the database.
/// </summary>
public sealed class CreatePoCCommandHandler : IRequestHandler<CreatePoCCommand, Result<CreatePoCCommandResponse>>
{
    private readonly AppDbContext _context;
    private readonly TimeProvider _timeProvider;

    public CreatePoCCommandHandler(AppDbContext context, TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    public async Task<Result<CreatePoCCommandResponse>> Handle(CreatePoCCommand request, CancellationToken cancellationToken)
    {
        // Verify the user exists
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.UserId, cancellationToken);

        if (!userExists)
        {
            return Result<CreatePoCCommandResponse>.NotFound("User not found.");
        }

        // Create new PoC entity
        var now = _timeProvider.GetUtcNow().DateTime;
        var poc = new PoC
        {
            UserId = request.UserId,
            Title = request.Title,
            Description = request.Description,
            Content = request.Content,
            CreatedAt = now,
            UpdatedAt = now
        };

        // Add to database
        _context.PoCs.Add(poc);
        await _context.SaveChangesAsync(cancellationToken);

        // Return response
        var response = new CreatePoCCommandResponse(
            poc.Id,
            poc.Title,
            poc.Description,
            poc.CreatedAt
        );

        return new Result<CreatePoCCommandResponse>.Success(response, 201);
    }
}
