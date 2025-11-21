namespace AttendanceReport.Backend.Infrastructure.Data.Models;

/// <summary>
/// Represents a Proof of Concept design created by a user.
/// Each PoC contains a serialized Puck editor design in JSON format.
/// </summary>
public sealed class PoC
{
    /// <summary>
    /// Primary key identifier for the PoC.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Foreign key reference to the owning User.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Title of the PoC design. Required and must be 1-255 characters.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Optional description providing additional context about the PoC design.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Serialized Puck editor design in JSON format.
    /// Contains all component configuration, layout, and styling information.
    /// </summary>
    public required string Content { get; set; }

    /// <summary>
    /// Timestamp when the PoC was created.
    /// Automatically set to current UTC time on record creation.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Timestamp when the PoC was last updated.
    /// Automatically updated to current UTC time on record modification.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property to the owning User.
    /// </summary>
    public User User { get; set; } = null!;
}
