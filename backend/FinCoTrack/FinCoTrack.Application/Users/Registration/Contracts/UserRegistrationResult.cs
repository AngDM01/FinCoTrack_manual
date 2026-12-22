namespace FinCoTrack.Application.Users.Registration.Contracts;

public sealed record UserRegistrationError(string Field, string Description);

public sealed record RegistrationOutcome(
    bool Succeeded,
    IReadOnlyList<UserRegistrationError> Errors)
{
    public static RegistrationOutcome Success() =>
        new(true, []);

    public static RegistrationOutcome Failure(IEnumerable<UserRegistrationError> errors) =>
        new(false, [.. errors]);
}
