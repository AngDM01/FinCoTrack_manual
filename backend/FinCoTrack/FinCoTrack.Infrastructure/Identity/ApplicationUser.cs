using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FinCoTrack.Domain.Users;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    [Required, MaxLength(20)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? LastName { get; set; }

    [Required, MaxLength(20)]
    public string NickName { get; set; } = string.Empty;
}
