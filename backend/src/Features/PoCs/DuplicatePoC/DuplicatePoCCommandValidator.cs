using FluentValidation;

namespace AttendanceReport.Backend.Features.PoCs.DuplicatePoC;

/// <summary>
/// Validator for DuplicatePoCCommand.
/// Ensures source PoC ID is valid and new title doesn't exceed maximum length.
/// </summary>
public sealed class DuplicatePoCCommandValidator : AbstractValidator<DuplicatePoCCommand>
{
    public DuplicatePoCCommandValidator()
    {
        RuleFor(c => c.SourcePoCId)
            .GreaterThan(0)
            .WithMessage("Source PoC ID must be valid.");

        RuleFor(c => c.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be valid.");

        RuleFor(c => c.NewTitle)
            .MaximumLength(255)
            .When(c => c.NewTitle is not null)
            .WithMessage("New title must not exceed 255 characters.");
    }
}
