using FinCoTrack.Application.Users.Registration.Abstractions;
using FinCoTrack.Application.Users.Registration.Commands;
using FinCoTrack.Application.Users.Registration.Contracts;
using FinCoTrack.Application.Users.Registration.Utils;

namespace FinCoTrack.Application.Users.Registration.Services;

public sealed class UserRegistrationService : IUserRegistrationService
{
    private readonly IUserRepository _userRepository;

    public UserRegistrationService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<RegistrationOutcome> RegisterAsync(RegisterUserCommand command)
    {
        var user = UserRegistrationDataNormalizer.Normalize(command);
        var repositoryErrors = await _userRepository.CreateAsync(user);
        if (repositoryErrors.Count == 0)
        {
            return RegistrationOutcome.Success();
        }

        return RegistrationOutcome.Failure(repositoryErrors.Select(ToRegistrationError));
    }

    private static UserRegistrationError ToRegistrationError(UserRepositoryError error) => error.Code switch
    {
        UserRepositoryErrorCode.EmailAlreadyExists or UserRepositoryErrorCode.UserNameAlreadyExists =>
            new UserRegistrationError("email", "No se pudo registrar una cuenta con ese correo."),
        UserRepositoryErrorCode.InvalidEmail =>
            new UserRegistrationError("email", "El correo no tiene un formato válido."),
        UserRepositoryErrorCode.PasswordTooShort =>
            new UserRegistrationError("password", "La contraseña no alcanza la longitud mínima configurada."),
        UserRepositoryErrorCode.PasswordRequiresDigit =>
            new UserRegistrationError("password", "La contraseña debe incluir al menos un número."),
        UserRepositoryErrorCode.PasswordRequiresLower =>
            new UserRegistrationError("password", "La contraseña debe incluir al menos una letra minúscula."),
        UserRepositoryErrorCode.PasswordRequiresUpper =>
            new UserRegistrationError("password", "La contraseña debe incluir al menos una letra mayúscula."),
        UserRepositoryErrorCode.PasswordRequiresNonAlphanumeric =>
            new UserRegistrationError("password", "La contraseña debe incluir al menos un carácter especial."),
        _ => new UserRegistrationError("registration", "No se pudo completar el registro.")
    };
}
