using Microsoft.AspNetCore.Identity;

namespace Services;

public interface ITokenService
{
    public (string Token, DateTime ExpiersAt) CreateToken(IdentityUser user);
}