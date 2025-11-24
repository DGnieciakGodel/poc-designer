using FluentValidation;

namespace AttendanceReport.Backend.Features.PoCs.SearchPoCs;

/// <summary>
/// Validator for SearchPoCsQuery.
/// Ensures search term and pagination parameters are valid.
/// </summary>
public sealed class SearchPoCsQueryValidator : AbstractValidator<SearchPoCsQuery>
{
    public SearchPoCsQueryValidator()
    {
        RuleFor(q => q.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");

        RuleFor(q => q.SearchTerm)
            .NotEmpty()
            .WithMessage("Search term is required.")
            .MinimumLength(1)
            .WithMessage("Search term must be at least 1 character.")
            .MaximumLength(100)
            .WithMessage("Search term must not exceed 100 characters.");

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
