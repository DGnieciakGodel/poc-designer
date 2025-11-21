namespace AttendanceReport.Backend.Infrastructure.Services;

/// <summary>
/// Interface for authentication operations including password hashing and JWT token generation.
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Hashes a plain-text password using PBKDF2 with SHA256.
    /// </summary>
    /// <param name="password">The plain-text password to hash.</param>
    /// <returns>Hashed password string.</returns>
    string HashPassword(string password);

    /// <summary>
    /// Verifies a plain-text password against a stored hash.
    /// </summary>
    /// <param name="password">The plain-text password to verify.</param>
    /// <param name="hash">The stored password hash.</param>
    /// <returns>True if the password matches; otherwise, false.</returns>
    bool VerifyPassword(string password, string hash);

    /// <summary>
    /// Generates a JWT token for an authenticated user.
    /// </summary>
    /// <param name="userId">The user's ID.</param>
    /// <param name="username">The username.</param>
    /// <returns>A JWT token string.</returns>
    string GenerateToken(int userId, string username);
}
