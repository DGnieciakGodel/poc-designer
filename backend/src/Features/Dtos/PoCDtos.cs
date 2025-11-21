namespace AttendanceReport.Backend.Features.Dtos;

/// <summary>
/// DTO for creating a new PoC (Proof of Concept).
/// </summary>
public sealed record CreatePoCDto(string Title, string? Description, string Content);

/// <summary>
/// DTO for updating an existing PoC.
/// </summary>
public sealed record UpdatePoCDto(string Title, string? Description, string Content);

/// <summary>
/// DTO for PoC response data (list view).
/// </summary>
public sealed record PoCResponseDto(int Id, string Title, string? Description, DateTime CreatedAt, DateTime UpdatedAt);

/// <summary>
/// DTO for PoC response data with full content (detail view).
/// </summary>
public sealed record PoCDetailResponseDto(int Id, string Title, string? Description, string Content, DateTime CreatedAt, DateTime UpdatedAt);
