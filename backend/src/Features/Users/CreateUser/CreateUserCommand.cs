using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Users.CreateUser;

/// <summary>
/// Command to create a new user in the system.
/// </summary>
public sealed record CreateUserCommand(string Name, string Email) : IRequest<Result<CreateUserCommandResponse>>;
