namespace Week5Api.Models.DTOs;

/// <summary>Request body for POST /api/auth/login.</summary>
public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
