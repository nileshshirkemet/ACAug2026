using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace ServerApp.Security;

public class JwtHelper
{
    private const string domain = "sales.met.edu";

    private readonly static SecurityKey secret = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

    public static string CreateToken(string user)
    {
        var token = new JwtSecurityToken(
            claims: [new Claim(ClaimTypes.Name, user)],
            audience: domain,
            issuer: domain,
            expires: DateTime.UtcNow.AddMinutes(20),
            signingCredentials: new SigningCredentials(secret, SecurityAlgorithms.HmacSha256)
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static TokenValidationParameters CreateValidator()
    {
        return new TokenValidationParameters
        {
            ValidAudience = domain,
            ValidIssuer = domain,
            IssuerSigningKey = secret
        };
    }
}