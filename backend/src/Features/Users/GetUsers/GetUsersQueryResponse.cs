namespace AttendanceReport.Backend.Features.Users.GetUsers;

/// <summary>
/// Response model for the GetUsers query containing a list of users.
/// </summary>
public sealed record GetUsersQueryResponse(IEnumerable<UserDto> Users);

/// <summary>
/// Data transfer object representing a user in the system.
/// </summary>
public sealed record UserDto(int Id, string Name, string Email);
