using FinCoTrack.Application.Users.Registration.Abstractions;
using FinCoTrack.Application.Users.Registration.Contracts;
using FinCoTrack.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace FinCoTrack.Infrastructure.Identity;

public sealed class IdentityUserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<IdentityUserRepository> _logger;

    public IdentityUserRepository(
        UserManager<ApplicationUser> userManager,
        ILogger<IdentityUserRepository> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IReadOnlyList<UserRepositoryError>> CreateAsync(UserRegistrationData user)
    {
        try
        {
            var identityUser = new ApplicationUser
            {
                Name = user.Name,
                LastName = user.LastName,
                NickName = user.NickName,
                Email = user.Email,
                UserName = user.UserName
            };

            var result = await _userManager.CreateAsync(identityUser, user.Password);
            if (result.Succeeded)
            {
                return [];
            }

            var identityErrorCodes = result.Errors
                .Select(error => error.Code)
                .ToArray();
            var hasUnexpectedError = result.Errors.Any(error => MapError(error).Code == UserRepositoryErrorCode.Other);

            if (hasUnexpectedError)
            {
                _logger.LogError(
                    "Identity failed to create a user. Error codes: {IdentityErrorCodes}",
                    string.Join(", ", identityErrorCodes));
            }
            else
            {
                _logger.LogWarning(
                    "Identity rejected user registration. Error codes: {IdentityErrorCodes}",
                    string.Join(", ", identityErrorCodes));
            }

            var errors = result.Errors.Select(MapError).ToArray();
            return errors.Length > 0
                ? errors
                : [new UserRepositoryError(UserRepositoryErrorCode.Other)];
        }
        catch (RetryLimitExceededException ex)
        {
            _logger.LogError(
                ex,
                "Database operation failed after retry limit exceeded for user registration");
            return [new UserRepositoryError(UserRepositoryErrorCode.Other, "Database service temporarily unavailable")];
        }
        catch (NpgsqlException ex)
        {
            _logger.LogError(
                ex,
                "PostgreSQL connection error during user registration");
            return [new UserRepositoryError(UserRepositoryErrorCode.Other, "Cannot connect to database")];
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error during user registration");
            return [new UserRepositoryError(UserRepositoryErrorCode.Other, "An unexpected error occurred")];
        }
    }

    private static UserRepositoryError MapError(IdentityError error)
    {
        var code = error.Code switch
        {
            "DuplicateEmail" => UserRepositoryErrorCode.EmailAlreadyExists,
            "DuplicateUserName" => UserRepositoryErrorCode.UserNameAlreadyExists,
            "InvalidEmail" => UserRepositoryErrorCode.InvalidEmail,
            "PasswordTooShort" => UserRepositoryErrorCode.PasswordTooShort,
            "PasswordRequiresDigit" => UserRepositoryErrorCode.PasswordRequiresDigit,
            "PasswordRequiresLower" => UserRepositoryErrorCode.PasswordRequiresLower,
            "PasswordRequiresUpper" => UserRepositoryErrorCode.PasswordRequiresUpper,
            "PasswordRequiresNonAlphanumeric" => UserRepositoryErrorCode.PasswordRequiresNonAlphanumeric,
            _ => UserRepositoryErrorCode.Other
        };

        return new UserRepositoryError(code);
    }
}
