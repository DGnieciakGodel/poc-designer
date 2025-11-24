using FluentValidation;

namespace AttendanceReport.Backend.Features.PoCs.DeletePoC;

/// <summary>
/// Validates the DeletePoCCommand to ensure valid IDs are provided.
/// </summary>
public sealed class DeletePoCCommandValidator : AbstractValidator<DeletePoCCommand>
{
    public DeletePoCCommandValidator()
    {
        RuleFor(c => c.PoCId)
            .GreaterThan(0)
            .WithMessage("PoC ID must be valid.");

        RuleFor(c => c.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be valid.");
    }
}
