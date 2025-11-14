namespace AttendanceReport.Backend.Infrastructure.Services.Dtos;

/// <summary>
/// Data transfer object for in-meeting activities (join/leave events).
/// </summary>
public class InMeetingActivityDto
{
    /// <summary>
    /// The participant's name who performed the activity.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The time when the participant joined the meeting (e.g., "11/14/25, 11:58:02 AM").
    /// </summary>
    public string? JoinTime { get; set; }

    /// <summary>
    /// The time when the participant left the meeting (e.g., "11/14/25, 11:59:23 AM").
    /// </summary>
    public string? LeaveTime { get; set; }

    /// <summary>
    /// The duration of this activity session (e.g., "1m 20s").
    /// </summary>
    public string? Duration { get; set; }

    /// <summary>
    /// The participant's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// The participant's role in the meeting (e.g., "Organizer", "Attendee").
    /// </summary>
    public string? Role { get; set; }
}
