using System.ComponentModel.DataAnnotations;

namespace FinCoTrack.Api.Contracts.User
{
    public class RegisterUserRequest
    {
        [Required, StringLength(20)]
        public string Name { get; init; } = string.Empty;

        [Required, StringLength(20)]
        public string LastName { get; init; } = string.Empty;

        [Required, StringLength(20)]
        public string NickName { get; init; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; init; } = string.Empty;

        [Required]
        public string Password { get; init; } = string.Empty;

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmedPassword { get; init; } = string.Empty;
    }
}
