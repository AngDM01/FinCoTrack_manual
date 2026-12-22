using FinCoTrack.Application.Users.Registration.Commands;
using FinCoTrack.Application.Users.Registration.Contracts;

namespace FinCoTrack.Application.Users.Registration.Utils;

public static class UserRegistrationDataNormalizer
{
    public static UserRegistrationData Normalize(RegisterUserCommand command)
    {
        var name = command.Name.Trim();
        var lastName = command.LastName.Trim();
        var email = command.Email.Trim();

        return new UserRegistrationData(
            name,
            lastName,
            command.NickName.Trim(),
            email,
            email,
            command.Password);
    }
}
