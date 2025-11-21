namespace AttendanceReport.Backend.Features.Auth.RegisterUser;

/// <summary>
/// Response DTO for successful user registration.
/// </summary>
/// <param name="UserId">The newly created user's ID.</param>
/// <param name="Username">The registered username.</param>
/// <param name="Email">The registered email address.</param>
public sealed record RegisterUserCommandResponse(
    int UserId,
    string Username,
    string Email
);
