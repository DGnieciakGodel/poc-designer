using FluentValidation;

namespace AttendanceReport.Backend.Features.Users.GetUserById;

/// <summary>
/// Validator for GetUserById query ensuring the user ID is valid.
/// </summary>
public sealed class GetUserByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdQueryValidator()
    {
        RuleFor(q => q.Id)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");
    }
}
