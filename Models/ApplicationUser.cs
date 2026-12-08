using Microsoft.AspNetCore.Identity;

namespace Week5Api.Models;

/// <summary>
/// Application user extending ASP.NET Core Identity's user with extra fields.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
