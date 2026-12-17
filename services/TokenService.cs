using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config ;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }
    
    public (string Token, DateTime ExpiersAt) CreateToken(IdentityUser user)
    {
        var jwt =  _config.GetSection("Jwt");
        var keyBytes = Encoding.UTF8.GetBytes(jwt["key"]!);
        var key = new SymmetricSecurityKey(keyBytes);
        var ExpiersAt = DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiresMinutes"]!));

        var describer = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id ),
                new Claim(JwtRegisteredClaimNames.Email,user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }),
            Expires = ExpiersAt ,
            Issuer  = jwt["Issuer"],
            Audience = jwt["Audience"],
            SigningCredentials =  new SigningCredentials(key,SecurityAlgorithms.HmacSha256)

        };

        var Token  =  new JsonWebTokenHandler().CreateToken(describer);

        return (Token , ExpiersAt);
    }
}