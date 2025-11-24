using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Infrastructure.Data.Models;
using AttendanceReport.Backend.Infrastructure.Services;
using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.Auth.RegisterUser;

/// <summary>
/// Handler for RegisterUserCommand.
/// Creates a new user account with hashed password.
/// </summary>
public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<RegisterUserCommandResponse>>
{
    private readonly AppDbContext _dbContext;
    private readonly IAuthenticationService _authService;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Initializes a new instance of the RegisterUserCommandHandler.
    /// </summary>
    public RegisterUserCommandHandler(AppDbContext dbContext, IAuthenticationService authService, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _authService = authService;
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Handles user registration by creating a new user with hashed password.
    /// </summary>
    /// <returns>A Result containing the newly created user's info, or an error if registration fails.</returns>
    public async Task<Result<RegisterUserCommandResponse>> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        // Check if username already exists
        var existingUser = _dbContext.Users.FirstOrDefault(u => u.Username == request.Username);
        if (existingUser is not null)
        {
            return Result<RegisterUserCommandResponse>.FailureResult(
                statusCode: 400,
                title: "Username Already Exists",
                message: $"The username '{request.Username}' is already in use. Please choose a different username.");
        }

        // Hash the password
        var passwordHash = _authService.HashPassword(request.Password);

        // Create new user
        var now = _timeProvider.GetUtcNow().DateTime;
        var newUser = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Users.Add(newUser);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<RegisterUserCommandResponse>.Ok(new RegisterUserCommandResponse(newUser.Id, newUser.Username, newUser.Email));
    }
}
