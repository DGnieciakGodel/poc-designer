using AttendanceReport.Backend.Shared;
using Microsoft.AspNetCore.Http;

namespace AttendanceReport.Backend.Endpoints;

/// <summary>
/// Helper methods for all API endpoints.
/// </summary>
public static class EndpointHelpers
{
    /// <summary>
    /// Handles Result<T> responses and returns appropriate HTTP responses.
    /// </summary>
    /// <param name="result">The result object to handle.</param>
    /// <param name="successStatusCode">The HTTP status code for a successful response (e.g., 200 or 201).</param>
    /// <param name="locationUriTemplate">Optional URI template for the Location header (e.g., "/api/resource/{id}"). Used for 201 Created responses.</param>
    public static IResult HandleResult<T>(Result<T> result, int successStatusCode, string? locationUriTemplate = null)
        where T : notnull
    {
        return result switch
        {
            Result<T>.Success success =>
                successStatusCode == StatusCodes.Status201Created && locationUriTemplate is not null
                    ? Results.Created(locationUriTemplate.Replace("{id}", GetIdIfExists(success.Data)?.ToString() ?? string.Empty), success.Data)
                    : Results.Ok(success.Data),

            Result<T>.Failure failure =>
                Results.Problem(
                    detail: failure.ProblemDetails.Detail,
                    title: failure.ProblemDetails.Title,
                    statusCode: failure.ProblemDetails.Status,
                    type: failure.ProblemDetails.Type,
                    extensions: failure.ProblemDetails.Extensions
                ),

            _ => Results.Problem(
                detail: "An unexpected error occurred.",
                statusCode: StatusCodes.Status500InternalServerError
            )
        };
    }

    /// <summary>
    /// Helper method to extract ID from response objects for Location header.
    /// </summary>
    public static object? GetIdIfExists<T>(T data)
    {
        var idProperty = typeof(T).GetProperty("Id");
        return idProperty?.GetValue(data);
    }
}
