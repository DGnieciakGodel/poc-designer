namespace AttendanceReport.Backend.Infrastructure.Data.Models;

/// <summary>
/// Represents a user in the system.
/// Users own PoC designs and authenticate with username and password.
/// </summary>
public sealed class User
{
    /// <summary>
    /// Primary key identifier for the user.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Unique username for login. Required and must be unique across all users.
    /// </summary>
    public required string Username { get; set; }

    /// <summary>
    /// User's email address. Required.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Hashed password using PBKDF2 algorithm.
    /// Format: {iterations}${salt}${hash}
    /// </summary>
    public required string PasswordHash { get; set; }

    /// <summary>
    /// Timestamp when the user was created.
    /// Automatically set to current UTC time on record creation.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Timestamp when the user record was last updated.
    /// Automatically updated to current UTC time on record modification.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property for the user's PoC designs.
    /// </summary>
    public ICollection<PoC> PoCs { get; set; } = [];
}
