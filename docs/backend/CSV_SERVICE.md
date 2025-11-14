# CSV Service

## Overview

The CSV Service is an infrastructure component responsible for parsing attendance report CSV files into structured data transfer objects (DTOs).

## Structure

### Location
- **Service**: `backend/src/Infrastructure/Services/CsvService.cs`
- **Interface**: `backend/src/Infrastructure/Services/ICsvService.cs`
- **DTOs**: `backend/src/Infrastructure/Services/Dtos/`
- **Tests**: `backend/tests/Infrastructure/Services/CsvServiceTests.cs`

### DTOs

The service parses CSV files into the following data structures:

1. **AttendanceReportDto** - Root object containing the complete parsed report
   - `Summary`: Meeting overview information
   - `Participants`: List of all meeting participants
   - `InMeetingActivities`: List of join/leave events

2. **SummaryDto** - Meeting summary information
   - `MeetingTitle`: Name of the meeting
   - `AttendedParticipants`: Number of participants
   - `StartTime`: Meeting start time
   - `EndTime`: Meeting end time
   - `MeetingDuration`: Total meeting duration
   - `AverageAttendanceTime`: Average time per participant

3. **ParticipantDto** - Participant information
   - `Name`: Full name
   - `FirstJoin`: First join time
   - `LastLeave`: Last leave time
   - `InMeetingDuration`: Total attendance duration
   - `Email`: Email address
   - `ParticipantId`: Unique identifier (UPN)
   - `Role`: Participant role (e.g., "Organizer")

4. **InMeetingActivityDto** - Join/leave activity record
   - `Name`: Participant name
   - `JoinTime`: Time of joining
   - `LeaveTime`: Time of leaving
   - `Duration`: Duration of this session
   - `Email`: Email address
   - `Role`: Participant role

## Usage

```csharp
var csvService = new CsvService();
var csvContent = File.ReadAllText("attendance-report.csv");

if (csvService.TryParse(csvContent, out var report))
{
    // Process report
    Console.WriteLine($"Meeting: {report.Summary?.MeetingTitle}");
    Console.WriteLine($"Participants: {report.Participants.Count}");
    Console.WriteLine($"Activities: {report.InMeetingActivities.Count}");
}
else
{
    Console.WriteLine("Failed to parse CSV file");
}
```

## CSV Format

The service expects the CSV to have three sections separated by section headers:

```
1. Summary
Meeting title	Value
Attended participants	Value
Start time	Value
End time	Value
Meeting duration	Value
Average attendance time	Value

2. Participants
Name	First Join	Last Leave	In-Meeting Duration	Email	Participant ID (UPN)	Role
[participant rows]

3. In-Meeting Activities
Name	Join Time	Leave Time	Duration	Email	Role
[activity rows]
```

## Features

- **Robust Parsing**: Handles missing sections gracefully
- **Multiple Line Endings**: Supports \n, \r\n, and \r line endings
- **Error Handling**: Returns false on parsing failure without throwing exceptions
- **Type Safety**: Uses DTOs for strongly-typed access to data

## Testing

The service includes comprehensive unit tests covering:
- Valid CSV parsing
- Summary section parsing
- Participants section parsing
- In-Meeting Activities section parsing
- Null and empty input handling
- Missing sections handling
- Multiple participants and activities
- Different line ending formats

Run tests with:
```bash
cd backend.tests
dotnet test
```

All 13 tests pass successfully.
