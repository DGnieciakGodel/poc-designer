namespace AttendanceReport.Backend.Features.Users.CreateUser;

/// <summary>
/// Response model for the CreateUser command containing the created user's details.
/// </summary>
public sealed record CreateUserCommandResponse(int Id, string Name, string Email);
