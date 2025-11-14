namespace AttendanceReport.Backend.Infrastructure.Services.Dtos;

/// <summary>
/// Data transfer object for a meeting participant.
/// </summary>
public class ParticipantDto
{
    /// <summary>
    /// The participant's full name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The time when the participant first joined (e.g., "11/14/25, 11:58:02 AM").
    /// </summary>
    public string? FirstJoin { get; set; }

    /// <summary>
    /// The time when the participant last left (e.g., "11/14/25, 11:59:23 AM").
    /// </summary>
    public string? LastLeave { get; set; }

    /// <summary>
    /// The total duration of the participant's attendance (e.g., "1m 20s").
    /// </summary>
    public string? InMeetingDuration { get; set; }

    /// <summary>
    /// The participant's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// The participant's unique identifier (usually the email/UPN).
    /// </summary>
    public string? ParticipantId { get; set; }

    /// <summary>
    /// The participant's role in the meeting (e.g., "Organizer", "Attendee").
    /// </summary>
    public string? Role { get; set; }
}
