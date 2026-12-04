using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NostalgiaByte.DAO;

public sealed class ApplicationUser : IdentityUser
{
    [MaxLength(100)]
    public string? Forename { get; set; }

    [MaxLength(100)]
    public string? Surname { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public DateTime? LastLogin { get; set; }

    public bool IsAccessRevoked { get; set; }
}