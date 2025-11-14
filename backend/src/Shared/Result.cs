namespace AttendanceReport.Backend.Shared;

/// <summary>
/// Represents the result of an operation, either successful or failed.
/// Implements the Result pattern to avoid throwing exceptions for validation/business logic failures.
/// </summary>
/// <typeparam name="T">The type of data returned on success</typeparam>
public abstract record Result<T>
{
    /// <summary>
    /// Represents a successful result containing data.
    /// </summary>
    public sealed record Success(T Data) : Result<T>;

    /// <summary>
    /// Represents a failed result containing problem details.
    /// </summary>
    public sealed record Failure(ProblemDetails ProblemDetails) : Result<T>;

    /// <summary>
    /// Factory method to create a successful result.
    /// </summary>
    public static Result<T> Ok(T data) => new Success(data);

    /// <summary>
    /// Factory method to create a failure result from an error message.
    /// </summary>
    public static Result<T> Error(string detail, string? title = null, int statusCode = 400) =>
        new Failure(new ProblemDetails
        {
            Title = title ?? "One or more errors occurred.",
            Detail = detail,
            Status = statusCode,
            Type = statusCode switch
            {
                400 => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                404 => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                409 => "https://tools.ietf.org/html/rfc7231#section-6.5.10",
                422 => "https://tools.ietf.org/html/rfc4918#section-11.2",
                500 => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                _ => null
            }
        });

    /// <summary>
    /// Factory method to create a failure result from validation errors.
    /// </summary>
    public static Result<T> ValidationFailed(Dictionary<string, string[]> errors) =>
        new Failure(new ProblemDetails
        {
            Title = "One or more validation errors occurred.",
            Detail = "Please check the errors property for details.",
            Status = 400,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Extensions = new Dictionary<string, object?>
            {
                ["errors"] = errors
            }
        });

    /// <summary>
    /// Factory method to create a not found result.
    /// </summary>
    public static Result<T> NotFound(string detail) =>
        new Failure(new ProblemDetails
        {
            Title = "Not Found",
            Detail = detail,
            Status = 404,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4"
        });
}

/// <summary>
/// Represents problem details as defined in RFC 7807.
/// Used for HTTP error responses with detailed information.
/// </summary>
public class ProblemDetails
{
    /// <summary>
    /// A URI reference that identifies the problem type.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// A short human-readable summary of the problem type.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// The HTTP status code.
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// A human-readable explanation specific to this occurrence of the problem.
    /// </summary>
    public string? Detail { get; set; }

    /// <summary>
    /// A URI reference that identifies the specific occurrence of the problem.
    /// </summary>
    public string? Instance { get; set; }

    /// <summary>
    /// Additional properties for extensibility (e.g., validation errors).
    /// </summary>
    public Dictionary<string, object?>? Extensions { get; set; }
}
