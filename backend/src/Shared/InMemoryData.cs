namespace AttendanceReport.Backend.Shared;

/// <summary>
/// In-memory data store for demonstration purposes.
/// Replace with actual database implementation in production.
/// </summary>
public static class InMemoryData
{
    public static readonly List<UserData> Users =
    [
        new UserData { Id = 1, Name = "John Doe", Email = "john@example.com" },
        new UserData { Id = 2, Name = "Jane Smith", Email = "jane@example.com" },
    ];

    public record UserData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
