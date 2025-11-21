using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Auth.RegisterUser;

/// <summary>
/// Command to register a new user account.
/// </summary>
/// <param name="Username">The desired username.</param>
/// <param name="Email">The user's email address.</param>
/// <param name="Password">The user's password.</param>
/// <param name="ConfirmPassword">Password confirmation to validate user input.</param>
public sealed record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    string ConfirmPassword
) : IRequest<Result<RegisterUserCommandResponse>>;
