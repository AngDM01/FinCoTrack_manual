namespace FinCoTrack.Application.Users.Registration.Contracts;

public enum UserRepositoryErrorCode
{
    EmailAlreadyExists,
    UserNameAlreadyExists,
    InvalidEmail,
    PasswordTooShort,
    PasswordRequiresDigit,
    PasswordRequiresLower,
    PasswordRequiresUpper,
    PasswordRequiresNonAlphanumeric,
    Other
}

public sealed record UserRepositoryError(UserRepositoryErrorCode Code, string? Message = null);
