using AttendanceReport.Backend.Infrastructure.Services.Dtos;

namespace AttendanceReport.Backend.Infrastructure.Services;

/// <summary>
/// Service for parsing attendance report CSV files.
/// Handles the specific CSV format from the attendance report example.
/// </summary>
public sealed class CsvService : ICsvService
{
    /// <summary>
    /// Attempts to parse a CSV file content into an AttendanceReportDto.
    /// </summary>
    /// <param name="content">The raw CSV file content</param>
    /// <param name="report">The parsed attendance report if successful; null otherwise</param>
    /// <returns>True if parsing succeeded; false otherwise</returns>
    public bool TryParse(string content, out AttendanceReportDto? report)
    {
        report = null;

        if (string.IsNullOrWhiteSpace(content))
        {
            return false;
        }

        try
        {
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            // Parse Summary section
            var summary = ParseSummarySection(lines);
            if (summary is null)
            {
                return false;
            }

            // Parse Participants section
            var participants = ParseParticipantsSection(lines);

            // Parse In-Meeting Activities section
            var activities = ParseActivitiesSection(lines);

            report = new AttendanceReportDto
            {
                Summary = summary,
                Participants = participants,
                InMeetingActivities = activities
            };

            return true;
        }
        catch
        {
            return false;
        }
    }

    private static SummaryDto? ParseSummarySection(string[] lines)
    {
        var summaryStartIndex = Array.FindIndex(lines, l => l.Contains("1. Summary", StringComparison.OrdinalIgnoreCase));
        if (summaryStartIndex == -1)
        {
            return null;
        }

        var summary = new SummaryDto();
        var currentIndex = summaryStartIndex + 1;

        while (currentIndex < lines.Length && !lines[currentIndex].StartsWith("2."))
        {
            var line = lines[currentIndex].Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                currentIndex++;
                continue;
            }

            var parts = line.Split('\t');
            if (parts.Length >= 2)
            {
                var key = parts[0].Trim();
                var value = parts[1].Trim();

                switch (key)
                {
                    case "Meeting title":
                        summary.MeetingTitle = value;
                        break;
                    case "Attended participants":
                        if (int.TryParse(value, out var attendedCount))
                        {
                            summary.AttendedParticipants = attendedCount;
                        }
                        break;
                    case "Start time":
                        summary.StartTime = value;
                        break;
                    case "End time":
                        summary.EndTime = value;
                        break;
                    case "Meeting duration":
                        summary.MeetingDuration = value;
                        break;
                    case "Average attendance time":
                        summary.AverageAttendanceTime = value;
                        break;
                }
            }

            currentIndex++;
        }

        return summary;
    }

    private static List<ParticipantDto> ParseParticipantsSection(string[] lines)
    {
        var participants = new List<ParticipantDto>();
        var participantsStartIndex = Array.FindIndex(lines, l => l.Contains("2. Participants", StringComparison.OrdinalIgnoreCase));

        if (participantsStartIndex == -1)
        {
            return participants;
        }

        var headerIndex = participantsStartIndex + 1;

        // Find the header row
        while (headerIndex < lines.Length && !lines[headerIndex].Contains("Name\t"))
        {
            headerIndex++;
        }

        if (headerIndex >= lines.Length)
        {
            return participants;
        }

        var dataStartIndex = headerIndex + 1;

        // Parse participant rows until we hit section 3 or empty section
        for (var i = dataStartIndex; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("3."))
            {
                break;
            }

            var parts = line.Split('\t');
            if (parts.Length >= 6)
            {
                var participant = new ParticipantDto
                {
                    Name = parts[0].Trim(),
                    FirstJoin = parts[1].Trim(),
                    LastLeave = parts[2].Trim(),
                    InMeetingDuration = parts[3].Trim(),
                    Email = parts[4].Trim(),
                    ParticipantId = parts[5].Trim(),
                    Role = parts.Length > 6 ? parts[6].Trim() : string.Empty
                };

                participants.Add(participant);
            }
        }

        return participants;
    }

    private static List<InMeetingActivityDto> ParseActivitiesSection(string[] lines)
    {
        var activities = new List<InMeetingActivityDto>();
        var activitiesStartIndex = Array.FindIndex(lines, l => l.Contains("3. In-Meeting Activities", StringComparison.OrdinalIgnoreCase));

        if (activitiesStartIndex == -1)
        {
            return activities;
        }

        var headerIndex = activitiesStartIndex + 1;

        // Find the header row
        while (headerIndex < lines.Length && !lines[headerIndex].Contains("Name\t"))
        {
            headerIndex++;
        }

        if (headerIndex >= lines.Length)
        {
            return activities;
        }

        var dataStartIndex = headerIndex + 1;

        // Parse activity rows
        for (var i = dataStartIndex; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                break;
            }

            var parts = line.Split('\t');
            if (parts.Length >= 5)
            {
                var activity = new InMeetingActivityDto
                {
                    Name = parts[0].Trim(),
                    JoinTime = parts[1].Trim(),
                    LeaveTime = parts[2].Trim(),
                    Duration = parts[3].Trim(),
                    Email = parts[4].Trim(),
                    Role = parts.Length > 5 ? parts[5].Trim() : string.Empty
                };

                activities.Add(activity);
            }
        }

        return activities;
    }
}
