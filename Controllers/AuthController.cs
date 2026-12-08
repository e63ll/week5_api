using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Week5Api.Models;
using Week5Api.Models.DTOs;
using Week5Api.Services;

namespace Week5Api.Controllers;

/// <summary>
/// Authentication endpoints: user registration and login (JWT issuance).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    /// <summary>Registers a new user.</summary>
    /// <remarks>POST /api/auth/register</remarks>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        return Ok(new { message = "User registered successfully." });
    }

    /// <summary>Logs in and returns a JWT token.</summary>
    /// <remarks>POST /api/auth/login</remarks>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null ||
            !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var (token, expires) = _tokenService.GenerateToken(user);
        return Ok(new AuthResponseDto
        {
            Token = token,
            Email = user.Email!,
            Expires = expires
        });
    }
}
