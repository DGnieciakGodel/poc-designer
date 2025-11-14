namespace AttendanceReport.Backend.Infrastructure.Services.Dtos;

/// <summary>
/// Data transfer object for the attendance report summary.
/// </summary>
public class SummaryDto
{
    /// <summary>
    /// The title/name of the meeting.
    /// </summary>
    public string? MeetingTitle { get; set; }

    /// <summary>
    /// The number of participants who attended.
    /// </summary>
    public int AttendedParticipants { get; set; }

    /// <summary>
    /// The meeting start time as a string (e.g., "11/14/25, 11:58:01 AM").
    /// </summary>
    public string? StartTime { get; set; }

    /// <summary>
    /// The meeting end time as a string (e.g., "11/14/25, 11:59:23 AM").
    /// </summary>
    public string? EndTime { get; set; }

    /// <summary>
    /// The total duration of the meeting (e.g., "1m 22s").
    /// </summary>
    public string? MeetingDuration { get; set; }

    /// <summary>
    /// The average attendance time per participant (e.g., "1m 20s").
    /// </summary>
    public string? AverageAttendanceTime { get; set; }
}
