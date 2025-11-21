namespace AttendanceReport.Backend.Features.Auth.Login;

/// <summary>
/// Response DTO for successful login containing JWT token and user info.
/// </summary>
/// <param name="Token">The JWT authentication token.</param>
/// <param name="UserId">The authenticated user's ID.</param>
/// <param name="Username">The authenticated user's username.</param>
/// <param name="ExpiresIn">Number of minutes until the token expires.</param>
public sealed record LoginCommandResponse(
    string Token,
    int UserId,
    string Username,
    int ExpiresIn
);
