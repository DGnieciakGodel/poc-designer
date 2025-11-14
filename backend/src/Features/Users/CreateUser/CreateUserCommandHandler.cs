using MediatR;
using AttendanceReport.Backend.Shared;

namespace AttendanceReport.Backend.Features.Users.CreateUser;

/// <summary>
/// Handler for the CreateUser command that adds a new user to the in-memory store.
/// In a production application, this would interact with a database.
/// </summary>
public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<CreateUserCommandResponse>>
{
    public Task<Result<CreateUserCommandResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var newId = InMemoryData.Users.Max(u => u.Id) + 1;

        var newUser = new InMemoryData.UserData
        {
            Id = newId,
            Name = request.Name,
            Email = request.Email
        };

        InMemoryData.Users.Add(newUser);

        var response = new CreateUserCommandResponse(newUser.Id, newUser.Name, newUser.Email);
        return Task.FromResult(Result<CreateUserCommandResponse>.Ok(response));
    }
}
