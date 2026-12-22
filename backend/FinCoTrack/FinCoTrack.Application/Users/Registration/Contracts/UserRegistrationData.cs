namespace FinCoTrack.Application.Users.Registration.Contracts;

public sealed record UserRegistrationData(
    string Name,
    string LastName,
    string NickName,
    string Email,
    string UserName,
    string Password
);
