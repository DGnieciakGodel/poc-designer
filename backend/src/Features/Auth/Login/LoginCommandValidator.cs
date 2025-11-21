using FluentValidation;

namespace AttendanceReport.Backend.Features.Auth.Login;

/// <summary>
/// Validator for LoginCommand.
/// Ensures username and password are provided.
/// </summary>
public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    /// <summary>
    /// Initializes a new instance of the LoginCommandValidator.
    /// </summary>
    public LoginCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("Username is required.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
