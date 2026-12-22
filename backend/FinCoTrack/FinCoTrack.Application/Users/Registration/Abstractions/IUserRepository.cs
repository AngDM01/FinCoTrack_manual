using FinCoTrack.Application.Users.Registration.Contracts;

namespace FinCoTrack.Application.Users.Registration.Abstractions;

public interface IUserRepository
{
    Task<IReadOnlyList<UserRepositoryError>> CreateAsync(UserRegistrationData user);
}
