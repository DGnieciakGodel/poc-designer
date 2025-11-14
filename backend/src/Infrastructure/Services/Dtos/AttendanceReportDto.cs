namespace AttendanceReport.Backend.Infrastructure.Services.Dtos;

/// <summary>
/// Data transfer object for the complete attendance report.
/// Represents the parsed content of an attendance CSV file.
/// </summary>
public class AttendanceReportDto
{
    /// <summary>
    /// The summary information of the meeting.
    /// </summary>
    public SummaryDto? Summary { get; set; }

    /// <summary>
    /// The list of all participants in the meeting.
    /// </summary>
    public List<ParticipantDto> Participants { get; set; } = [];

    /// <summary>
    /// The list of all in-meeting activities (join/leave events).
    /// </summary>
    public List<InMeetingActivityDto> InMeetingActivities { get; set; } = [];
}
