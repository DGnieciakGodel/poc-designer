using AttendanceReport.Backend.Features.PoCs.CreatePoC;
using AttendanceReport.Backend.Features.PoCs.DeletePoC;
using AttendanceReport.Backend.Features.PoCs.DuplicatePoC;
using AttendanceReport.Backend.Features.PoCs.GetPoCById;
using AttendanceReport.Backend.Features.PoCs.GetUserPoCs;
using AttendanceReport.Backend.Features.PoCs.SearchPoCs;
using AttendanceReport.Backend.Features.PoCs.UpdatePoC;
using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Endpoints;

/// <summary>
/// PoC (Proof of Concept) management endpoints for CRUD operations.
/// All endpoints require authentication.
/// </summary>
public static class PoCEndpoints
{
    /// <summary>
    /// Maps all PoC endpoints to the application.
    /// </summary>
    public static void MapPoCEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/pocs")
            .WithTags("PoCs")
            .RequireAuthorization();

        group.MapGet("", GetUserPoCs)
            .WithName("GetUserPoCs")
            .Produces<GetUserPoCsQueryResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Get paginated list of user's PoCs");

        group.MapGet("/{id:int}", GetPoCById)
            .WithName("GetPoCById")
            .Produces<GetPoCByIdQueryResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .WithSummary("Get PoC details by ID");

        group.MapPost("", CreatePoC)
            .WithName("CreatePoC")
            .Produces<CreatePoCCommandResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Create a new PoC");

        group.MapPut("/{id:int}", UpdatePoC)
            .WithName("UpdatePoC")
            .Produces<UpdatePoCCommandResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Update an existing PoC");

        group.MapDelete("/{id:int}", DeletePoC)
            .WithName("DeletePoC")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .WithSummary("Delete a PoC");

        group.MapGet("/search", SearchPoCs)
            .WithName("SearchPoCs")
            .Produces<SearchPoCsQueryResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Search PoCs by title and description");

        group.MapPost("/{id:int}/duplicate", DuplicatePoC)
            .WithName("DuplicatePoC")
            .Produces<DuplicatePoCCommandResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .WithSummary("Duplicate an existing PoC");
    }

    /// <summary>
    /// Gets a paginated list of PoCs owned by the authenticated user.
    /// </summary>
    private static async Task<IResult> GetUserPoCs(
        HttpContext httpContext,
        IMediator mediator,
        int pageNumber = 1,
        int pageSize = 10)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var result = await mediator.Send(new GetUserPoCsQuery(userId.Value, pageNumber, pageSize));

        if (result.IsSuccess)
        {
            return Results.Ok(result.Data);
        }

        return Results.BadRequest(result.ToProblemDetails());
    }

    /// <summary>
    /// Gets detailed information about a specific PoC by ID.
    /// Includes ownership verification.
    /// </summary>
    private static async Task<IResult> GetPoCById(
        HttpContext httpContext,
        IMediator mediator,
        int id)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var result = await mediator.Send(new GetPoCByIdQuery(id, userId.Value));

        if (result.IsSuccess)
        {
            return Results.Ok(result.Data);
        }

        return result.StatusCode switch
        {
            403 => Results.Json(result.ToProblemDetails(), statusCode: 403),
            404 => Results.NotFound(result.ToProblemDetails()),
            _ => Results.BadRequest(result.ToProblemDetails())
        };
    }

    /// <summary>
    /// Creates a new PoC for the authenticated user.
    /// </summary>
    private static async Task<IResult> CreatePoC(
        HttpContext httpContext,
        IMediator mediator,
        CreatePoCRequest request)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var command = new CreatePoCCommand(
            userId.Value,
            request.Title,
            request.Description,
            request.Content
        );

        var result = await mediator.Send(command);

        if (result.IsSuccess)
        {
            return Results.Created($"/api/pocs/{result.Data!.Id}", result.Data);
        }

        return Results.BadRequest(result.ToProblemDetails());
    }

    /// <summary>
    /// Updates an existing PoC.
    /// Includes ownership verification.
    /// </summary>
    private static async Task<IResult> UpdatePoC(
        HttpContext httpContext,
        IMediator mediator,
        int id,
        UpdatePoCRequest request)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var command = new UpdatePoCCommand(
            id,
            userId.Value,
            request.Title,
            request.Description,
            request.Content
        );

        var result = await mediator.Send(command);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Data);
        }

        return result.StatusCode switch
        {
            403 => Results.Json(result.ToProblemDetails(), statusCode: 403),
            404 => Results.NotFound(result.ToProblemDetails()),
            _ => Results.BadRequest(result.ToProblemDetails())
        };
    }

    /// <summary>
    /// Deletes a PoC.
    /// Includes ownership verification.
    /// </summary>
    private static async Task<IResult> DeletePoC(
        HttpContext httpContext,
        IMediator mediator,
        int id)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var command = new DeletePoCCommand(id, userId.Value);
        var result = await mediator.Send(command);

        if (result.IsSuccess)
        {
            return Results.NoContent();
        }

        return result.StatusCode switch
        {
            403 => Results.Json(result.ToProblemDetails(), statusCode: 403),
            404 => Results.NotFound(result.ToProblemDetails()),
            _ => Results.BadRequest(result.ToProblemDetails())
        };
    }

    /// <summary>
    /// Searches PoCs by title and description.
    /// </summary>
    private static async Task<IResult> SearchPoCs(
        HttpContext httpContext,
        IMediator mediator,
        string q,
        int pageNumber = 1,
        int pageSize = 10)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var query = new SearchPoCsQuery(userId.Value, q, pageNumber, pageSize);
        var result = await mediator.Send(query);

        if (result.IsSuccess)
        {
            return Results.Ok(result.Data);
        }

        return Results.BadRequest(result.ToProblemDetails());
    }

    /// <summary>
    /// Duplicates an existing PoC.
    /// Includes ownership verification.
    /// </summary>
    private static async Task<IResult> DuplicatePoC(
        HttpContext httpContext,
        IMediator mediator,
        int id,
        DuplicatePoCRequest? request = null)
    {
        var userId = GetUserIdFromContext(httpContext);
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var command = new DuplicatePoCCommand(id, userId.Value, request?.NewTitle);
        var result = await mediator.Send(command);

        if (result.IsSuccess)
        {
            return Results.Created($"/api/pocs/{result.Data!.Id}", result.Data);
        }

        return result.StatusCode switch
        {
            403 => Results.Json(result.ToProblemDetails(), statusCode: 403),
            404 => Results.NotFound(result.ToProblemDetails()),
            _ => Results.BadRequest(result.ToProblemDetails())
        };
    }

    /// <summary>
    /// Extracts the user ID from the JWT claims in the HttpContext.
    /// </summary>
    private static int? GetUserIdFromContext(HttpContext httpContext)
    {
        if (httpContext.User?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userIdClaim = httpContext.User.FindFirst("sub")
            ?? httpContext.User.FindFirst("userId")
            ?? httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return null;
        }

        return userId;
    }
}

/// <summary>
/// Request model for creating a new PoC.
/// </summary>
/// <param name="Title">The title of the PoC.</param>
/// <param name="Description">Optional description of the PoC.</param>
/// <param name="Content">Serialized Puck editor design in JSON format.</param>
public sealed record CreatePoCRequest(
    string Title,
    string? Description,
    string Content
);

/// <summary>
/// Request model for updating an existing PoC.
/// </summary>
/// <param name="Title">The updated title of the PoC.</param>
/// <param name="Description">The updated description of the PoC.</param>
/// <param name="Content">The updated serialized Puck editor design in JSON format.</param>
public sealed record UpdatePoCRequest(
    string Title,
    string? Description,
    string Content
);

/// <summary>
/// Request model for duplicating a PoC.
/// </summary>
/// <param name="NewTitle">Optional new title for the duplicate. If null, adds " (Copy)" to original title.</param>
public sealed record DuplicatePoCRequest(
    string? NewTitle = null
);
