namespace FinCoTrack.Application.Users.Registration.Commands;

public sealed record RegisterUserCommand(
    string Name,
    string LastName,
    string NickName,
    string Email,
    string Password
);
