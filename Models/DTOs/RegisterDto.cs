namespace Week5Api.Models.DTOs;

/// <summary>Request body for POST /api/auth/register.</summary>
public class RegisterDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
