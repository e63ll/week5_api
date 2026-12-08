namespace Week5Api.Models.DTOs;

/// <summary>Response body returned after a successful login.</summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
}
