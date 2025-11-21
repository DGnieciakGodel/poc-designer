namespace AttendanceReport.Backend.Features.Dtos;

/// <summary>
/// DTO for creating a new user account.
/// </summary>
public sealed record CreateUserDto(string Username, string Email, string Password);

/// <summary>
/// DTO for user response data.
/// </summary>
public sealed record UserResponseDto(int Id, string Username, string Email, DateTime CreatedAt);

/// <summary>
/// DTO for user login request.
/// </summary>
public sealed record LoginRequestDto(string Username, string Password);

/// <summary>
/// DTO for login response containing JWT token and user info.
/// </summary>
public sealed record LoginResponseDto(string Token, int UserId, string Username, DateTime ExpiresAt);
