using Week5Api.Models;

namespace Week5Api.Services;

/// <summary>Generates JWT tokens for authenticated users.</summary>
public interface ITokenService
{
    (string token, DateTime expires) GenerateToken(ApplicationUser user);
}
