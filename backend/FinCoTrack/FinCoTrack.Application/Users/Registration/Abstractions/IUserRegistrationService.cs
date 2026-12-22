using FinCoTrack.Application.Users.Registration.Commands;
using FinCoTrack.Application.Users.Registration.Contracts;

namespace FinCoTrack.Application.Users.Registration.Abstractions;

public interface IUserRegistrationService
{
    Task<RegistrationOutcome> RegisterAsync(RegisterUserCommand command);
}
