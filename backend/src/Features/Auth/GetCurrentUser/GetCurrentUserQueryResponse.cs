namespace AttendanceReport.Backend.Features.Auth.GetCurrentUser;

/// <summary>
/// Response DTO containing the current authenticated user's information.
/// </summary>
/// <param name="Id">The user's ID.</param>
/// <param name="Username">The user's username.</param>
/// <param name="Email">The user's email address.</param>
/// <param name="CreatedAt">The timestamp when the user account was created.</param>
public sealed record GetCurrentUserQueryResponse(
    int Id,
    string Username,
    string Email,
    DateTime CreatedAt
);
