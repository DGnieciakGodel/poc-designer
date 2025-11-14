using AttendanceReport.Backend.Infrastructure.Services.Dtos;

namespace AttendanceReport.Backend.Infrastructure.Services;

/// <summary>
/// Interface for CSV parsing service.
/// </summary>
public interface ICsvService
{
    /// <summary>
    /// Attempts to parse CSV file content into an AttendanceReportDto.
    /// </summary>
    /// <param name="content">The raw CSV file content</param>
    /// <param name="report">The parsed attendance report if successful; null otherwise</param>
    /// <returns>True if parsing succeeded; false otherwise</returns>
    bool TryParse(string content, out AttendanceReportDto? report);
}
