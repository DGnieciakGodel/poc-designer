using FluentValidation;

namespace AttendanceReport.Backend.Features.PoCs.UpdatePoC;

/// <summary>
/// Validates the UpdatePoCCommand to ensure all required fields are present and valid.
/// </summary>
public sealed class UpdatePoCCommandValidator : AbstractValidator<UpdatePoCCommand>
{
    public UpdatePoCCommandValidator()
    {
        RuleFor(c => c.PoCId)
            .GreaterThan(0)
            .WithMessage("PoC ID must be valid.");

        RuleFor(c => c.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be valid.");

        RuleFor(c => c.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .Length(1, 255)
            .WithMessage("Title must be between 1 and 255 characters.");

        RuleFor(c => c.Description)
            .MaximumLength(1000)
            .When(c => c.Description is not null)
            .WithMessage("Description must not exceed 1000 characters.");

        RuleFor(c => c.Content)
            .NotEmpty()
            .WithMessage("Content is required.")
            .Must(BeValidJson)
            .WithMessage("Content must be valid JSON.");
    }

    /// <summary>
    /// Validates that the content string is valid JSON.
    /// </summary>
    private static bool BeValidJson(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        try
        {
            System.Text.Json.JsonDocument.Parse(content);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
