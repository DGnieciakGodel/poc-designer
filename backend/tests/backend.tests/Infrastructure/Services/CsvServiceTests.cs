using AttendanceReport.Backend.Infrastructure.Services;
using AttendanceReport.Backend.Infrastructure.Services.Dtos;

namespace AttendanceReport.Backend.Tests.Infrastructure.Services;

/// <summary>
/// Comprehensive test suite for CsvService.
/// Tests parsing of attendance report CSV files in the Teams attendance format.
/// </summary>
public class CsvServiceTests
{
    private readonly CsvService _csvService = new();

    private const string ValidCsvContent = """
1. Summary
Meeting title	Test
Attended participants	1
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	1m 20s

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	d.gnieciak@godeltech.com	Organizer

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	Organizer
""";

    private const string ValidCsvWithMultipleParticipants = """
1. Summary
Meeting title	Team Standup
Attended participants	3
Start time	11/14/25, 10:00:00 AM
End time	11/14/25, 10:30:00 AM
Meeting duration	30m
Average attendance time	29m

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
Damian Gnieciak	11/14/25, 10:00:01 AM	11/14/25, 10:30:00 AM	29m 59s	d.gnieciak@godeltech.com	d.gnieciak@godeltech.com	Organizer
John Doe	11/14/25, 10:00:05 AM	11/14/25, 10:29:00 AM	28m 55s	john.doe@company.com	john.doe@company.com	Presenter
Jane Smith	11/14/25, 10:05:00 AM	11/14/25, 10:30:00 AM	25m	jane.smith@company.com	jane.smith@company.com	Attendee

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
Damian Gnieciak	11/14/25, 10:00:01 AM	11/14/25, 10:30:00 AM	29m 59s	d.gnieciak@godeltech.com	Organizer
John Doe	11/14/25, 10:00:05 AM	11/14/25, 10:29:00 AM	28m 55s	john.doe@company.com	Presenter
Jane Smith	11/14/25, 10:05:00 AM	11/14/25, 10:30:00 AM	25m	jane.smith@company.com	Attendee
""";

    [Fact]
    public void TryParse_WithValidCsv_ReturnsTrue()
    {
        var result = _csvService.TryParse(ValidCsvContent, out var report);

        Assert.True(result);
        Assert.NotNull(report);
    }

    [Fact]
    public void TryParse_WithValidCsv_ParsesSummaryCorrectly()
    {
        _csvService.TryParse(ValidCsvContent, out var report);

        Assert.NotNull(report?.Summary);
        Assert.Equal("Test", report.Summary.MeetingTitle);
        Assert.Equal(1, report.Summary.AttendedParticipants);
        Assert.Equal("11/14/25, 11:58:01 AM", report.Summary.StartTime);
        Assert.Equal("11/14/25, 11:59:23 AM", report.Summary.EndTime);
        Assert.Equal("1m 22s", report.Summary.MeetingDuration);
        Assert.Equal("1m 20s", report.Summary.AverageAttendanceTime);
    }

    [Fact]
    public void TryParse_WithValidCsv_ParsesParticipantsCorrectly()
    {
        _csvService.TryParse(ValidCsvContent, out var report);

        Assert.NotNull(report?.Participants);
        Assert.Single(report.Participants);

        var participant = report.Participants[0];
        Assert.Equal("Damian Gnieciak", participant.Name);
        Assert.Equal("11/14/25, 11:58:02 AM", participant.FirstJoin);
        Assert.Equal("11/14/25, 11:59:23 AM", participant.LastLeave);
        Assert.Equal("1m 20s", participant.InMeetingDuration);
        Assert.Equal("d.gnieciak@godeltech.com", participant.Email);
        Assert.Equal("d.gnieciak@godeltech.com", participant.ParticipantId);
        Assert.Equal("Organizer", participant.Role);
    }

    [Fact]
    public void TryParse_WithValidCsv_ParsesActivitiesCorrectly()
    {
        _csvService.TryParse(ValidCsvContent, out var report);

        Assert.NotNull(report?.InMeetingActivities);
        Assert.Single(report.InMeetingActivities);

        var activity = report.InMeetingActivities[0];
        Assert.Equal("Damian Gnieciak", activity.Name);
        Assert.Equal("11/14/25, 11:58:02 AM", activity.JoinTime);
        Assert.Equal("11/14/25, 11:59:23 AM", activity.LeaveTime);
        Assert.Equal("1m 20s", activity.Duration);
        Assert.Equal("d.gnieciak@godeltech.com", activity.Email);
        Assert.Equal("Organizer", activity.Role);
    }

    [Fact]
    public void TryParse_WithMultipleParticipants_ParsesAllCorrectly()
    {
        _csvService.TryParse(ValidCsvWithMultipleParticipants, out var report);

        Assert.NotNull(report?.Participants);
        Assert.Equal(3, report.Participants.Count);

        Assert.Equal("Damian Gnieciak", report.Participants[0].Name);
        Assert.Equal("John Doe", report.Participants[1].Name);
        Assert.Equal("Jane Smith", report.Participants[2].Name);
    }

    [Fact]
    public void TryParse_WithMultipleActivities_ParsesAllCorrectly()
    {
        _csvService.TryParse(ValidCsvWithMultipleParticipants, out var report);

        Assert.NotNull(report?.InMeetingActivities);
        Assert.Equal(3, report.InMeetingActivities.Count);

        Assert.Equal("Damian Gnieciak", report.InMeetingActivities[0].Name);
        Assert.Equal("John Doe", report.InMeetingActivities[1].Name);
        Assert.Equal("Jane Smith", report.InMeetingActivities[2].Name);
    }

    [Fact]
    public void TryParse_WithNullContent_ReturnsFalse()
    {
        var result = _csvService.TryParse(null!, out var report);

        Assert.False(result);
        Assert.Null(report);
    }

    [Fact]
    public void TryParse_WithEmptyContent_ReturnsFalse()
    {
        var result = _csvService.TryParse(string.Empty, out var report);

        Assert.False(result);
        Assert.Null(report);
    }

    [Fact]
    public void TryParse_WithWhitespaceOnlyContent_ReturnsFalse()
    {
        var result = _csvService.TryParse("   \n  \t  ", out var report);

        Assert.False(result);
        Assert.Null(report);
    }

    [Fact]
    public void TryParse_WithMissingSummarySection_ReturnsFalse()
    {
        var csvWithoutSummary = """
2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	d.gnieciak@godeltech.com	Organizer

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	Organizer
""";

        var result = _csvService.TryParse(csvWithoutSummary, out var report);

        Assert.False(result);
        Assert.Null(report);
    }

    [Fact]
    public void TryParse_WithMissingParticipantsSection_ReturnsTrue()
    {
        var csvWithoutParticipants = """
1. Summary
Meeting title	Test
Attended participants	0
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	0s

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
""";

        var result = _csvService.TryParse(csvWithoutParticipants, out var report);

        Assert.True(result);
        Assert.NotNull(report);
        Assert.Empty(report.Participants);
    }

    [Fact]
    public void TryParse_WithMissingActivitiesSection_ReturnsTrue()
    {
        var csvWithoutActivities = """
1. Summary
Meeting title	Test
Attended participants	1
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	1m 20s

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	d.gnieciak@godeltech.com	Organizer
""";

        var result = _csvService.TryParse(csvWithoutActivities, out var report);

        Assert.True(result);
        Assert.NotNull(report);
        Assert.Empty(report.InMeetingActivities);
    }

    [Fact]
    public void TryParse_WithDifferentLineEndings_ParsesCorrectly()
    {
        var csvWithCrLf = ValidCsvContent.Replace("\n", "\r\n");
        var result = _csvService.TryParse(csvWithCrLf, out var report);

        Assert.True(result);
        Assert.NotNull(report?.Summary);
        Assert.Equal("Test", report.Summary.MeetingTitle);
    }

    [Fact]
    public void TryParse_WithExtraWhitespace_ParsesCorrectly()
    {
        var csvWithWhitespace = """
1. Summary
Meeting title	  Test  
Attended participants	1
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	1m 20s

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	d.gnieciak@godeltech.com	Organizer

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	Organizer
""";

        _csvService.TryParse(csvWithWhitespace, out var report);

        Assert.NotNull(report?.Summary);
        Assert.Equal("Test", report.Summary.MeetingTitle);
    }

    [Fact]
    public void TryParse_WithInvalidIntegerInAttendedParticipants_ParsesWithDefaultValue()
    {
        var csvWithInvalidInt = """
1. Summary
Meeting title	Test
Attended participants	invalid
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	1m 20s

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
""";

        var result = _csvService.TryParse(csvWithInvalidInt, out var report);

        Assert.True(result);
        Assert.NotNull(report?.Summary);
        Assert.Equal(0, report.Summary.AttendedParticipants);
    }

    [Fact]
    public void TryParse_WithMalformedParticipantRow_SkipsIncompletRows()
    {
        var csvWithMalformedRow = """
1. Summary
Meeting title	Test
Attended participants	2
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	1m 20s

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
Damian Gnieciak	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	d.gnieciak@godeltech.com	d.gnieciak@godeltech.com	Organizer
IncompleteRow	OnlyThisColumn
ValidParticipant	11/14/25, 10:00:00 AM	11/14/25, 10:30:00 AM	30m	test@company.com	test@company.com	Attendee

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
""";

        _csvService.TryParse(csvWithMalformedRow, out var report);

        Assert.NotNull(report?.Participants);
        Assert.Equal(2, report.Participants.Count);
        Assert.Equal("Damian Gnieciak", report.Participants[0].Name);
        Assert.Equal("ValidParticipant", report.Participants[1].Name);
    }

    [Fact]
    public void TryParse_ReturnsCsvReportWithEmptyLists_WhenOptionalSectionsAreMissing()
    {
        var csvMinimal = """
1. Summary
Meeting title	Minimal Meeting
Attended participants	0
Start time	11/14/25, 10:00:00 AM
End time	11/14/25, 10:05:00 AM
Meeting duration	5m
Average attendance time	0s
""";

        _csvService.TryParse(csvMinimal, out var report);

        Assert.NotNull(report);
        Assert.NotNull(report.Participants);
        Assert.NotNull(report.InMeetingActivities);
        Assert.Empty(report.Participants);
        Assert.Empty(report.InMeetingActivities);
    }

    [Fact]
    public void TryParse_PreservesSpecialCharactersInFields()
    {
        var csvWithSpecialChars = """
1. Summary
Meeting title	Q&A Session - Part 1 (Draft)
Attended participants	1
Start time	11/14/25, 11:58:01 AM
End time	11/14/25, 11:59:23 AM
Meeting duration	1m 22s
Average attendance time	1m 20s

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
O'Brien, John	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	john.obrien@company.com	john.obrien@company.com	Organizer

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
O'Brien, John	11/14/25, 11:58:02 AM	11/14/25, 11:59:23 AM	1m 20s	john.obrien@company.com	Organizer
""";

        _csvService.TryParse(csvWithSpecialChars, out var report);

        Assert.NotNull(report?.Summary);
        Assert.Equal("Q&A Session - Part 1 (Draft)", report.Summary.MeetingTitle);
        Assert.Equal("O'Brien, John", report.Participants[0].Name);
    }
}
