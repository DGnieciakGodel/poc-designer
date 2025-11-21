using AttendanceReport.Backend.Infrastructure.Data;
using AttendanceReport.Backend.Infrastructure.Services;
using AttendanceReport.Backend.Shared;
using MediatR;

namespace AttendanceReport.Backend.Features.Auth.Login;

/// <summary>
/// Handler for LoginCommand.
/// Authenticates a user and generates a JWT token upon successful login.
/// </summary>
public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginCommandResponse>>
{
    private readonly AppDbContext _dbContext;
    private readonly IAuthenticationService _authService;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the LoginCommandHandler.
    /// </summary>
    public LoginCommandHandler(
        AppDbContext dbContext,
        IAuthenticationService authService,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _authService = authService;
        _configuration = configuration;
    }

    /// <summary>
    /// Handles user login by verifying credentials and generating a JWT token.
    /// </summary>
    /// <returns>A Result containing the JWT token and user info, or an error if login fails.</returns>
    public async Task<Result<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find user by username
        var user = _dbContext.Users.FirstOrDefault(u => u.Username == request.Username);
        if (user is null)
        {
            return Result<LoginCommandResponse>.FailureResult(
                statusCode: 401,
                title: "Invalid Credentials",
                message: "Invalid username or password.");
        }

        // Verify password
        if (!_authService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result<LoginCommandResponse>.FailureResult(
                statusCode: 401,
                title: "Invalid Credentials",
                message: "Invalid username or password.");
        }

        // Generate JWT token
        var token = _authService.GenerateToken(user.Id, user.Username);
        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");

        return Result<LoginCommandResponse>.Ok(new LoginCommandResponse(token, user.Id, user.Username, expirationMinutes));
    }
}
