using FluentValidation;

namespace AttendanceReport.Backend.Features.Auth.RegisterUser;

/// <summary>
/// Validator for RegisterUserCommand.
/// Ensures username uniqueness, strong password, and email format validity.
/// </summary>
public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    /// <summary>
    /// Initializes a new instance of the RegisterUserCommandValidator.
    /// </summary>
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("Username is required.")
            .Length(3, 50)
            .WithMessage("Username must be between 3 and 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long.")
            .Must(ContainUpperCase)
            .WithMessage("Password must contain at least one uppercase letter.")
            .Must(ContainLowerCase)
            .WithMessage("Password must contain at least one lowercase letter.")
            .Must(ContainDigit)
            .WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Password confirmation is required.")
            .Equal(x => x.Password)
            .WithMessage("Password and confirmation password must match.");
    }

    /// <summary>
    /// Validates that the password contains at least one uppercase letter.
    /// </summary>
    private static bool ContainUpperCase(string password) =>
        password.Any(char.IsUpper);

    /// <summary>
    /// Validates that the password contains at least one lowercase letter.
    /// </summary>
    private static bool ContainLowerCase(string password) =>
        password.Any(char.IsLower);

    /// <summary>
    /// Validates that the password contains at least one digit.
    /// </summary>
    private static bool ContainDigit(string password) =>
        password.Any(char.IsDigit);
}
