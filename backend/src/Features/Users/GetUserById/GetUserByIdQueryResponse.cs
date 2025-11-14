namespace AttendanceReport.Backend.Features.Users.GetUserById;

/// <summary>
/// Response model for the GetUserById query containing user details.
/// </summary>
public sealed record GetUserByIdQueryResponse(int Id, string Name, string Email);
