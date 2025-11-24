using FluentValidation;

namespace AttendanceReport.Backend.Features.PoCs.GetUserPoCs;

/// <summary>
/// Validates the GetUserPoCsQuery to ensure pagination parameters are valid.
/// </summary>
public sealed class GetUserPoCsQueryValidator : AbstractValidator<GetUserPoCsQuery>
{
    public GetUserPoCsQueryValidator()
    {
        RuleFor(q => q.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be valid.");

        RuleFor(q => q.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(q => q.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(50)
            .WithMessage("Page size must not exceed 50.");
    }
}
