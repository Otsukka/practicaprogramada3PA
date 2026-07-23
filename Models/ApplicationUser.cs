using Microsoft.AspNetCore.Identity;

namespace ClaseEF.Models;

public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
}
