using FluentValidation;

namespace AttendanceReport.Backend.Features.PoCs.GetPoCById;

/// <summary>
/// Validates the GetPoCByIdQuery to ensure valid IDs are provided.
/// </summary>
public sealed class GetPoCByIdQueryValidator : AbstractValidator<GetPoCByIdQuery>
{
    public GetPoCByIdQueryValidator()
    {
        RuleFor(q => q.PoCId)
            .GreaterThan(0)
            .WithMessage("PoC ID must be valid.");

        RuleFor(q => q.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be valid.");
    }
}
