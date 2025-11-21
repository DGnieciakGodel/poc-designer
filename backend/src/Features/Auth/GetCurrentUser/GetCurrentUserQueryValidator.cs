using FluentValidation;

namespace AttendanceReport.Backend.Features.Auth.GetCurrentUser;

/// <summary>
/// Validator for GetCurrentUserQuery.
/// Ensures the user ID is valid.
/// </summary>
public sealed class GetCurrentUserQueryValidator : AbstractValidator<GetCurrentUserQuery>
{
    /// <summary>
    /// Initializes a new instance of the GetCurrentUserQueryValidator.
    /// </summary>
    public GetCurrentUserQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");
    }
}
