using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Auth.Login;

/// <summary>
/// Command to authenticate a user and obtain a JWT token.
/// </summary>
/// <param name="Username">The user's username.</param>
/// <param name="Password">The user's password.</param>
public sealed record LoginCommand(
    string Username,
    string Password
) : IRequest<Result<LoginCommandResponse>>;
