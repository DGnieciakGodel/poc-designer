using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

/// <summary>
/// Command to duplicate an existing PoC.
/// Creates a copy of the source PoC with optional new title.
/// </summary>
/// <param name="SourcePoCId">The ID of the PoC to duplicate.</param>
/// <param name="UserId">The ID of the user performing the duplication.</param>
/// <param name="NewTitle">Optional new title for the duplicate. If null, adds " (Copy)" to original title.</param>
public sealed record DuplicatePoCCommand(
    int SourcePoCId,
    int UserId,
    string? NewTitle = null
) : IRequest<Result<DuplicatePoCCommandResponse>>;
